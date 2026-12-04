// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-25; the HMM prefix probabilities and
// the synthetic shoppers added 2026-12-04 (PR F, Scoring and HMM); the harness data the same day (PR F,
// Harness). AI-generated.
//
// Loads the golden-vector files in GoldenVectors/. None comes from the C# under test; never edit them
// by hand. tokenizer.json, quantizer.json and lowercase.json come from running the unmodified Python
// prototype (tools/golden/generate_golden_vectors.py over reference/python); hmm.json from exhaustive
// path enumeration in exact fractions (tools/golden/generate_hmm_vectors.py); synthetic.json from an
// independent Python port of the shopper (tools/golden/generate_synthetic_vectors.py); harness.json
// from an independent Python port of the harness's data (tools/golden/generate_harness_vectors.py); and
// splitmix64.json is copied from a published reference (its "source").

using System.Text.Json;
using System.Text.Json.Serialization;

namespace SecretModel.Tests;

internal static class GoldenVectors
{
    public static TokenizerFile Tokenizer() => Load<TokenizerFile>("tokenizer.json");

    public static QuantizerFile Quantizer() => Load<QuantizerFile>("quantizer.json");

    public static LowercaseFile Lowercase() => Load<LowercaseFile>("lowercase.json");

    public static SplitMixFile SplitMix64() => Load<SplitMixFile>("splitmix64.json");

    public static HmmFile Hmm() => Load<HmmFile>("hmm.json");

    public static SyntheticFile Synthetic() => Load<SyntheticFile>("synthetic.json");

    public static HarnessFile Harness() => Load<HarnessFile>("harness.json");

    private static T Load<T>(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "GoldenVectors", fileName);
        T? value = JsonSerializer.Deserialize<T>(File.ReadAllText(path));
        return value ?? throw new InvalidDataException($"{fileName} is empty.");
    }

    internal sealed record TokenizerFile(
        [property: JsonPropertyName("secret_hex")] string SecretHex,
        [property: JsonPropertyName("vectors")] IReadOnlyList<TokenVector> Vectors);

    internal sealed record TokenVector(
        [property: JsonPropertyName("method")] string Method,
        [property: JsonPropertyName("input")] string Input,
        [property: JsonPropertyName("token")] string Token);

    internal sealed record QuantizerFile(
        [property: JsonPropertyName("vectors")] IReadOnlyList<SymbolVector> Vectors);

    internal sealed record LowercaseFile(
        [property: JsonPropertyName("unicode_version")] string UnicodeVersion,
        [property: JsonPropertyName("single_code_point_sha256")] string SingleCodePointSha256,
        [property: JsonPropertyName("sigma_context_sha256")] string SigmaContextSha256,
        [property: JsonPropertyName("vectors")] IReadOnlyList<LowercaseVector> Vectors);

    internal sealed record LowercaseVector(
        [property: JsonPropertyName("input")] string Input,
        [property: JsonPropertyName("lower")] string Lower);

    internal sealed record SplitMixFile(
        [property: JsonPropertyName("seed")] ulong Seed,
        [property: JsonPropertyName("vectors")] IReadOnlyList<string> Vectors);

    internal sealed record HmmFile(
        [property: JsonPropertyName("fixture")] HmmParameters Fixture,
        [property: JsonPropertyName("forward")] HmmForward Forward,
        [property: JsonPropertyName("viterbi_fixture")] HmmViterbi ViterbiFixture,
        [property: JsonPropertyName("baum_welch_one_iteration")] HmmBaumWelch BaumWelch,
        [property: JsonPropertyName("viterbi_wikipedia")] HmmWikipedia ViterbiWikipedia);

    internal sealed record HmmParameters(
        [property: JsonPropertyName("pi")] double[] Pi,
        [property: JsonPropertyName("a")] double[][] A,
        [property: JsonPropertyName("b")] double[][] B);

    internal sealed record HmmForward(
        [property: JsonPropertyName("observations")] int[] Observations,
        [property: JsonPropertyName("log_likelihood")] double LogLikelihood,
        [property: JsonPropertyName("prefix_probabilities")] string[] PrefixProbabilities);

    internal sealed record HmmViterbi(
        [property: JsonPropertyName("observations")] int[] Observations,
        [property: JsonPropertyName("path")] int[] Path,
        [property: JsonPropertyName("log_probability")] double LogProbability);

    internal sealed record HmmBaumWelch(
        [property: JsonPropertyName("sequences")] int[][] Sequences,
        [property: JsonPropertyName("log_likelihood_before")] double LogLikelihoodBefore,
        [property: JsonPropertyName("log_likelihood_after")] double LogLikelihoodAfter,
        [property: JsonPropertyName("pi")] double[] Pi,
        [property: JsonPropertyName("a")] double[][] A,
        [property: JsonPropertyName("b")] double[][] B);

    internal sealed record HmmWikipedia(
        [property: JsonPropertyName("pi")] double[] Pi,
        [property: JsonPropertyName("a")] double[][] A,
        [property: JsonPropertyName("b")] double[][] B,
        [property: JsonPropertyName("observations")] int[] Observations,
        [property: JsonPropertyName("path")] int[] Path,
        [property: JsonPropertyName("probability")] double Probability);

    internal sealed record SyntheticFile(
        [property: JsonPropertyName("shoppers")] IReadOnlyList<SyntheticShopperVector> Shoppers);

    internal sealed record HarnessFile(
        [property: JsonPropertyName("cards")] int Cards,
        [property: JsonPropertyName("seed")] ulong Seed,
        [property: JsonPropertyName("history")] long History,
        [property: JsonPropertyName("journal_bytes")] int JournalBytes,
        [property: JsonPropertyName("journal_sha256")] string JournalSha256,
        [property: JsonPropertyName("journal_first_line")] string JournalFirstLine,
        [property: JsonPropertyName("scored_count")] int ScoredCount,
        [property: JsonPropertyName("scored_sha256")] string ScoredSha256,
        [property: JsonPropertyName("scored_first_habitual")] string ScoredFirstHabitual,
        [property: JsonPropertyName("scored_first_takeover")] string ScoredFirstTakeover,
        [property: JsonPropertyName("scored_unknown_card")] string ScoredUnknownCard);

    internal sealed record SyntheticShopperVector(
        [property: JsonPropertyName("seed")] ulong Seed,
        [property: JsonPropertyName("history")] int[] History);

    internal sealed record SymbolVector(
        [property: JsonPropertyName("amount_bin")] int AmountBin,
        [property: JsonPropertyName("category")] string Category,
        [property: JsonPropertyName("hour")] int Hour,
        [property: JsonPropertyName("is_online")] bool IsOnline,
        [property: JsonPropertyName("symbol")] int Symbol,
        [property: JsonPropertyName("set")] string Set);
}
