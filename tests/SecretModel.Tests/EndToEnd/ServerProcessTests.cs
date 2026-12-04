// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by
// Edwin West the same day (Task 11, decision D6a); the restart test checks that its answers are warm,
// 2026-12-04 (PR F, Hosting). AI-generated.
//
// The server run the way Edwin runs it (README §3.1): the built SecretModel.Api.dll started as its
// own process with `dotnet`, its settings from the file named by SECRETMODEL_SETTINGS, the certificate
// password from SECRETMODEL_CERT_PASSWORD, and certificates made by the TestCerts tool, run as its own
// process too. Every other server test builds the server inside the test process; these are the only
// ones that run Program.cs. The difference from Edwin's window: `dotnet SecretModel.Api.dll` from the
// test output folder, not `dotnet run`, which would build again.
//
// Everything is synthetic and lives in a new temporary folder per test. The password below is made
// up for these tests and protects only their throwaway certificates. Every wait is bounded.

using System.Diagnostics;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using SecretModel.Harness;

namespace SecretModel.Tests.EndToEnd;

[TestClass]
public sealed partial class ServerProcessTests
{
    private const string Password = "made-up e2e password, never a real one";
    private const int Cards = 2;
    private const ulong FirstSeed = 1;
    private const long History = 300;

    [TestMethod]
    public async Task AsEdwinRunsIt_TheServerIngestsAJournalPlacedBeforeItStarts_AndScoresItsCards()
    {
        using ServerFolder folder = await ServerFolder.CreateAsync();
        folder.PlaceJournal();
        await using ServerProcess server = await folder.StartAsync();

        await folder.WaitForArchiveAsync();
        HarnessCounts counts = await HarnessScorer.ScoreAsync(
            server.Url, folder.ClientA, folder.ServerThumbprint, HarnessData.ScoredPurchases(Cards, FirstSeed, History));

        // The harness's own checks (README §11.1), at 2 cards instead of 20.
        Assert.AreEqual(0, counts.Habitual.Failed + counts.Takeover.Failed + counts.UnknownCard.Failed, "Every answer must be 200 in the locked format.");
        Assert.IsGreaterThanOrEqualTo(counts.Habitual.Total * 9, counts.Habitual.Legit * 10, "At least 90 % of habitual purchases LEGIT.");
        Assert.IsGreaterThanOrEqualTo(counts.Takeover.Total * 9, counts.Takeover.FraudSuspected * 10, "At least 90 % of takeover purchases FRAUD_SUSPECTED.");
        Assert.AreEqual(Cards * HarnessData.HabitualPerCard, counts.Habitual.Total);
        Assert.AreEqual(1, counts.UnknownCard.Review);
        Assert.AreEqual(1, counts.UnknownCard.ColdStart);
        server.AssertThePasswordWasNeverShown();
    }

    [TestMethod]
    [TestCategory("SM-STOR-005")]
    public async Task ARestartOfTheServerProcess_ChangesNoAnswer_ByteForByte()
    {
        using ServerFolder folder = await ServerFolder.CreateAsync();
        folder.PlaceJournal();
        IReadOnlyList<ScoredPurchase> purchases = HarnessData.ScoredPurchases(Cards, FirstSeed, History);
        List<byte[]> before;
        await using (ServerProcess first = await folder.StartAsync())
        {
            await folder.WaitForArchiveAsync();
            before = await ScoreAllAsync(first.Url, folder, purchases);
            first.AssertThePasswordWasNeverShown();
        }

        // The answers before the restart must come from the stored profiles: a server that always
        // cold-started would give the same bytes both times and show nothing about a restart.
        for (int i = 0; i < purchases.Count; i++)
        {
            using JsonDocument answer = JsonDocument.Parse(before[i]);
            bool cold = answer.RootElement.GetProperty("anomaly_factors").EnumerateArray().Any(f => f.GetString() == "cold_start_no_history");
            bool unknownCard = purchases[i].Kind == ScoredKind.UnknownCard;
            Assert.AreEqual(unknownCard, cold, $"Purchase {i} ({purchases[i].Kind}) was scored {(cold ? "cold" : "warm")}.");
            Assert.AreEqual(unknownCard, answer.RootElement.GetProperty("window_log_likelihood").ValueKind == JsonValueKind.Null, $"Purchase {i} ({purchases[i].Kind}).");
        }

        // Killed, not stopped: nothing gets a chance to save state on the way out.
        await using ServerProcess second = await folder.StartAsync();
        List<byte[]> after = await ScoreAllAsync(second.Url, folder, purchases);

        Assert.HasCount(purchases.Count, after);
        for (int i = 0; i < purchases.Count; i++)
        {
            CollectionAssert.AreEqual(before[i], after[i], $"Purchase {i} got another answer after the restart.");
        }

        second.AssertThePasswordWasNeverShown();
    }

