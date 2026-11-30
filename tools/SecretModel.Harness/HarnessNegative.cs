// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by
// Edwin West the same day (Task 11, decision D6b). AI-generated.
//
// The harness's negative suite (README §11.1, SM-PS-004): six requests the Home-mode server must
// refuse or answer as cold start, and what came back, in the locked format of
// docs/formats/harness-negative-v1.md. The tool reports what it saw; Invoke-Harness.ps1 decides.

using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;

namespace SecretModel.Harness;

/// <summary>What the six negative requests got. A status is null when no HTTP answer came back.</summary>
public sealed class NegativeResult
{
    /// <summary>A request with no client certificate.</summary>
    public int? NoCertificate { get; set; }

    /// <summary>A request with a certificate on no allowlist.</summary>
    public int? UnlistedCertificate { get; set; }

    /// <summary>No certificate in the handshake, and the client's certificate in an X-ARR-ClientCert header.</summary>
    public int? ForgedHeader { get; set; }

    /// <summary>The client's request with a published test card number as its card token.</summary>
    public int? CardNumber { get; set; }

    /// <summary>Whether that answer's body or headers repeated the card number.</summary>
    public bool CardNumberEchoed { get; set; }

    /// <summary>The same with <c>tok_</c> before the card number.</summary>
    public int? TokenPrefixedCardNumber { get; set; }

    /// <summary>Whether that answer's body or headers repeated the card number.</summary>
    public bool TokenPrefixedCardNumberEchoed { get; set; }

    /// <summary>The other client's request for the client's card.</summary>
    public int? OtherClient { get; set; }

    /// <summary>That answer's verdict, when it was 200 in the locked format (docs/formats/score-response-v1.md).</summary>
    public string? OtherClientVerdict { get; set; }

    /// <summary>Whether that answer's anomaly factors held cold_start_no_history.</summary>
    public bool OtherClientColdStart { get; set; }

    /// <summary>One line of UTF-8 JSON with a newline at the end (docs/formats/harness-negative-v1.md).</summary>
    public string Write()
    {
        var text = new StringBuilder();
        text.Append("{\"no_certificate\":{\"status\":").Append(Number(NoCertificate)).Append('}');
        text.Append(",\"unlisted_certificate\":{\"status\":").Append(Number(UnlistedCertificate)).Append('}');
        text.Append(",\"forged_header\":{\"status\":").Append(Number(ForgedHeader)).Append('}');
        text.Append(",\"card_number\":{\"status\":").Append(Number(CardNumber)).Append(",\"echoed\":").Append(Bool(CardNumberEchoed)).Append('}');
        text.Append(",\"token_prefixed_card_number\":{\"status\":").Append(Number(TokenPrefixedCardNumber)).Append(",\"echoed\":").Append(Bool(TokenPrefixedCardNumberEchoed)).Append('}');
        text.Append(",\"other_client\":{\"status\":").Append(Number(OtherClient))
            .Append(",\"verdict\":").Append(OtherClientVerdict is null ? "null" : "\"" + OtherClientVerdict + "\"")
            .Append(",\"cold_start\":").Append(Bool(OtherClientColdStart)).Append('}');
        text.Append("}\n");
        return text.ToString();
    }

    private static string Number(int? value) => value is { } v ? v.ToString(System.Globalization.CultureInfo.InvariantCulture) : "null";

    private static string Bool(bool value) => value ? "true" : "false";
}

/// <summary>Sends the six negative requests (README §11.1, SM-PS-004).</summary>
public static class HarnessNegative
{
    /// <summary>A published test card number (README §2), used only as input the server must refuse.</summary>
    public const string TestCardDigits = "4111111111111111";

    /// <summary>The header App Service uses for a client certificate (README §1); Home mode must ignore it (SM-AUTH-009).</summary>
    public const string ForgedHeaderName = "X-ARR-ClientCert";

