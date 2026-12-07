// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29. AI-generated. The negative suite's
// checks (SM-PS-004) and -OtherClientPfx added on 2026-11-30 (Task 11, D6b). The bad-settings test
// checks every setting for repetition, 2026-12-04 (PR F, Harness), and that the test's whole folder is
// left as it was, 2026-12-07 (review group 17, left for later).
//
// Tests for Invoke-Harness.ps1 (README §11.1): each runs the real script as its own process, with
// Windows PowerShell 5.1 and PowerShell 7 on Windows and with PowerShell 7 elsewhere. Against the
// real Home-mode server every check passes; against stand-ins that misbehave the right check fails;
// and every way it can't run gives exit code 2 without touching the journal folder. All synthetic.

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using SecretModel.Harness;
using SecretModel.TestCerts;
using SecretModel.Tests.Hosting;

namespace SecretModel.Tests.Harness;

[TestClass]
public sealed class HarnessScriptTests
{
    private string root = "";
    private string clientFolder = "";
    private string pfx = "";
    private string otherPfx = "";

    [TestInitialize]
    public void CreateRoot()
    {
        root = Path.Combine(Path.GetTempPath(), "SecretModel.Tests", Guid.NewGuid().ToString("N"));
        clientFolder = Path.Combine(root, "journal", "client-a");
        Directory.CreateDirectory(clientFolder);
        pfx = Path.Combine(root, "client-a.pfx");
        File.WriteAllBytes(pfx, TestPki.ClientA.Export(X509ContentType.Pkcs12, TestPki.Password));
        otherPfx = Path.Combine(root, "client-b.pfx");
        File.WriteAllBytes(otherPfx, TestPki.ClientB.Export(X509ContentType.Pkcs12, TestPki.Password));
    }

    [TestCleanup]
    public void DeleteRoot() => Directory.Delete(root, recursive: true);

    [TestMethod]
    [TestCategory("SM-PS-002")]
    [TestCategory("SM-PS-003")]
    [TestCategory("SM-PS-004")]
    [TestCategory("SM-PS-005")]
    [TestCategory("SM-PS-006")]
    public async Task AgainstTheRealHomeModeServer_EveryCheckPasses_Exit0()
    {
        await using RunningServer server = await RunningServer.StartAsync(ingestionInterval: TimeSpan.FromMilliseconds(200));
        string serverClientFolder = Path.Combine(server.JournalFolder, "client-a");
        Directory.CreateDirectory(serverClientFolder);

        // On Windows the second shell's run finds the first run's copy already archived.
        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(server.Url, serverClientFolder), TestPki.Password);

            Assert.AreEqual(0, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("PASS  journal ingested: harness-seed1-cards2.jsonl was archived after", output, shell);
            Assert.Contains("PASS  every answer was 200 in the locked format: 401 of 401", output, shell);
            Assert.Contains("PASS  habitual purchases LEGIT:", output, shell);
            Assert.Contains("PASS  takeover purchases FRAUD_SUSPECTED:", output, shell);
            Assert.Contains("PASS  the card in no journal got REVIEW with cold_start_no_history", output, shell);
            Assert.Contains("PASS  no certificate got 401: 401", output, shell);
            Assert.Contains("PASS  an unlisted certificate got 403: 403", output, shell);
            Assert.Contains("PASS  a forged X-ARR-ClientCert alone got 401 (Home mode): 401", output, shell);
            Assert.Contains("PASS  a card number got 400 and was not repeated: 400", output, shell);
            Assert.Contains("PASS  a tok_-prefixed card number got 400 and was not repeated: 400", output, shell);
            Assert.Contains("PASS  another client's request for this card got REVIEW with cold_start_no_history: 200 REVIEW with cold_start_no_history", output, shell);
            Assert.Contains("RESULT: PASS (11 of 11 checks)", output, shell);
            Assert.DoesNotContain("FAIL", output, shell);
        }

        Assert.HasCount(HarnessScript.Shells.Count, Directory.GetFiles(Path.Combine(serverClientFolder, "archive"), "harness-seed1-cards2*.jsonl"));
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    [TestCategory("SM-PS-004")]
    [TestCategory("SM-PS-005")]
    public async Task AServerThatSaysLegitForEverything_FailsTheTakeoverAndUnknownCardChecks_Exit1()
    {
        await using StandInServer server = await StandInServer.StartAsync("LEGIT");
        await using var mover = new JournalMover(clientFolder, "archive");

        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(server.Url, clientFolder), TestPki.Password);

