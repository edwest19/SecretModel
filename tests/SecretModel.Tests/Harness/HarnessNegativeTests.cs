// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by
// Edwin West the same day (Task 11, decision D6b). AI-generated. The bad-settings test checks every
// setting for repetition, 2026-12-04 (PR F, Harness).
//
// Tests for the harness tool's negative command (README §11.1, SM-PS-004): six requests the
// Home-mode server must refuse or answer as cold start, reported in the locked format of
// docs/formats/harness-negative-v1.md. Against the real server, a stand-in that accepts anything, and
// a stand-in that repeats what it was sent. All synthetic; 4111111111111111 is a published test
// card number, used only as input that must be refused.

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using SecretModel.Harness;
using SecretModel.TestCerts;
using SecretModel.Tests.Hosting;

namespace SecretModel.Tests.Harness;

[TestClass]
public sealed class HarnessNegativeTests
{
    // The examples of docs/formats/harness-negative-v1.md, with the byte counts and SHA-256 hashes
    // Python computed for them (2026-11-30), never the C# under test.
    private const string NegativeA = "{\"no_certificate\":{\"status\":401},\"unlisted_certificate\":{\"status\":403},\"forged_header\":{\"status\":401},\"card_number\":{\"status\":400,\"echoed\":false},\"token_prefixed_card_number\":{\"status\":400,\"echoed\":false},\"other_client\":{\"status\":200,\"verdict\":\"REVIEW\",\"cold_start\":true}}\n";
    private const string NegativeB = "{\"no_certificate\":{\"status\":null},\"unlisted_certificate\":{\"status\":200},\"forged_header\":{\"status\":null},\"card_number\":{\"status\":200,\"echoed\":true},\"token_prefixed_card_number\":{\"status\":200,\"echoed\":false},\"other_client\":{\"status\":500,\"verdict\":null,\"cold_start\":false}}\n";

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
    [TestCategory("SM-PS-004")]
    [DataRow(NegativeA, 273, "bfcd55f9f8b8e3563762764373160b0514c831fe5ebfbbfdafe43a2ef08447aa", 401, 403, 401, 400, false, 400, false, 200, "REVIEW", true)]
    [DataRow(NegativeB, 271, "86392a49e240984b5eaeb8cc73597849c97e859784866f8e68cc1b3f9e7bece1", null, 200, null, 200, true, 200, false, 500, null, false)]
    public void Negative_TheDocumentedExamples_GiveTheDocumentedBytes(
        string expected, int bytes, string sha256, int? none, int? unlisted, int? forged, int? card, bool cardEchoed, int? prefixed, bool prefixedEchoed,
        int? other, string? verdict, bool coldStart)
    {
        var result = new NegativeResult
        {
            NoCertificate = none,
            UnlistedCertificate = unlisted,
            ForgedHeader = forged,
            CardNumber = card,
            CardNumberEchoed = cardEchoed,
            TokenPrefixedCardNumber = prefixed,
            TokenPrefixedCardNumberEchoed = prefixedEchoed,
            OtherClient = other,
            OtherClientVerdict = verdict,
            OtherClientColdStart = coldStart,
        };

        byte[] written = Encoding.UTF8.GetBytes(result.Write());
        Assert.AreEqual(expected, result.Write());
        Assert.HasCount(bytes, written);
        Assert.AreEqual(sha256, Convert.ToHexStringLower(SHA256.HashData(written)));
    }

    [TestMethod]
    [TestCategory("SM-PS-004")]
    public async Task Negative_AgainstTheRealServer_GetsEveryAnswerTheServerMustGive()
    {
        // client-a's card is trained, so the other client's cold start isn't merely an empty store.
        await using RunningServer server = await HarnessScoreTests.StartTrainedServerAsync(cards: 1);

        var (code, output, error) = await NegativeAsync(server.Url, TestPki.ClientA, TestPki.ClientB);

        Assert.AreEqual(0, code, error);
        Assert.AreEqual(NegativeA, output);
    }

    [TestMethod]
    [TestCategory("SM-PS-004")]
    public async Task Negative_AServerThatAcceptsAnything_IsReportedAsItAnswered()
    {
        // The stand-in requires a certificate at the handshake, accepts any, and calls everything LEGIT.
        await using StandInServer server = await StandInServer.StartAsync("LEGIT");

        var (code, output, error) = await NegativeAsync(server.Url, TestPki.ClientA, TestPki.ClientB);

        Assert.AreEqual(0, code, error);
        Assert.AreEqual(
            "{\"no_certificate\":{\"status\":null},\"unlisted_certificate\":{\"status\":200},\"forged_header\":{\"status\":null}," +
            "\"card_number\":{\"status\":200,\"echoed\":false},\"token_prefixed_card_number\":{\"status\":200,\"echoed\":false}," +
            "\"other_client\":{\"status\":200,\"verdict\":\"LEGIT\",\"cold_start\":false}}\n",
            output);
    }