    /// <summary>
    /// Sends the requests, each over its own connection, and reports what came back. First checks
    /// that the server answers at all (<c>/health</c>, with the client's certificate, so that a server
    /// that requires one still answers); if it doesn't, or its certificate isn't the pinned one, throws
    /// <see cref="HttpRequestException"/> before anything is reported. <paramref name="purchase"/> is a
    /// request for one of <paramref name="client"/>'s cards.
    /// </summary>
    public static async Task<NegativeResult> RunAsync(
        Uri server, X509Certificate2 client, X509Certificate2 otherClient, string serverThumbprint, ScoredPurchase purchase, CancellationToken cancellationToken = default)
    {
        using (HttpClient probe = Client(server, serverThumbprint, client))
        using (HttpResponseMessage _ = await probe.GetAsync("health", cancellationToken))
        {
        }

        string body = purchase.Body;
        string transaction, card;
        using (JsonDocument request = JsonDocument.Parse(body))
        {
            transaction = request.RootElement.GetProperty("transaction_token").GetString()!;
            card = request.RootElement.GetProperty("card_token").GetString()!;
        }

        var result = new NegativeResult
        {
            NoCertificate = (await SendAsync(server, serverThumbprint, null, body, null, cancellationToken)).Status,
        };

        using (X509Certificate2 unlisted = Unlisted())
        {
            result.UnlistedCertificate = (await SendAsync(server, serverThumbprint, unlisted, body, null, cancellationToken)).Status;
        }

        string forged = Convert.ToBase64String(client.Export(X509ContentType.Cert));
        result.ForgedHeader = (await SendAsync(server, serverThumbprint, null, body, forged, cancellationToken)).Status;

        Answer plain = await SendAsync(server, serverThumbprint, client, body.Replace(card, TestCardDigits, StringComparison.Ordinal), null, cancellationToken);
        result.CardNumber = plain.Status;
        result.CardNumberEchoed = plain.Repeats(TestCardDigits);

        Answer prefixed = await SendAsync(server, serverThumbprint, client, body.Replace(card, "tok_" + TestCardDigits, StringComparison.Ordinal), null, cancellationToken);
        result.TokenPrefixedCardNumber = prefixed.Status;
        result.TokenPrefixedCardNumberEchoed = prefixed.Repeats(TestCardDigits);

        Answer other = await SendAsync(server, serverThumbprint, otherClient, body, null, cancellationToken);
        result.OtherClient = other.Status;
        if (other.Status == 200 && ScoreAnswer.Read(other.Body, transaction) is { } read)
        {
            result.OtherClientVerdict = read.Verdict;
            result.OtherClientColdStart = read.ColdStart;
        }

        return result;
    }

    private sealed record Answer(int? Status, byte[] Body, string Headers)
    {
        public bool Repeats(string value) =>
            Encoding.UTF8.GetString(Body).Contains(value, StringComparison.Ordinal) || Headers.Contains(value, StringComparison.Ordinal);
    }

    private static async Task<Answer> SendAsync(
        Uri server, string serverThumbprint, X509Certificate2? certificate, string body, string? forgedHeader, CancellationToken cancellationToken)
    {
        try
        {
            using HttpClient http = Client(server, serverThumbprint, certificate);
            using var request = new HttpRequestMessage(HttpMethod.Post, "v1/score") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            if (forgedHeader is not null)
            {
                request.Headers.TryAddWithoutValidation(ForgedHeaderName, forgedHeader);
            }

            using HttpResponseMessage answer = await http.SendAsync(request, cancellationToken);
            byte[] bytes = await answer.Content.ReadAsByteArrayAsync(cancellationToken);
            string headers = string.Join("\n", answer.Headers.Concat(answer.Content.Headers).Select(h => h.Key + ": " + string.Join(",", h.Value)));
            return new Answer((int)answer.StatusCode, bytes, headers);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            // Such as a server that closes the connection during the TLS handshake: no HTTP answer.
            return new Answer(null, [], "");
        }
    }

    /// <summary>An HTTPS client that accepts only the pinned server certificate (README §3.1).</summary>
    private static HttpClient Client(Uri server, string serverThumbprint, X509Certificate2? certificate)
    {
        var tls = new SslClientAuthenticationOptions
        {
            RemoteCertificateValidationCallback = (_, presented, _, _) =>
                presented is not null && string.Equals(presented.GetCertHashString(HashAlgorithmName.SHA256), serverThumbprint, StringComparison.OrdinalIgnoreCase),
        };
        if (certificate is not null)
        {
            tls.ClientCertificates = [certificate];
            tls.LocalCertificateSelectionCallback = (_, _, _, _, _) => certificate;
        }

        return new HttpClient(new SocketsHttpHandler { SslOptions = tls }) { BaseAddress = server, Timeout = TimeSpan.FromSeconds(30) };
    }

    /// <summary>
    /// A self-signed client certificate made for this run, on no allowlist. No file is written: it
    /// goes through PKCS #12 in memory so that Windows' TLS can use its key, as for a loaded .pfx.
    /// </summary>
    private static X509Certificate2 Unlisted()
    {
        using RSA key = RSA.Create(2048);
        var request = new CertificateRequest("CN=harness-unlisted", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension([new Oid("1.3.6.1.5.5.7.3.2")], critical: false));
        using X509Certificate2 made = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
        return X509CertificateLoader.LoadPkcs12(made.Export(X509ContentType.Pkcs12), null);
    }
}
