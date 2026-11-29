// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29, from the design approved by
// Edwin West on 2026-11-29 (Task 10). AI-generated. The score command added the same day (PR B).
//
// The tool's command line (README §11.1). Kept apart from Program.cs so that tests can run it.

using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace SecretModel.Harness;

/// <summary>Runs one command of the harness tool and returns its exit code: 0 done, 2 refused or couldn't run.</summary>
public static class HarnessCommand
{
    /// <summary>The password of the client's .pfx file, the same variable TestCerts and the server use (README §3.1).</summary>
    public const string PasswordVariable = "SECRETMODEL_CERT_PASSWORD";

    public const string Usage =
        "Usage: journal --out <folder outside any git repository> [--cards 20] [--seed 1] [--history 300]\n" +
        "       score --url <https://host:port> --client-pfx <file> --server-thumbprint <SHA-256 hex> [--cards 20] [--seed 1] [--history 300]";

    private static readonly string[] JournalOptions = ["--out", "--cards", "--seed", "--history"];

    private static readonly string[] ScoreOptions = ["--url", "--client-pfx", "--server-thumbprint", "--cards", "--seed", "--history"];

    public static int Run(IReadOnlyList<string> args, TextWriter output, TextWriter error) =>
        Run(args, output, error, Environment.GetEnvironmentVariable);

    /// <summary>As <see cref="Run(IReadOnlyList{string}, TextWriter, TextWriter)"/>, reading environment variables through <paramref name="environment"/>.</summary>
    public static int Run(IReadOnlyList<string> args, TextWriter output, TextWriter error, Func<string, string?> environment)
    {
        string? command = args.Count > 0 ? args[0] : null;
        string[] allowed = command switch
        {
            "journal" => JournalOptions,
            "score" => ScoreOptions,
            _ => [],
        };
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        bool ok = allowed.Length > 0;
        for (int i = 1; ok && i < args.Count; i += 2)
        {
            ok = allowed.Contains(args[i]) && i + 1 < args.Count;
            if (ok)
            {
                values[args[i]] = args[i + 1];
            }
        }

        int cards = 20;
        ulong seed = 1;
        long history = 300;
        ok = ok
            && (!values.TryGetValue("--cards", out string? c) || int.TryParse(c, NumberStyles.None, CultureInfo.InvariantCulture, out cards))
            && (!values.TryGetValue("--seed", out string? s) || ulong.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out seed))
            && (!values.TryGetValue("--history", out string? h) || long.TryParse(h, NumberStyles.None, CultureInfo.InvariantCulture, out history));
        if (!ok)
        {
            // What was typed is never repeated: anything typed could hold a card number (README SM-PRIV-004).
            error.WriteLine(Usage);
            return 2;
        }

        if (HarnessData.Problem(cards, seed, history) is { } problem)
        {
            error.WriteLine(problem);
            return 2;
        }

        return command == "journal"
            ? Journal(values, cards, seed, history, output, error)
            : Score(values, cards, seed, history, output, error, environment);
    }

    private static int Journal(Dictionary<string, string> values, int cards, ulong seed, long history, TextWriter output, TextWriter error)
    {
        if (!values.TryGetValue("--out", out string? folder))
        {
            error.WriteLine(Usage);
            return 2;
        }

        string fullFolder = Path.GetFullPath(folder);
        if (InsideGitRepository(fullFolder))
        {
            error.WriteLine("Choose a folder outside any git repository: generated journals are never committed.");
            return 2;
        }

        Directory.CreateDirectory(fullFolder);
        string path = Path.Combine(fullFolder, HarnessData.FileName(seed, cards));
        using (FileStream file = File.Create(path))
        {
            HarnessData.WriteJournal(file, cards, seed, history);
        }

        output.WriteLine(path);
        return 0;
    }

    private static int Score(
        Dictionary<string, string> values, int cards, ulong seed, long history, TextWriter output, TextWriter error, Func<string, string?> environment)
    {
        if (!values.TryGetValue("--url", out string? url) || !values.TryGetValue("--client-pfx", out string? pfx) || !values.TryGetValue("--server-thumbprint", out string? thumbprint))
        {
            error.WriteLine(Usage);
            return 2;
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? server) || server.Scheme != Uri.UriSchemeHttps)
        {
            error.WriteLine("--url must be an https address.");
            return 2;
        }

        if (thumbprint.Length != 64 || !thumbprint.All(Uri.IsHexDigit))
        {
            error.WriteLine("--server-thumbprint must be the server certificate's SHA-256 thumbprint: 64 hex digits.");
            return 2;
        }

        string? password = environment(PasswordVariable);
        if (string.IsNullOrEmpty(password))
        {
            error.WriteLine($"Set {PasswordVariable} first: it is the password of the client's .pfx file.");
            return 2;
        }

        X509Certificate2 client;
        try
        {
            client = X509CertificateLoader.LoadPkcs12FromFile(pfx, password);
        }
        catch (Exception e) when (e is CryptographicException or IOException or UnauthorizedAccessException)
        {
            error.WriteLine($"Couldn't open the client's .pfx file with {PasswordVariable}.");
            return 2;
        }

        using (client)
        {
            if (!client.HasPrivateKey)
            {
                error.WriteLine("The client's .pfx file holds no private key.");
                return 2;
            }

            Uri baseAddress = new(server.AbsoluteUri.EndsWith('/') ? server.AbsoluteUri : server.AbsoluteUri + "/");
            HarnessCounts counts;
            try
            {
                counts = HarnessScorer.ScoreAsync(baseAddress, client, thumbprint, HarnessData.ScoredPurchases(cards, seed, history)).GetAwaiter().GetResult();
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
            {
                error.WriteLine("Couldn't reach the server, or its certificate isn't the pinned one. Nothing was counted.");
                return 2;
            }

            output.Write(counts.Write());
            return 0;
        }
    }

    private static bool InsideGitRepository(string folder)
    {
        for (DirectoryInfo? d = new(folder); d is not null; d = d.Parent)
        {
            if (Directory.Exists(Path.Combine(d.FullName, ".git")) || File.Exists(Path.Combine(d.FullName, ".git")))
            {
                return true;
            }
        }

        return false;
    }
}
