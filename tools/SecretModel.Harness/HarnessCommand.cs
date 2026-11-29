// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29, from the design approved by
// Edwin West on 2026-11-29 (Task 10). AI-generated.
//
// The tool's command line (README §11.1). Kept apart from Program.cs so that tests can run it.

using System.Globalization;

namespace SecretModel.Harness;

/// <summary>Runs one command of the harness tool and returns its exit code: 0 done, 2 refused.</summary>
public static class HarnessCommand
{
    public const string Usage = "Usage: journal --out <folder outside any git repository> [--cards 20] [--seed 1] [--history 300]";

    public static int Run(IReadOnlyList<string> args, TextWriter output, TextWriter error)
    {
        if (args.Count == 0 || args[0] != "journal")
        {
            error.WriteLine(Usage);
            return 2;
        }

        string? folder = null;
        int cards = 20;
        ulong seed = 1;
        long history = 300;
        for (int i = 1; i < args.Count; i += 2)
        {
            string? value = i + 1 < args.Count ? args[i + 1] : null;
            bool ok = args[i] switch
            {
                "--out" => (folder = value) is not null,
                "--cards" => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out cards),
                "--seed" => ulong.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out seed),
                "--history" => long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out history),
                _ => false,
            };
            if (!ok)
            {
                // The option itself is never repeated: anything typed could hold a card number (README SM-PRIV-004).
                error.WriteLine(Usage);
                return 2;
            }
        }

        if (folder is null)
        {
            error.WriteLine(Usage);
            return 2;
        }

        if (HarnessData.Problem(cards, seed, history) is { } problem)
        {
            error.WriteLine(problem);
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
