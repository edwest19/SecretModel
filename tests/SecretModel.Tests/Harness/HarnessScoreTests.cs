// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29; the bad-settings test checks
// that nothing typed is repeated, 2026-12-03, after the independent review; the expected counts built
// without HarnessCounts.For, and every setting checked for repetition, 2026-12-04 (PR F, Harness). AI-generated.
//
// Tests for the harness tool's score command (README §11.1, SM-PS-003): it sends every purchase to
// the real Home-mode server over TLS with the client's certificate, accepts only the pinned server
// certificate, reads each answer against the locked format (docs/formats/score-response-v1.md), and
// prints the counts in the locked format of docs/formats/harness-counts-v1.md. All synthetic.

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using SecretModel.Core.Scoring;
using SecretModel.Harness;
using SecretModel.Synthetic;
using SecretModel.TestCerts;
using SecretModel.Tests.Hosting;

namespace SecretModel.Tests.Harness;

[TestClass]
public sealed class HarnessScoreTests
{
    // The examples of docs/formats/harness-counts-v1.md, with the byte counts and SHA-256 hashes
    // Python computed for them (2026-11-29), never the C# under test.
    private const string CountsA = "{\"habitual\":{\"legit\":1939,\"review\":41,\"fraud_suspected\":20,\"cold_start\":0,\"failed\":0},\"takeover\":{\"legit\":0,\"review\":6,\"fraud_suspected\":1994,\"cold_start\":0,\"failed\":0},\"unknown_card\":{\"legit\":0,\"review\":1,\"fraud_suspected\":0,\"cold_start\":1,\"failed\":0}}\n";
    private const string CountsB = "{\"habitual\":{\"legit\":0,\"review\":0,\"fraud_suspected\":0,\"cold_start\":0,\"failed\":200},\"takeover\":{\"legit\":0,\"review\":0,\"fraud_suspected\":0,\"cold_start\":0,\"failed\":200},\"unknown_card\":{\"legit\":0,\"review\":0,\"fraud_suspected\":0,\"cold_start\":0,\"failed\":1}}\n";

    // The examples of docs/formats/score-response-v1.md.
    private const string AnswerA = "{\"transaction_token\":\"tok_txn_feedfacefeedfacefeed0001\",\"fraud_score\":1,\"verdict\":\"FRAUD_SUSPECTED\",\"confidence\":0.999,\"anomaly_factors\":[\"window_in_unusual_tail\",\"below_all_baseline_windows\",\"symbol_not_in_history\"],\"window_log_likelihood\":-9.375,\"baseline_tail\":5E-05,\"expected_range\":[-6.5,-2.125],\"viterbi_path\":[3]}";
    private const string AnswerB = "{\"transaction_token\":\"tok_txn_feedfacefeedfacefeed0002\",\"fraud_score\":0,\"verdict\":\"LEGIT\",\"confidence\":0.3333333333333333,\"anomaly_factors\":[],\"window_log_likelihood\":-3.0625,\"baseline_tail\":0.6,\"expected_range\":[-5.5,-1.75],\"viterbi_path\":[0,2,2,1]}";
    private const string AnswerC = "{\"transaction_token\":\"tok_txn_feedfacefeedfacefeed0003\",\"fraud_score\":0.5,\"verdict\":\"REVIEW\",\"confidence\":0,\"anomaly_factors\":[\"cold_start_no_history\"],\"window_log_likelihood\":null,\"baseline_tail\":null,\"expected_range\":null,\"viterbi_path\":[]}";

    private string root = "";