    [TestMethod]
    [TestCategory("SM-AUTH-005")]
    [TestCategory("SM-AUTH-008")]
    [TestCategory("SM-OPS-001")]
    public async Task WithoutACertificate_TheServerProcessAnswers401_AndHealthAnswers200WithNothingElse()
    {
        using ServerFolder folder = await ServerFolder.CreateAsync();
        await using ServerProcess server = await folder.StartAsync();
        using HttpClient http = Client(server.Url, folder.ServerThumbprint, client: null);

        using HttpResponseMessage health = await http.GetAsync("health");
        using var content = new StringContent(HarnessData.ScoredPurchases(1, FirstSeed, History)[0].Body, Encoding.UTF8, "application/json");
        using HttpResponseMessage score = await http.PostAsync("v1/score", content);

        Assert.AreEqual(HttpStatusCode.OK, health.StatusCode);
        Assert.AreEqual("{\"status\":\"ok\"}", await health.Content.ReadAsStringAsync());
        Assert.AreEqual(HttpStatusCode.Unauthorized, score.StatusCode);
        Assert.AreEqual("{\"error\":\"certificate_required\"}", await score.Content.ReadAsStringAsync());
        server.AssertThePasswordWasNeverShown();
    }

    [TestMethod]
    public async Task ASettingsFileThatIsntThere_StopsTheServer_WithExitCode1_NamingTheVariable()
    {
        using ServerFolder folder = await ServerFolder.CreateAsync();
        string missing = Path.Combine(folder.Root, "no-such-settings.json");

        (int code, string output) = await folder.RunToExitAsync(settingsFile: missing, password: Password);

        Assert.AreEqual(1, code, output);
        Assert.Contains("The settings file named by SECRETMODEL_SETTINGS was not found", output);
        Assert.DoesNotContain(Password, output);
    }

    [TestMethod]
    public async Task AnAddressAnotherProgramIsUsing_StopsTheServer_WithExitCode1()
    {
        using ServerFolder folder = await ServerFolder.CreateAsync();
        using var other = new TcpListener(IPAddress.Loopback, 0);
        other.Start();
        int port = ((IPEndPoint)other.LocalEndpoint).Port;
        string settings = folder.WriteSettings($"https://127.0.0.1:{port}");

        (int code, string output) = await folder.RunToExitAsync(settings, Password);

        Assert.AreEqual(1, code, output);
        Assert.Contains("The server could not start:", output);
        Assert.DoesNotContain(Password, output);
    }

    [TestMethod]
    [TestCategory("SM-OPS-002")]
    public async Task TheWrongPassword_StopsTheServer_WithExitCode1_AndNeverShowsAPassword()
    {
        using ServerFolder folder = await ServerFolder.CreateAsync();
        const string wrong = "a wrong made-up password";

        (int code, string output) = await folder.RunToExitAsync(folder.WriteSettings("https://127.0.0.1:0"), wrong);

        Assert.AreEqual(1, code, output);
        Assert.Contains("could not be read with the password in SECRETMODEL_CERT_PASSWORD", output);
        Assert.DoesNotContain(wrong, output);
        Assert.DoesNotContain(Password, output);
    }

    private static async Task<List<byte[]>> ScoreAllAsync(Uri url, ServerFolder folder, IReadOnlyList<ScoredPurchase> purchases)
    {
        using HttpClient http = Client(url, folder.ServerThumbprint, folder.ClientA);
        var answers = new List<byte[]>(purchases.Count);
        foreach (ScoredPurchase purchase in purchases)
        {
            using var content = new StringContent(purchase.Body, Encoding.UTF8, "application/json");
            using HttpResponseMessage answer = await http.PostAsync("v1/score", content);
            Assert.AreEqual(HttpStatusCode.OK, answer.StatusCode);
            answers.Add(await answer.Content.ReadAsByteArrayAsync());
        }

        return answers;
    }