            Assert.AreEqual(1, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("PASS  every answer was 200 in the locked format: 401 of 401", output, shell);
            Assert.Contains("PASS  habitual purchases LEGIT: 200 of 200 (100.0 %), at least 90 % needed", output, shell);
            Assert.Contains("FAIL  takeover purchases FRAUD_SUSPECTED: 0 of 200 (0.0 %), at least 90 % needed", output, shell);
            Assert.Contains("FAIL  the card in no journal got REVIEW with cold_start_no_history", output, shell);
            // The stand-in requires a certificate at the handshake, accepts any, and calls everything LEGIT.
            Assert.Contains("FAIL  no certificate got 401: no answer", output, shell);
            Assert.Contains("FAIL  an unlisted certificate got 403: 200", output, shell);
            Assert.Contains("FAIL  a forged X-ARR-ClientCert alone got 401 (Home mode): no answer", output, shell);
            Assert.Contains("FAIL  a card number got 400 and was not repeated: 200", output, shell);
            Assert.Contains("FAIL  a tok_-prefixed card number got 400 and was not repeated: 200", output, shell);
            Assert.Contains("FAIL  another client's request for this card got REVIEW with cold_start_no_history: 200 LEGIT", output, shell);
            Assert.Contains("RESULT: FAIL (8 of 11 checks failed)", output, shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    [TestCategory("SM-PS-005")]
    public async Task AServerThatSaysReviewForEverything_FailsTheHabitualTakeoverAndUnknownCardChecks_Exit1()
    {
        await using StandInServer server = await StandInServer.StartAsync("REVIEW");
        await using var mover = new JournalMover(clientFolder, "archive");

        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(server.Url, clientFolder), TestPki.Password);

            Assert.AreEqual(1, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("PASS  every answer was 200 in the locked format: 401 of 401", output, shell);
            Assert.Contains("FAIL  habitual purchases LEGIT: 0 of 200 (0.0 %), at least 90 % needed", output, shell);
            Assert.Contains("FAIL  takeover purchases FRAUD_SUSPECTED: 0 of 200 (0.0 %), at least 90 % needed", output, shell);
            Assert.Contains("FAIL  the card in no journal got REVIEW with cold_start_no_history", output, shell);
            Assert.Contains("FAIL  another client's request for this card got REVIEW with cold_start_no_history: 200 REVIEW", output, shell);
            Assert.Contains("RESULT: FAIL (9 of 11 checks failed)", output, shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    [TestCategory("SM-PS-005")]
    public async Task AServerThatFailsEveryRequest_FailsTheAnswersCheck_Exit1()
    {
        await using StandInServer server = await StandInServer.StartAsync(verdict: null);
        await using var mover = new JournalMover(clientFolder, "archive");

        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(server.Url, clientFolder), TestPki.Password);

            Assert.AreEqual(1, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("FAIL  every answer was 200 in the locked format: 0 of 401", output, shell);
            Assert.Contains("FAIL  another client's request for this card got REVIEW with cold_start_no_history: 500", output, shell);
            Assert.Contains("RESULT: FAIL (10 of 11 checks failed)", output, shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-002")]
    public async Task AnEarlierQuarantinedCopy_DoesNotFailARunWhoseCopyIsArchived()
    {
        await using var mover = new JournalMover(clientFolder, "archive");
        string quarantine = Path.Combine(clientFolder, "quarantine");
        Directory.CreateDirectory(quarantine);
        using (FileStream earlier = File.Create(Path.Combine(quarantine, "harness-seed1-cards2.jsonl")))
        {
            HarnessData.WriteJournal(earlier, 2, 1, 300);
        }

        foreach (string shell in HarnessScript.Shells)
        {
            var (_, output, error) = await HarnessScript.RunAsync(shell, Arguments(new Uri("https://127.0.0.1:1"), clientFolder), TestPki.Password);

            Assert.Contains("PASS  journal ingested: harness-seed1-cards2.jsonl was archived after", output, $"{shell}:\n{output}\n{error}");
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-002")]
    public async Task AJournalThatVanishes_IsNotTakenAsIngested_EvenWithAnEarlierArchivedCopy()
    {
        string archive = Path.Combine(clientFolder, "archive");
        Directory.CreateDirectory(archive);
        using (FileStream earlier = File.Create(Path.Combine(archive, "harness-seed1-cards2.jsonl")))
        {
            HarnessData.WriteJournal(earlier, 2, 1, 300);
        }

        await using var mover = new JournalMover(clientFolder, to: null);

        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(new Uri("https://127.0.0.1:1"), clientFolder, waitSeconds: "3"), TestPki.Password);

            Assert.AreEqual(1, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("FAIL  journal ingested: harness-seed1-cards2.jsonl was not ingested within 3 s", output, shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-002")]
    [TestCategory("SM-PS-005")]
    public async Task AJournalNobodyIngests_FailsAtTheTimeLimit_Exit1_AndIsLeftForTheServer()
    {
        foreach (string shell in HarnessScript.Shells)
        {
            string folder = Path.Combine(root, "journal", "client-" + shell.Replace('.', '-'));
            Directory.CreateDirectory(folder);

            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(new Uri("https://127.0.0.1:1"), folder, waitSeconds: "2"), TestPki.Password);

            Assert.AreEqual(1, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("FAIL  journal ingested: harness-seed1-cards2.jsonl was not ingested within 2 s", output, shell);
            Assert.Contains("RESULT: FAIL (the journal check failed, so nothing was scored)", output, shell);
            CollectionAssert.AreEqual(new[] { "harness-seed1-cards2.jsonl" }, Directory.GetFileSystemEntries(folder).Select(Path.GetFileName).ToArray(), shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-002")]
    [TestCategory("SM-PS-005")]
    public async Task AJournalTheServerQuarantines_Fails_Exit1()
    {
        await using var mover = new JournalMover(clientFolder, "quarantine");

        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(new Uri("https://127.0.0.1:1"), clientFolder), TestPki.Password);

            Assert.AreEqual(1, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("FAIL  journal ingested: harness-seed1-cards2.jsonl was quarantined by the server", output, shell);
            Assert.Contains("RESULT: FAIL (the journal check failed, so nothing was scored)", output, shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-004")]
    public async Task AServerThatRepeatsTheCardNumber_FailsBothCardNumberChecks_Exit1()
    {
        // The stand-in answers every request with 400, repeating it in its body or a header.
        await using EchoServer server = await EchoServer.StartAsync();
        await using var mover = new JournalMover(clientFolder, "archive");

        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(server.Url, clientFolder), TestPki.Password);

            Assert.AreEqual(1, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("FAIL  a card number got 400 and was not repeated: 400, repeated", output, shell);
            Assert.Contains("FAIL  a tok_-prefixed card number got 400 and was not repeated: 400, repeated", output, shell);
            Assert.DoesNotContain(HarnessNegative.TestCardDigits, output + error, shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-004")]
    [TestCategory("SM-PS-005")]
    public async Task AnOtherClientPfxTheToolCantOpen_Exit2_AfterScoring_WithNoResult()
    {
        await using StandInServer server = await StandInServer.StartAsync("LEGIT");
        await using var mover = new JournalMover(clientFolder, "archive");
        File.WriteAllText(otherPfx, "not a .pfx file");

        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(server.Url, clientFolder), TestPki.Password);

            Assert.AreEqual(2, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("PASS  journal ingested", output, shell);
            Assert.Contains("Can't run: the negative suite stopped", output, shell);
            Assert.DoesNotContain("RESULT", output, shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-005")]
    public async Task AServerThatIsntThere_Exit2_AfterTheJournalIsIngested()
    {
        await using var mover = new JournalMover(clientFolder, "archive");

        foreach (string shell in HarnessScript.Shells)
        {
            var (code, output, error) = await HarnessScript.RunAsync(shell, Arguments(new Uri("https://127.0.0.1:1"), clientFolder), TestPki.Password);

            Assert.AreEqual(2, code, $"{shell}:\n{output}\n{error}");
            Assert.Contains("PASS  journal ingested", output, shell);
            Assert.Contains("Can't run: scoring stopped", output, shell);
            Assert.DoesNotContain("RESULT", output, shell);
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-005")]
    [DataRow("no password", "-ServerUrl", null, "Can't run: set SECRETMODEL_CERT_PASSWORD first")]
    [DataRow("no -ServerUrl", "-ServerUrl", "", "Can't run: missing -ServerUrl.")]
    [DataRow("no -JournalFolder", "-JournalFolder", "", "Can't run: missing -JournalFolder.")]
    [DataRow("a -ClientPfx that isn't there", "-ClientPfx", "{root}/missing.pfx", "Can't run: -ClientPfx isn't a file.")]
    [DataRow("no -OtherClientPfx", "-OtherClientPfx", "", "Can't run: missing -OtherClientPfx.")]
    [DataRow("an -OtherClientPfx that isn't there", "-OtherClientPfx", "{root}/missing.pfx", "Can't run: -OtherClientPfx isn't a file.")]
    [DataRow("a -JournalFolder that isn't there", "-JournalFolder", "{root}/missing", "Can't run: -JournalFolder isn't a folder.")]
    [DataRow("-WaitSeconds 0", "-WaitSeconds", "0", "Can't run: -WaitSeconds must be a whole number of seconds, 1 or more.")]
    [DataRow("-Cards 0", "-Cards", "0", "Can't run: the harness tool refused the settings.")]
    [DataRow("-Cards as a card number", "-Cards", "4111111111111111", "Can't run: the harness tool refused the settings.")]
    [DataRow("an unknown argument", "-Bogus", "1", "Can't run: an argument isn't one of the harness's parameters.")]
    public async Task ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing(string what, string parameter, string? value, string expected)
    {
        var settings = new Dictionary<string, string>
        {
            ["-ServerUrl"] = "https://127.0.0.1:1",
            ["-ClientPfx"] = pfx,
            ["-OtherClientPfx"] = otherPfx,
            ["-ServerThumbprint"] = TestCertificates.Sha256Thumbprint(TestPki.Server),
            ["-JournalFolder"] = clientFolder,
            ["-Cards"] = "2",
            ["-WaitSeconds"] = "5",
            ["-ToolDll"] = HarnessScript.ToolDll,
        };
        string? password = TestPki.Password;
        if (value is null)
        {
            password = null;
        }
        else
        {
            settings[parameter] = value.Replace("{root}", root, StringComparison.Ordinal);
        }

        // Everything in the test's folder (the .pfx files and the journal folder), so that a folder
        // created or a file written anywhere in it, such as a -JournalFolder that isn't there, fails.
        string[] before = Snapshot(root);
        foreach (string shell in HarnessScript.Shells)
        {
            string[] arguments = [.. settings.Where(s => s.Value.Length > 0).SelectMany(s => new[] { s.Key, s.Value })];
            var (code, output, error) = await HarnessScript.RunAsync(shell, arguments, password);

            Assert.AreEqual(2, code, $"{shell}, {what}:\n{output}\n{error}");
            Assert.Contains(expected, output, $"{shell}, {what}");
            Assert.IsEmpty(Directory.GetFileSystemEntries(clientFolder), $"{shell}, {what}");
            CollectionAssert.AreEqual(before, Snapshot(root), $"{shell}, {what}: the test's folder changed");
            Assert.DoesNotContain("4111111111111111", output + error, $"{shell}, {what}");

            // Every value typed is never repeated (README §11.1). One-character values ("0", "2", "5")
            // can't be searched for.
            foreach (string typed in arguments.Where(a => a.Length > 1 && !a.StartsWith('-')).Append("Bogus"))
            {
                Assert.DoesNotContain(typed, output + error, $"{shell}, {what}: {typed} is repeated");
            }
        }
    }

    // Every entry under the folder, by its relative path, with each file's SHA-256, in ordinal order.
    private static string[] Snapshot(string folder) =>
    [
        .. Directory.EnumerateFileSystemEntries(folder, "*", SearchOption.AllDirectories)
            .Select(p => Path.GetRelativePath(folder, p) + (File.Exists(p) ? " " + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))) : " folder"))
            .Order(StringComparer.Ordinal),
    ];

    private string[] Arguments(Uri server, string journalFolder, string waitSeconds = "60") =>
    [
        "-ServerUrl", server.ToString(), "-ClientPfx", pfx, "-OtherClientPfx", otherPfx, "-ServerThumbprint", TestCertificates.Sha256Thumbprint(TestPki.Server),
        "-JournalFolder", journalFolder, "-Cards", "2", "-Seed", "1", "-History", "300", "-WaitSeconds", waitSeconds, "-ToolDll", HarnessScript.ToolDll,
    ];
}
