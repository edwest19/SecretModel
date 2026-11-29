// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29, from the design approved by
// Edwin West on 2026-11-29 (Task 10, decisions 4 and 5). AI-generated.
//
// The harness's synthetic data (README §11.1, SM-PS-001): a journal for N cards, one synthetic
// shopper per seed, and the purchases to score afterwards. Everything is made up: the tokens come
// from SHA-256 over a label, so the harness holds no vault secret and no card number, and the same
// arguments always give the same bytes.

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SecretModel.Core.Features;
using SecretModel.Synthetic;

namespace SecretModel.Harness;

/// <summary>What one scored purchase is: a later habitual purchase, a takeover, or a card in no journal.</summary>
public enum ScoredKind
{
    Habitual,
    Takeover,
    UnknownCard,
}

/// <summary>One purchase to score: its kind and the request body (README §3.2), UTF-8 JSON.</summary>
public sealed record ScoredPurchase(ScoredKind Kind, string Body);

/// <summary>The harness's journal and the purchases to score (README §11.1).</summary>
public static class HarnessData
{
    public const int MaxCards = 1_000;
    public const long MaxHistory = 100_000;
    public const int HabitualPerCard = 100;
    public const int TakeoverPerCard = 100;

    // A seed of at most 12 digits keeps the file name free of a run of 13 digits (README §8.2).
    public const ulong MaxSeed = 999_999_999_999;

    /// <summary>Why these arguments can't be used, or null.</summary>
    public static string? Problem(int cards, ulong firstSeed, long history)
    {
        if (cards is < 1 or > MaxCards)
        {
            return $"--cards must be 1 to {MaxCards}.";
        }

        if (history is < 1 or > MaxHistory)
        {
            return $"--history must be 1 to {MaxHistory}.";
        }

        if (firstSeed > MaxSeed)
        {
            return $"--seed must be 0 to {MaxSeed}.";
        }

        return null;
    }

    /// <summary>The journal's file name, which follows README §8.2.</summary>
    public static string FileName(ulong firstSeed, int cards) =>
        string.Create(CultureInfo.InvariantCulture, $"harness-seed{firstSeed}-cards{cards}.jsonl");

    /// <summary>
    /// Writes the journal (docs/formats/journal-v1.md): for each seed from <paramref name="firstSeed"/>,
    /// one card whose first <paramref name="history"/> synthetic purchases are its lines, seq 1 upwards.
    /// </summary>
    public static void WriteJournal(Stream output, int cards, ulong firstSeed, long history)
    {
        Check(cards, firstSeed, history);
        using var writer = new StreamWriter(output, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), leaveOpen: true) { NewLine = "\n" };
        for (int c = 0; c < cards; c++)
        {
            ulong seed = firstSeed + (ulong)c;
            var shopper = new SyntheticShopper(seed);
            string customer = Token("cus", seed, 0);
            string card = Token("card", seed, 0);
            for (long seq = 1; seq <= history; seq++)
            {
                Purchase p = shopper.Next();
                writer.Write("{\"seq\":");
                writer.Write(seq.ToString(CultureInfo.InvariantCulture));
                writer.Write(',');
                WriteFields(writer, Token("txn", seed, seq), customer, card, p, Hour(p.TimeBucket, seq));
                writer.Write('\n');
            }
        }
    }

    /// <summary>
    /// The purchases to score after the journal is ingested: for each card, its next
    /// <see cref="HabitualPerCard"/> habitual purchases and then <see cref="TakeoverPerCard"/>
    /// takeover purchases (README §7.1), then one purchase on a card that is in no harness journal.
    /// Transaction tokens continue each card's seq numbering, so none repeats a journal line's.
    /// </summary>
    public static IReadOnlyList<ScoredPurchase> ScoredPurchases(int cards, ulong firstSeed, long history)
    {
        Check(cards, firstSeed, history);
        var purchases = new List<ScoredPurchase>(cards * (HabitualPerCard + TakeoverPerCard) + 1);
        for (int c = 0; c < cards; c++)
        {
            ulong seed = firstSeed + (ulong)c;
            var shopper = new SyntheticShopper(seed);
            for (long i = 0; i < history; i++)
            {
                shopper.Next();
            }

            string customer = Token("cus", seed, 0);
            string card = Token("card", seed, 0);
            long n = history;
            for (int i = 0; i < HabitualPerCard; i++)
            {
                n++;
                purchases.Add(new ScoredPurchase(ScoredKind.Habitual, Body(Token("txn", seed, n), customer, card, shopper.Next(), n)));
            }

            for (int i = 0; i < TakeoverPerCard; i++)
            {
                n++;
                purchases.Add(new ScoredPurchase(ScoredKind.Takeover, Body(Token("txn", seed, n), customer, card, shopper.Anomaly(AnomalyKind.Takeover), n)));
            }
        }

        // A card in no harness journal: its tokens use their own label, never a seed's.
        var usual = new Purchase(AmountBin: 3, MccGroup: 0, TimeBucket: 2, IsOnline: false);
        purchases.Add(new ScoredPurchase(
            ScoredKind.UnknownCard,
            Body(Token("txn", "unknown-card", 1), Token("cus", "unknown-card", 0), Token("card", "unknown-card", 0), usual, 0)));
        return purchases;
    }

    /// <summary>
    /// A token of the given kind: <c>tok_{kind}_</c> and the first 24 hex digits of SHA-256 over
    /// <c>secretmodel-harness:{kind}:{seed}:{number}</c>.
    /// </summary>
    public static string Token(string kind, ulong seed, long number) =>
        Token(kind, seed.ToString(CultureInfo.InvariantCulture), number);

    private static string Token(string kind, string owner, long number)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"secretmodel-harness:{kind}:{owner}:{number}")));
        return "tok_" + kind + "_" + Convert.ToHexStringLower(hash)[..24];
    }

    /// <summary>A fixed hour within the time bucket (README SM-QNT-003): <c>6 × bucket + number mod 6</c>.</summary>
    public static int Hour(int timeBucket, long number) => 6 * timeBucket + (int)(number % 6);

    private static void Check(int cards, ulong firstSeed, long history)
    {
        if (Problem(cards, firstSeed, history) is { } problem)
        {
            throw new ArgumentOutOfRangeException(nameof(cards), problem);
        }
    }

    private static string Body(string transaction, string customer, string card, Purchase p, long number)
    {
        var text = new StringWriter(CultureInfo.InvariantCulture);
        text.Write('{');
        WriteFields(text, transaction, customer, card, p, Hour(p.TimeBucket, number));
        return text.ToString();
    }

    // The seven properties after seq, then the closing brace.
    private static void WriteFields(TextWriter writer, string transaction, string customer, string card, Purchase p, int hour)
    {
        writer.Write("\"transaction_token\":\"");
        writer.Write(transaction);
        writer.Write("\",\"customer_token\":\"");
        writer.Write(customer);
        writer.Write("\",\"card_token\":\"");
        writer.Write(card);
        writer.Write("\",\"amount_bin\":");
        writer.Write(p.AmountBin.ToString(CultureInfo.InvariantCulture));
        writer.Write(",\"merchant_category\":\"");
        writer.Write(Quantizer.CategoryNames[p.MccGroup]);
        writer.Write("\",\"hour\":");
        writer.Write(hour.ToString(CultureInfo.InvariantCulture));
        writer.Write(",\"is_online\":");
        writer.Write(p.IsOnline ? "true" : "false");
        writer.Write('}');
    }
}