    [TestMethod]
    [TestCategory("SM-PS-004")]
    public async Task Negative_ACardNumberRepeatedInTheBodyOrAHeader_IsReportedAsEchoed()
    {
        await using EchoServer server = await EchoServer.StartAsync();

        var (code, output, error) = await NegativeAsync(server.Url, TestPki.ClientA, TestPki.ClientB);

        Assert.AreEqual(0, code, error);
        Assert.AreEqual(
            "{\"no_certificate\":{\"status\":400},\"unlisted_certificate\":{\"status\":400},\"forged_header\":{\"status\":400}," +
            "\"card_number\":{\"status\":400,\"echoed\":true},\"token_prefixed_card_number\":{\"status\":400,\"echoed\":true}," +
            "\"other_client\":{\"status\":400,\"verdict\":null,\"cold_start\":false}}\n",
            output);
        Assert.DoesNotContain(HarnessNegative.TestCardDigits, output + error);
    }

    [TestMethod]
    [TestCategory("SM-PS-004")]
    public async Task Negative_AServerThatIsntThere_Exit2_AndNothingIsReported()
    {
        var (code, output, error) = await NegativeAsync(new Uri("https://127.0.0.1:1"), TestPki.ClientA, TestPki.ClientB);

        Assert.AreEqual(2, code);
        Assert.AreEqual("", output);
        Assert.Contains("Couldn't reach the server", error);
    }

    [TestMethod]
    [TestCategory("SM-PS-004")]
    [DataRow("no --other-client-pfx", "--other-client-pfx", "", "Usage:")]
    [DataRow("an --other-client-pfx that isn't there", "--other-client-pfx", "{missing}", "Couldn't open the other client's .pfx file")]
    [DataRow("an --other-client-pfx with no private key", "--other-client-pfx", "{public}", "The other client's .pfx file holds no private key.")]
    [DataRow("a --client-pfx that isn't there", "--client-pfx", "{missing}", "Couldn't open the client's .pfx file")]
    [DataRow("an option negative doesn't take", "--out", "{root}", "Usage:")]
    [DataRow("an address that is a card number", "--url", "4111111111111111", "--url must be an https address.")]
    public async Task Negative_RefusesBadSettings_Exit2_RepeatingNothing(string what, string option, string value, string expected)
    {
        var settings = new Dictionary<string, string>
        {
            ["--url"] = "https://127.0.0.1:1",
            ["--client-pfx"] = WritePfx(TestPki.ClientA),
            ["--other-client-pfx"] = WritePfx(TestPki.ClientB),
            ["--server-thumbprint"] = TestCertificates.Sha256Thumbprint(TestPki.Server),
            ["--cards"] = "1",
        };
        string publicOnly = Path.Combine(root, "public-only.pfx");
        using (X509Certificate2 bare = X509CertificateLoader.LoadCertificate(TestPki.ClientB.Export(X509ContentType.Cert)))
        {
            File.WriteAllBytes(publicOnly, bare.Export(X509ContentType.Pkcs12, TestPki.Password));
        }

        settings[option] = value
            .Replace("{missing}", Path.Combine(root, "missing.pfx"), StringComparison.Ordinal)
            .Replace("{public}", publicOnly, StringComparison.Ordinal)
            .Replace("{root}", root, StringComparison.Ordinal);
        string[] args = ["negative", .. settings.Where(s => s.Value.Length > 0).SelectMany(s => new[] { s.Key, s.Value })];

        var (code, output, error) = await RunAsync(args, TestPki.Password);

        Assert.AreEqual(2, code, what);
        Assert.AreEqual("", output, what);
        Assert.Contains(expected, error, what);
        Assert.DoesNotContain(HarnessNegative.TestCardDigits, error, what);
        Assert.DoesNotContain(TestPki.Password, error, what);
        foreach (var (name, typed) in settings.Where(s => s.Key != "--cards" && s.Value.Length > 0))  // "1" is too short to search for
        {
            Assert.DoesNotContain(typed, error, $"{what}: {name} is repeated (README §11.1)");
        }
    }

    private async Task<(int Code, string Output, string Error)> NegativeAsync(Uri server, X509Certificate2 client, X509Certificate2 other)
    {
        string[] args =
        [
            "negative", "--url", server.ToString(), "--client-pfx", WritePfx(client), "--other-client-pfx", WritePfx(other),
            "--server-thumbprint", TestCertificates.Sha256Thumbprint(TestPki.Server), "--cards", "1", "--seed", "1", "--history", "300",
        ];
        return await RunAsync(args, TestPki.Password);
    }

    private static async Task<(int Code, string Output, string Error)> RunAsync(string[] args, string password)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        int code = await Task.Run(() => HarnessCommand.Run(args, output, error, name => name == HarnessCommand.PasswordVariable ? password : null));
        return (code, output.ToString(), error.ToString());
    }

    private string WritePfx(X509Certificate2 certificate)
    {
        string path = Path.Combine(root, Guid.NewGuid().ToString("N") + ".pfx");
        File.WriteAllBytes(path, certificate.Export(X509ContentType.Pkcs12, TestPki.Password));
        return path;
    }
}
