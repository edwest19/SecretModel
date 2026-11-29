// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29, from the design approved by
// Edwin West on 2026-11-29 (Task 10, decisions 3, 5 and 10). AI-generated.
//
// The harness's calls to the server (README §11.1, SM-PS-003): each purchase to score is sent as
// its own POST /v1/score, over TLS that presents the client's certificate and accepts only the
// server certificate with the pinned SHA-256 thumbprint. Each answer is read against the locked
// format (docs/formats/score-response-v1.md) and counted. The counts are written in the format of
// docs/formats/harness-counts-v1.md, for the script to check.

using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;

namespace SecretModel.Harness;

/// <summary>How the answers for one kind of purchase came out.</summary>
public sealed class KindCounts
{
    public int Legit { get; set; }

    public int Review { get; set; }

    public int FraudSuspected { get; set; }

    /// <summary>Answers whose anomaly factors hold <c>cold_start_no_history</c>.</summary>
    public int ColdStart { get; set; }

    /// <summary>Answers that weren't 200, or weren't in the locked format for that transaction.</summary>
    public int Failed { get; set; }

    public int Total => Legit + Review + FraudSuspected + Failed;
}

/// <summary>The counts for every kind of purchase, written as docs/formats/harness-counts-v1.md locks.</summary>
public sealed class HarnessCounts
{
    public KindCounts Habitual { get; } = new();

    public KindCounts Takeover { get; } = new();

    public KindCounts UnknownCard { get; } = new();

    public KindCounts For(ScoredKind kind) => kind switch
    {
        ScoredKind.Habitual => Habitual,
        ScoredKind.Takeover => Takeover,
        ScoredKind.UnknownCard => UnknownCard,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    /// <summary>One line of UTF-8 JSON with a newline at the end (docs/formats/harness-counts-v1.md).</summary>
    public string Write()
    {
        var text = new StringBuilder();
        text.Append('{');
        Append(text, "habitual", Habitual);
        text.Append(',');
        Append(text, "takeover", Takeover);
        text.Append(',');
        Append(text, "unknown_card", UnknownCard);
        text.Append("}\n");
        return text.ToString();
    }

    private static void Append(StringBuilder text, string name, KindCounts c) =>
        text.Append(System.Globalization.CultureInfo.InvariantCulture,
            $"\"{name}\":{{\"legit\":{c.Legit},\"review\":{c.Review},\"fraud_suspected\":{c.FraudSuspected},\"cold_start\":{c.ColdStart},\"failed\":{c.Failed}}}");
}

/// <summary>Reads a 200 answer against the locked format, docs/formats/score-response-v1.md.</summary>
public static class ScoreAnswer
{
    public const string ColdStartFactor = "cold_start_no_history";

    private static readonly string[] Names =
        ["transaction_token", "fraud_score", "verdict", "confidence", "anomaly_factors", "window_log_likelihood", "baseline_tail", "expected_range", "viterbi_path"];

    private static readonly string[] Verdicts = ["LEGIT", "REVIEW", "FRAUD_SUSPECTED"];

    private static readonly string[] Factors = [ColdStartFactor, "window_in_unusual_tail", "below_all_baseline_windows", "symbol_not_in_history"];

    /// <summary>
    /// The verdict and whether the answer holds <c>cold_start_no_history</c>; or null when the body
    /// isn't one JSON object with exactly the nine properties, in order and of their types, or
    /// answers another transaction.
    /// </summary>
    public static (string Verdict, bool ColdStart)? Read(ReadOnlySpan<byte> body, string transactionToken)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(body.ToArray());
            JsonElement root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            JsonProperty[] properties = [.. root.EnumerateObject()];
            if (!properties.Select(p => p.Name).SequenceEqual(Names))
            {
                return null;
            }

            JsonElement token = properties[0].Value, verdict = properties[2].Value, factors = properties[4].Value, range = properties[7].Value, path = properties[8].Value;
            bool ok =
                token.ValueKind == JsonValueKind.String && token.GetString() == transactionToken
                && properties[1].Value.ValueKind == JsonValueKind.Number
                && verdict.ValueKind == JsonValueKind.String && Verdicts.Contains(verdict.GetString())
                && properties[3].Value.ValueKind == JsonValueKind.Number
                && factors.ValueKind == JsonValueKind.Array && factors.EnumerateArray().All(f => f.ValueKind == JsonValueKind.String && Factors.Contains(f.GetString()))
                && properties[5].Value.ValueKind is JsonValueKind.Number or JsonValueKind.Null
                && properties[6].Value.ValueKind is JsonValueKind.Number or JsonValueKind.Null
                && (range.ValueKind == JsonValueKind.Null || (range.ValueKind == JsonValueKind.Array && range.GetArrayLength() == 2 && range.EnumerateArray().All(n => n.ValueKind == JsonValueKind.Number)))
                && path.ValueKind == JsonValueKind.Array && path.EnumerateArray().All(n => n.ValueKind == JsonValueKind.Number && n.TryGetInt32(out _));
            if (!ok)
            {
                return null;
            }

            return (verdict.GetString()!, factors.EnumerateArray().Any(f => f.GetString() == ColdStartFactor));
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

/// <summary>Sends the purchases to the server and counts the answers.</summary>
public static class HarnessScorer
{
    /// <summary>
    /// Sends each purchase as its own request, in order, and counts the answers. Throws
    /// <see cref="HttpRequestException"/> when the server can't be reached or its certificate isn't
    /// the pinned one, before anything is counted for that request.
    /// </summary>
    public static async Task<HarnessCounts> ScoreAsync(
        Uri server, X509Certificate2 client, string serverThumbprint, IReadOnlyList<ScoredPurchase> purchases, CancellationToken cancellationToken = default)
    {
        var tls = new SslClientAuthenticationOptions
        {
            // Only the pinned server certificate; the test authority is never trusted (README §3.1).
            RemoteCertificateValidationCallback = (_, presented, _, _) =>
                presented is not null && string.Equals(presented.GetCertHashString(HashAlgorithmName.SHA256), serverThumbprint, StringComparison.OrdinalIgnoreCase),
            ClientCertificates = [client],
            LocalCertificateSelectionCallback = (_, _, _, _, _) => client,
        };
        using var http = new HttpClient(new SocketsHttpHandler { SslOptions = tls }) { BaseAddress = server, Timeout = TimeSpan.FromSeconds(30) };
        var counts = new HarnessCounts();
        foreach (ScoredPurchase purchase in purchases)
        {
            string transaction = JsonDocument.Parse(purchase.Body).RootElement.GetProperty("transaction_token").GetString()!;
            using var content = new StringContent(purchase.Body, Encoding.UTF8, "application/json");
            using HttpResponseMessage answer = await http.PostAsync("v1/score", content, cancellationToken);
            byte[] body = await answer.Content.ReadAsByteArrayAsync(cancellationToken);
            KindCounts c = counts.For(purchase.Kind);
            var read = answer.StatusCode == System.Net.HttpStatusCode.OK ? ScoreAnswer.Read(body, transaction) : null;
            if (read is not { } r)
            {
                c.Failed++;
                continue;
            }

            switch (r.Verdict)
            {
                case "LEGIT": c.Legit++; break;
                case "REVIEW": c.Review++; break;
                default: c.FraudSuspected++; break;
            }

            if (r.ColdStart)
            {
                c.ColdStart++;
            }
        }

        return counts;
    }
}