    /// <summary>An HTTPS client that trusts only the pinned server certificate, as the harness does.</summary>
    private static HttpClient Client(Uri url, string serverThumbprint, X509Certificate2? client)
    {
        var tls = new SslClientAuthenticationOptions
        {
            RemoteCertificateValidationCallback = (_, presented, _, _) =>
                presented is not null && string.Equals(presented.GetCertHashString(HashAlgorithmName.SHA256), serverThumbprint, StringComparison.OrdinalIgnoreCase),
        };
        if (client is not null)
        {
            tls.ClientCertificates = [client];
            tls.LocalCertificateSelectionCallback = (_, _, _, _, _) => client;
        }

        return new HttpClient(new SocketsHttpHandler { SslOptions = tls }) { BaseAddress = url, Timeout = TimeSpan.FromSeconds(30) };
    }

    /// <summary>A temporary folder with certificates from the TestCerts tool, a settings file, and empty model and journal folders.</summary>
    private sealed class ServerFolder : IDisposable
    {
        private ServerFolder(string root, X509Certificate2 clientA, string serverThumbprint, string settingsFile)
        {
            Root = root;
            ClientA = clientA;
            ServerThumbprint = serverThumbprint;
            SettingsFile = settingsFile;
        }

        public string Root { get; }

        public X509Certificate2 ClientA { get; }

        public string ServerThumbprint { get; }

        public string SettingsFile { get; }

        private string Certs => Path.Combine(Root, "certs");

        private string ClientAJournal => Path.Combine(Root, "journal", "client-a");