    [TestInitialize]
    public void CreateRoot()
    {
        root = Path.Combine(Path.GetTempPath(), "SecretModel.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
    }

    [TestCleanup]
    public void DeleteRoot() => Directory.Delete(root, recursive: true);

    [TestMethod]
    [TestCategory("SM-PS-003")]
    [DataRow(CountsA, 254, "31a336857312e024f852516bd655a329a97a668cb53ae37955f7c5431f062f61", 1939, 41, 20, 0, 0, 0, 6, 1994, 0, 0, 0, 1, 0, 1, 0)]
    [DataRow(CountsB, 250, "b9f3daa324059226766198ec2f87602406d377fd9c252ed546f59418932d265e", 0, 0, 0, 0, 200, 0, 0, 0, 0, 200, 0, 0, 0, 0, 1)]
    public void Counts_TheDocumentedExamples_GiveTheDocumentedBytes(
        string expected, int bytes, string sha256,
        int hl, int hr, int hf, int hc, int hx, int tl, int tr, int tf, int tc, int tx, int ul, int ur, int uf, int uc, int ux)
    {
        var counts = new HarnessCounts();
        Fill(counts.Habitual, hl, hr, hf, hc, hx);
        Fill(counts.Takeover, tl, tr, tf, tc, tx);
        Fill(counts.UnknownCard, ul, ur, uf, uc, ux);

        byte[] written = Encoding.UTF8.GetBytes(counts.Write());
        Assert.AreEqual(expected, counts.Write());
        Assert.HasCount(bytes, written);
        Assert.AreEqual(sha256, Convert.ToHexStringLower(SHA256.HashData(written)));
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    [DataRow(AnswerA, "tok_txn_feedfacefeedfacefeed0001", "FRAUD_SUSPECTED", false)]
    [DataRow(AnswerB, "tok_txn_feedfacefeedfacefeed0002", "LEGIT", false)]
    [DataRow(AnswerC, "tok_txn_feedfacefeedfacefeed0003", "REVIEW", true)]
    public void Answer_TheLockedFormatsExamples_AreRead(string body, string token, string verdict, bool coldStart)
    {
        Assert.AreEqual<(string, bool)?>((verdict, coldStart), ScoreAnswer.Read(Encoding.UTF8.GetBytes(body), token));
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    [DataRow("another transaction", "tok_txn_feedfacefeedfacefeed0003", "tok_txn_feedfacefeedfacefeed0009")]
    [DataRow("a verdict not in the format", "\"REVIEW\"", "\"MAYBE\"")]
    [DataRow("a property missing", "\"confidence\":0,", "")]
    [DataRow("a property added", "\"viterbi_path\":[]}", "\"viterbi_path\":[],\"extra\":1}")]
    [DataRow("two numbers swapped", "\"fraud_score\":0.5,\"verdict\":\"REVIEW\",\"confidence\":0", "\"confidence\":0,\"verdict\":\"REVIEW\",\"fraud_score\":0.5")]
    [DataRow("a number as text", "\"fraud_score\":0.5", "\"fraud_score\":\"0.5\"")]
    [DataRow("a factor not in the format", "\"cold_start_no_history\"", "\"brand_new_factor\"")]
    [DataRow("a range of one number", "\"expected_range\":null", "\"expected_range\":[1]")]
    [DataRow("a path of fractions", "\"viterbi_path\":[]", "\"viterbi_path\":[0.5]")]
    [DataRow("not JSON", "{\"transaction_token\"", "{transaction_token")]
    public void Answer_NotInTheLockedFormat_IsNotRead(string what, string old, string replacement)
    {
        Assert.Contains(old, AnswerC, what);
        string body = AnswerC.Replace(old, replacement, StringComparison.Ordinal);

        Assert.IsNull(ScoreAnswer.Read(Encoding.UTF8.GetBytes(body), "tok_txn_feedfacefeedfacefeed0003"), what);
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    public async Task Score_AgainstTheRealServer_CountsEveryAnswer_AsTheScorerGivesThem()
    {
        await using RunningServer server = await StartTrainedServerAsync(cards: 2);
        HarnessCounts expected = Expected(cards: 2);

        // A swap of habitual and takeover must show: the two kinds' expected counts differ.
        Assert.AreNotEqual(
            (expected.Habitual.Legit, expected.Habitual.Review, expected.Habitual.FraudSuspected),
            (expected.Takeover.Legit, expected.Takeover.Review, expected.Takeover.FraudSuspected));

        var (code, output, error) = await ScoreAsync(server, TestPki.ClientA, cards: 2);

        Assert.AreEqual(0, code, error);
        Assert.AreEqual(expected.Write(), output);
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    public async Task Score_AClientTheServerRefuses_CountsEveryAnswerAsFailed()
    {
        await using RunningServer server = await StartTrainedServerAsync(cards: 2);

        var (code, output, error) = await ScoreAsync(server, TestPki.Unlisted, cards: 2);

        Assert.AreEqual(0, code, error);
        Assert.AreEqual(CountsB, output);
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    public async Task Score_AServerCertificateThatIsntPinned_IsRefused_AndNothingIsCounted()
    {
        await using RunningServer server = await RunningServer.StartAsync();

        var (code, output, error) = await ScoreAsync(server, TestPki.ClientA, cards: 1, serverThumbprint: TestCertificates.Sha256Thumbprint(TestPki.ClientA));

        Assert.AreEqual(2, code);
        Assert.AreEqual("", output);
        Assert.Contains("isn't the pinned one", error);
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    public async Task Score_AServerThatIsntThere_Exit2_AndNothingIsCounted()
    {
        string pfx = WritePfx(TestPki.ClientA);
        string[] args = ["score", "--url", "https://127.0.0.1:1", "--client-pfx", pfx, "--server-thumbprint", TestCertificates.Sha256Thumbprint(TestPki.Server), "--cards", "1"];

        var (code, output, _) = await RunAsync(args, TestPki.Password);

        Assert.AreEqual(2, code);
        Assert.AreEqual("", output);
    }

    [TestMethod]
    [TestCategory("SM-PS-003")]
    [DataRow("no password", "", "--url", "https://127.0.0.1:1", "Set SECRETMODEL_CERT_PASSWORD first")]
    [DataRow("a wrong password", "not-the-password", "--url", "https://127.0.0.1:1", "Couldn't open the client's .pfx file")]
    [DataRow("an http address", TestPki.Password, "--url", "http://127.0.0.1:1", "--url must be an https address.")]
    [DataRow("not an address", TestPki.Password, "--url", "4111111111111111", "--url must be an https address.")]
    [DataRow("a short thumbprint", TestPki.Password, "--server-thumbprint", "ABCDEF", "64 hex digits")]
    [DataRow("64 characters that aren't hex", TestPki.Password, "--server-thumbprint", "ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ", "64 hex digits")]
    [DataRow("a .pfx that isn't there", TestPki.Password, "--client-pfx", "{missing}", "Couldn't open the client's .pfx file")]
    [DataRow("an option score doesn't take", TestPki.Password, "--out", "{root}", "Usage:")]
    public async Task Score_RefusesBadSettings_Exit2_RepeatingNothing(string what, string password, string option, string value, string expected)
    {
        var settings = new Dictionary<string, string>
        {
            ["--url"] = "https://127.0.0.1:1",
            ["--client-pfx"] = WritePfx(TestPki.ClientA),
            ["--server-thumbprint"] = TestCertificates.Sha256Thumbprint(TestPki.Server),
            ["--cards"] = "1",
        };
        settings[option] = value.Replace("{missing}", Path.Combine(root, "missing.pfx"), StringComparison.Ordinal).Replace("{root}", root, StringComparison.Ordinal);
        string[] args = ["score", .. settings.SelectMany(s => new[] { s.Key, s.Value })];

        var (code, output, error) = await RunAsync(args, password);

        Assert.AreEqual(2, code, what);
        Assert.AreEqual("", output, what);
        Assert.Contains(expected, error, what);
        Assert.DoesNotContain("4111111111111111", error, what);
        Assert.DoesNotContain(settings[option], error, $"{what}: what was typed is never repeated (README §11.1)");
        foreach (var (name, typed) in settings.Where(s => s.Key != "--cards"))  // "1" is too short to search for
        {
            Assert.DoesNotContain(typed, error, $"{what}: {name} is repeated");
        }

        if (password.Length > 0)
        {
            Assert.DoesNotContain(password, error, what);  // with no password there is nothing to repeat
        }
    }

    /// <summary>A server whose journal of <paramref name="cards"/> harness cards (seed 1, 300 purchases) has been ingested.</summary>
    internal static async Task<RunningServer> StartTrainedServerAsync(int cards)
    {
        RunningServer server = await RunningServer.StartAsync((_, settings) =>
        {
            string client = Path.Combine(settings["SecretModel:JournalFolder"]!, "client-a");
            Directory.CreateDirectory(client);
            using FileStream file = File.Create(Path.Combine(client, HarnessData.FileName(1, cards)));
            HarnessData.WriteJournal(file, cards, 1, 300);
        });
        string archived = Path.Combine(server.JournalFolder, "client-a", "archive", HarnessData.FileName(1, cards));
        for (int i = 0; i < 600 && !File.Exists(archived); i++)
        {
            await Task.Delay(50);
        }

        Assert.IsTrue(File.Exists(archived), "The server didn't ingest the harness journal within 30 seconds.");
        return server;
    }

    // The counts the server's own scorer gives, computed here in-process from the same shoppers. Each
    // card's purchases are told apart by position, as README §11.1 orders them (100 habitual, then 100
    // takeover), not by HarnessCounts.For, the tool's own mapping.
    private static HarnessCounts Expected(int cards)
    {
        var options = new ScoringOptions();
        var counts = new HarnessCounts();
        IReadOnlyList<ScoredPurchase> purchases = HarnessData.ScoredPurchases(cards, 1, 300);
        for (int c = 0; c < cards; c++)
        {
            CardProfile profile = CardProfile.Build(new SyntheticShopper(1UL + (ulong)c).History(300), options);
            for (int i = 0; i < 200; i++)
            {
                ScoredPurchase p = purchases[c * 200 + i];
                var t = Core.Journal.JournalFile.ReadTransaction(Encoding.UTF8.GetBytes(p.Body)).Transaction!;
                int symbol = Core.Features.Quantizer.ToSymbol(t.AmountBin, t.MerchantCategory, t.Hour, t.IsOnline);
                Verdict v = FraudScorer.Classify(FraudScorer.Score(profile, symbol, options).FraudScore, options);
                KindCounts k = i < 100 ? counts.Habitual : counts.Takeover;
                if (v == Verdict.Legit) k.Legit++;
                else if (v == Verdict.Review) k.Review++;
                else k.FraudSuspected++;
            }
        }

        counts.UnknownCard.Review = 1;
        counts.UnknownCard.ColdStart = 1;
        return counts;
    }

    private async Task<(int Code, string Output, string Error)> ScoreAsync(RunningServer server, X509Certificate2 client, int cards, string? serverThumbprint = null)
    {
        string[] args =
        [
            "score", "--url", server.Url.ToString(), "--client-pfx", WritePfx(client),
            "--server-thumbprint", serverThumbprint ?? TestCertificates.Sha256Thumbprint(TestPki.Server),
            "--cards", cards.ToString(System.Globalization.CultureInfo.InvariantCulture), "--seed", "1", "--history", "300",
        ];
        return await RunAsync(args, TestPki.Password);
    }

    private static async Task<(int Code, string Output, string Error)> RunAsync(string[] args, string password)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        int code = await Task.Run(() => HarnessCommand.Run(args, output, error, name => name == HarnessCommand.PasswordVariable && password.Length > 0 ? password : null));
        return (code, output.ToString(), error.ToString());
    }

    private string WritePfx(X509Certificate2 certificate)
    {
        string path = Path.Combine(root, Guid.NewGuid().ToString("N") + ".pfx");
        File.WriteAllBytes(path, certificate.Export(X509ContentType.Pkcs12, TestPki.Password));
        return path;
    }

    private static void Fill(KindCounts k, int legit, int review, int fraud, int coldStart, int failed)
    {
        k.Legit = legit;
        k.Review = review;
        k.FraudSuspected = fraud;
        k.ColdStart = coldStart;
        k.Failed = failed;
    }
}