        public static async Task<ServerFolder> CreateAsync()
        {
            string root = Path.Combine(Path.GetTempPath(), "secretmodel-e2e-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "models"));
            Directory.CreateDirectory(Path.Combine(root, "journal", "client-a"));
            string certs = Path.Combine(root, "certs");
            (int code, string output) = await RunAsync(
                [Path.Combine(AppContext.BaseDirectory, "SecretModel.TestCerts.dll"), certs, "client-a", "client-b"],
                new Dictionary<string, string?> { ["SECRETMODEL_CERT_PASSWORD"] = Password },
                root);
            Assert.AreEqual(0, code, "The TestCerts tool failed: " + output);

            using X509Certificate2 server = X509CertificateLoader.LoadPkcs12FromFile(Path.Combine(certs, "server.pfx"), Password);
            X509Certificate2 clientA = X509CertificateLoader.LoadPkcs12FromFile(Path.Combine(certs, "client-a.pfx"), Password);
            var folder = new ServerFolder(root, clientA, server.GetCertHashString(HashAlgorithmName.SHA256), Path.Combine(root, "settings.json"));
            folder.WriteSettings("https://127.0.0.1:0");
            return folder;
        }

        /// <summary>Writes settings.json as README §3.1 describes it; port 0 lets the system choose a free port.</summary>
        public string WriteSettings(string url)
        {
            string Thumbprint(string client)
            {
                using X509Certificate2 c = X509CertificateLoader.LoadCertificateFromFile(Path.Combine(Certs, client + ".cer"));
                return c.GetCertHashString(HashAlgorithmName.SHA256);
            }

            var settings = new Dictionary<string, object>
            {
                ["SecretModel"] = new Dictionary<string, object>
                {
                    ["Url"] = url,
                    ["ServerCertificate"] = Path.Combine(Certs, "server.pfx"),
                    ["ClientCertificateAuthority"] = Path.Combine(Certs, "ca.cer"),
                    ["AllowedClientThumbprints"] = new[] { Thumbprint("client-a"), Thumbprint("client-b") },
                    ["ModelFolder"] = Path.Combine(Root, "models"),
                    ["JournalFolder"] = Path.Combine(Root, "journal"),
                },
            };
            File.WriteAllText(SettingsFile, JsonSerializer.Serialize(settings));
            return SettingsFile;
        }

        /// <summary>The harness's journal for 2 cards, in client-a's landing folder.</summary>
        public void PlaceJournal()
        {
            using FileStream file = File.Create(Path.Combine(ClientAJournal, HarnessData.FileName(FirstSeed, Cards)));
            HarnessData.WriteJournal(file, Cards, FirstSeed, History);
        }

        public async Task WaitForArchiveAsync()
        {
            string archived = Path.Combine(ClientAJournal, "archive", HarnessData.FileName(FirstSeed, Cards));
            DateTime giveUp = DateTime.UtcNow.AddSeconds(60);
            while (!File.Exists(archived))
            {
                Assert.IsLessThan(giveUp, DateTime.UtcNow, "The journal wasn't archived within 60 seconds.");
                await Task.Delay(100);
            }
        }

        public async Task<ServerProcess> StartAsync() => await ServerProcess.StartAsync(this, SettingsFile, Password);

        public Task<(int Code, string Output)> RunToExitAsync(string settingsFile, string password) =>
            RunAsync([ServerDll], ServerEnvironment(settingsFile, password), Root);

        public void Dispose()
        {
            ClientA.Dispose();
            try
            {
                Directory.Delete(Root, recursive: true);
            }
            catch (IOException)
            {
                // A file the killed server still held; the temporary folder is cleared by the system.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    private static string ServerDll => Path.Combine(AppContext.BaseDirectory, "SecretModel.Api.dll");

    private static Dictionary<string, string?> ServerEnvironment(string settingsFile, string password) => new()
    {
        ["SECRETMODEL_SETTINGS"] = settingsFile,
        ["SECRETMODEL_CERT_PASSWORD"] = password,
        ["ASPNETCORE_URLS"] = null,
        ["ASPNETCORE_HTTP_PORTS"] = null,
        ["ASPNETCORE_HTTPS_PORTS"] = null,
    };

    /// <summary>Runs `dotnet` with the arguments to the end, at most 60 seconds; the output is stdout and stderr together.</summary>
    private static async Task<(int Code, string Output)> RunAsync(string[] arguments, Dictionary<string, string?> environment, string workingFolder)
    {
        using Process process = Start(arguments, environment, workingFolder, out StringBuilder output);
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try
        {
            await process.WaitForExitAsync(limit.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw new AssertFailedException("dotnet didn't finish within 60 seconds: " + Snapshot(output));
        }

        process.WaitForExit(); // lets the output handlers finish
        return (process.ExitCode, Snapshot(output));
    }

    private static Process Start(string[] arguments, Dictionary<string, string?> environment, string workingFolder, out StringBuilder output)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            WorkingDirectory = workingFolder,
        };
        foreach (string a in arguments)
        {
            start.ArgumentList.Add(a);
        }

        // The password and settings reach only this process; the test process's environment is never changed.
        start.Environment.Remove("SECRETMODEL_SETTINGS");
        start.Environment.Remove("SECRETMODEL_CERT_PASSWORD");
        foreach ((string name, string? value) in environment)
        {
            if (value is null)
            {
                start.Environment.Remove(name);
            }
            else
            {
                start.Environment[name] = value;
            }
        }

        var text = new StringBuilder();
        var process = new Process { StartInfo = start };
        process.OutputDataReceived += (_, e) => Append(text, e.Data);
        process.ErrorDataReceived += (_, e) => Append(text, e.Data);
        if (!process.Start())
        {
            throw new InvalidOperationException("dotnet didn't start.");
        }

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        output = text;
        return process;
    }

    private static void Append(StringBuilder text, string? line)
    {
        if (line is not null)
        {
            lock (text)
            {
                text.AppendLine(line);
            }
        }
    }

    private static string Snapshot(StringBuilder text)
    {
        lock (text)
        {
            return text.ToString();
        }
    }

    /// <summary>The server, started as its own process; killed when disposed.</summary>
    private sealed partial class ServerProcess : IAsyncDisposable
    {
        private readonly Process process;
        private readonly StringBuilder output;

        private ServerProcess(Process process, StringBuilder output, Uri url)
        {
            this.process = process;
            this.output = output;
            Url = url;
        }

        public Uri Url { get; }

        public static async Task<ServerProcess> StartAsync(ServerFolder folder, string settingsFile, string password)
        {
            Process process = Start([ServerDll], ServerEnvironment(settingsFile, password), folder.Root, out StringBuilder output);
            DateTime giveUp = DateTime.UtcNow.AddSeconds(60);
            while (true)
            {
                Match started = RunningOn().Match(Snapshot(output));
                if (started.Success)
                {
                    return new ServerProcess(process, output, new Uri(started.Groups[1].Value + "/"));
                }

                if (process.HasExited || DateTime.UtcNow > giveUp)
                {
                    string text = Snapshot(output);
                    process.Kill(entireProcessTree: true);
                    process.Dispose();
                    throw new AssertFailedException("The server didn't start: " + text);
                }

                await Task.Delay(100);
            }
        }

        public void AssertThePasswordWasNeverShown() => Assert.DoesNotContain(Password, Snapshot(output), "The server's output shows the certificate password.");

        public async ValueTask DisposeAsync()
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                await process.WaitForExitAsync(limit.Token);
            }

            process.Dispose();
        }

        [GeneratedRegex(@"SecretModel is running in Home mode on (https://127\.0\.0\.1:[0-9]+)")]
        private static partial Regex RunningOn();
    }
}
