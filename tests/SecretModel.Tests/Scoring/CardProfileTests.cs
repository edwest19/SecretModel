// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-25; the training split is taken from
// the default options, 2026-12-03, after the independent review; the baseline is checked exactly, and
// the feature backoff against the README's formula, 2026-12-04 (PR F, Scoring and HMM); the smoothed
// model checked at every symbol, every transition and pi, 2026-12-07 (review group 16, left for later).
// AI-generated.
//
// Tests for how a card's profile is built: README SM-SCORE-012 (held-out baseline) and SM-SCORE-013
// (emission smoothing), plus option checks.

using SecretModel.Core.Features;
using SecretModel.Core.Hmm;
using SecretModel.Core.Scoring;
using SecretModel.Synthetic;
using SecretModel.Tests.Hmm;

namespace SecretModel.Tests.Scoring;

[TestClass]
public sealed class CardProfileTests
{
    private static readonly ScoringOptions Defaults = new();

    [TestMethod]
    [TestCategory("SM-SCORE-012")]
    public void Model_IsTrainedOnTheOlderPartOnly()
    {
        int[] history = new SyntheticShopper(11).History(150);
        int trainLength = 150 - (int)Math.Floor(150 * Defaults.HoldoutFraction);

        CardProfile profile = CardProfile.Build(history, Defaults);

        HiddenMarkovModel expected = CardProfile.Smooth(
            HiddenMarkovModel.CreateRandom(Defaults.Seed).Train([history[..trainLength]], Defaults.MaxIterations, Defaults.Tolerance).Model,
            Defaults);
        HiddenMarkovModelTests.AssertBitIdentical(expected, profile.Model);
        Assert.AreEqual(101, trainLength, "README SM-SCORE-012: h = 0.33 by default, so 150 - floor(150 x 0.33) = 101.");
        Assert.HasCount(150 - trainLength, profile.Baseline, "One baseline window per held-out transaction when W = 1.");

        // The baseline is the held-out windows, and only those: with W = 1, the per-step log-likelihoods
        // of the 49 newest transactions, each conditioned on everything before it, sorted. The oldest
        // 49 windows, inside the training part, would have the same count.
        double[] heldOut = [.. profile.Model.StepLogLikelihoods(history)[trainLength..].Order()];
        Assert.HasCount(heldOut.Length, profile.Baseline);
        for (int i = 0; i < heldOut.Length; i++)
        {
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(heldOut[i]), BitConverter.DoubleToInt64Bits(profile.Baseline[i]), $"baseline[{i}]");
        }
    }

    [TestMethod]
    [TestCategory("SM-SCORE-012")]
    public void WithNothingHeldOut_EveryWindowOfTheHistoryIsInTheBaseline()
    {
        int[] history = new SyntheticShopper(12).History(80);
        CardProfile profile = CardProfile.Build(history, Defaults with { HoldoutFraction = 0, WindowLength = 4 });
        Assert.HasCount(80 - 4 + 1, profile.Baseline);
    }

    [TestMethod]
    [TestCategory("SM-SCORE-012")]
    public void TooShortAHistory_IsRejected_AtTheDocumentedMinimum()
    {
        int minimum = CardProfile.MinimumHistoryFor(Defaults);
        // 14: floor(14 × 0.33) = 4 held out, leaving 10 for training. 13: 4 held out, only 9 left.
        Assert.AreEqual(14, minimum);
        _ = CardProfile.Build(new SyntheticShopper(13).History(minimum), Defaults);
        Assert.ThrowsExactly<ArgumentException>(() => CardProfile.Build(new SyntheticShopper(13).History(minimum - 1), Defaults));
        Assert.AreEqual(10, CardProfile.MinimumHistoryFor(Defaults with { HoldoutFraction = 0 }));
        Assert.AreEqual(12, CardProfile.MinimumHistoryFor(Defaults with { HoldoutFraction = 0, WindowLength = 12 }));
    }

    [TestMethod]
    [TestCategory("SM-SCORE-013")]
    public void FeatureBackoff_IsADistribution_ForEveryState()
    {
        CardProfile profile = CardProfile.Build(new SyntheticShopper(14).History(150), Defaults);
        for (int state = 0; state < profile.Model.StateCount; state++)
        {
            double[] q = CardProfile.FeatureBackoff(profile.Model, state, 0.01);
            Assert.AreEqual(1.0, q.Sum(), 1e-12);
            Assert.IsTrue(q.All(p => p > 0));
        }

        HiddenMarkovModelTests.AssertRowsSumToOne(profile.Model);

        // README SM-SCORE-013 at an input worked out by hand: a state that only ever emits one symbol
        // (amount bin 1, merchant group 0, time bucket 1, in person) has each feature's distribution
        // all on that value, so q(s) is the product over the four features of 0.99 + 0.01 / size where
        // s has the value and 0.01 / size where it hasn't (sizes 8, 8, 4 and 2).
        int only = Quantizer.Pack(1, 0, 1, false);
        var b = new double[1, Quantizer.SymbolCount];
        b[0, only] = 1;
        double[] oneHot = CardProfile.FeatureBackoff(new HiddenMarkovModel([1.0], new double[,] { { 1.0 } }, b), 0, 0.01);
        Assert.AreEqual(0.99125 * 0.99125 * 0.9925 * 0.995, oneHot[only], 1e-15, "every feature as the state's");
        Assert.AreEqual(0.00125 * 0.99125 * 0.9925 * 0.995, oneHot[Quantizer.Pack(5, 0, 1, false)], 1e-15, "another amount bin");
        Assert.AreEqual(0.99125 * 0.00125 * 0.9925 * 0.995, oneHot[Quantizer.Pack(1, 6, 1, false)], 1e-15, "another merchant group");
        Assert.AreEqual(0.99125 * 0.99125 * 0.0025 * 0.995, oneHot[Quantizer.Pack(1, 0, 3, false)], 1e-15, "another time bucket");
        Assert.AreEqual(0.99125 * 0.99125 * 0.9925 * 0.005, oneHot[Quantizer.Pack(1, 0, 1, true)], 1e-15, "online");
        Assert.AreEqual(0.00125 * 0.00125 * 0.0025 * 0.005, oneHot[Quantizer.Pack(7, 7, 0, true)], 1e-20, "no feature as the state's");
    }

    [TestMethod]
    [TestCategory("SM-SCORE-013")]
    public void SmoothedEmissions_AreTheDocumentedMixture()
    {
        int[] history = new SyntheticShopper(15).History(150);
        int trainLength = 150 - (int)Math.Floor(150 * Defaults.HoldoutFraction);
        HiddenMarkovModel trained = HiddenMarkovModel.CreateRandom(Defaults.Seed)
            .Train([history[..trainLength]], Defaults.MaxIterations, Defaults.Tolerance).Model;

        HiddenMarkovModel smoothed = CardProfile.Smooth(trained, Defaults);

        // Every emission is the mixture, and pi and every transition are kept exactly (SM-SCORE-013:
        // only the emissions are smoothed).
        for (int state = 0; state < 5; state++)
        {
            double[] q = ReadmeFeatureBackoff(trained, state, 0.01);
            for (int symbol = 0; symbol < 512; symbol++)
            {
                Assert.AreEqual(0.7 * trained.Emission(state, symbol) + 0.3 * q[symbol], smoothed.Emission(state, symbol), 1e-15, $"state {state}, symbol {symbol}");
            }

            Assert.AreEqual(trained.Initial(state), smoothed.Initial(state), $"pi is not smoothed: state {state}.");
            for (int next = 0; next < 5; next++)
            {
                Assert.AreEqual(trained.Transition(state, next), smoothed.Transition(state, next), $"Transitions are not smoothed: {state} to {next}.");
            }
        }
    }

    // README SM-SCORE-013, written from its text rather than taken from CardProfile.FeatureBackoff: the
    // state's distribution of each feature (its emission row summed over the other three), each mixed
    // with weight mu toward uniform, multiplied together. Symbols are built with Quantizer.Pack.
    private static double[] ReadmeFeatureBackoff(HiddenMarkovModel model, int state, double mu)
    {
        var amount = new double[8];
        var merchant = new double[8];
        var time = new double[4];
        var online = new double[2];
        for (int a = 0; a < 8; a++)
        {
            for (int m = 0; m < 8; m++)
            {
                for (int t = 0; t < 4; t++)
                {
                    for (int o = 0; o < 2; o++)
                    {
                        double p = model.Emission(state, Quantizer.Pack(a, m, t, o == 1));
                        amount[a] += p;
                        merchant[m] += p;
                        time[t] += p;
                        online[o] += p;
                    }
                }
            }
        }

        var q = new double[512];
        for (int a = 0; a < 8; a++)
        {
            for (int m = 0; m < 8; m++)
            {
                for (int t = 0; t < 4; t++)
                {
                    for (int o = 0; o < 2; o++)
                    {
                        q[Quantizer.Pack(a, m, t, o == 1)] =
                            ((1 - mu) * amount[a] + mu / 8) * ((1 - mu) * merchant[m] + mu / 8)
                            * ((1 - mu) * time[t] + mu / 4) * ((1 - mu) * online[o] + mu / 2);
                    }
                }
            }
        }

        return q;
    }

    [TestMethod]
    [TestCategory("SM-SCORE-013")]
    public void UnseenCombinationOfHabitualFeatures_IsMorePlausibleThanUnusualFeatures()
    {
        // History: grocery and gas, amount bins 1-2, mornings, in person. Never "bin 2 gas" in the morning.
        var history = new List<int>();
        for (int i = 0; i < 60; i++)
        {
            history.Add(Quantizer.Pack(1, 0, 1, false));
            history.Add(Quantizer.Pack(2, 0, 1, false));
            history.Add(Quantizer.Pack(1, 1, 1, false));
        }

        CardProfile profile = CardProfile.Build([.. history], Defaults);
        int newCombination = Quantizer.Pack(2, 1, 1, false);   // habitual amount, merchant and time
        int unusual = Quantizer.Pack(7, 6, 0, true);           // large ATM withdrawal at night, online

        Assert.IsFalse(profile.HasSeen(newCombination));
        double plausible = FraudScorer.Score(profile, newCombination, Defaults).WindowLogLikelihood!.Value;
        double implausible = FraudScorer.Score(profile, unusual, Defaults).WindowLogLikelihood!.Value;
        Assert.IsGreaterThan(implausible + 3, plausible, $"new combination {plausible:F2}, unusual {implausible:F2}");
    }

    [TestMethod]
    [TestCategory("SM-SCORE-013")]
    public void Options_RejectInvalidSmoothingAndHoldout()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Defaults with { EmissionSmoothing = 0 }).Validate(), "λ = 0 with data held out");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Defaults with { EmissionSmoothing = 1 }).Validate());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Defaults with { HoldoutFraction = 1 }).Validate());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Defaults with { FeatureFloor = 0 }).Validate());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Defaults with { SymbolCount = 256 }).Validate(), "feature backoff needs 512 symbols");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Defaults with { TailFraction = 0 }).Validate());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (Defaults with { WindowLength = 0 }).Validate());
        (Defaults with { EmissionSmoothing = 0, HoldoutFraction = 0 }).Validate();
        (Defaults with { SymbolCount = 256, Backoff = EmissionBackoff.Uniform }).Validate();
    }

    [TestMethod]
    [TestCategory("SM-SCORE-013")]
    public void Defaults_AreTheMeasuredSettings()
    {
        Assert.AreEqual(1, Defaults.WindowLength);
        Assert.AreEqual(EmissionBackoff.Features, Defaults.Backoff);
        Assert.AreEqual(0.3, Defaults.EmissionSmoothing);
        Assert.AreEqual(0.01, Defaults.FeatureFloor);
        Assert.AreEqual(0.33, Defaults.HoldoutFraction);
        Assert.AreEqual(0.05, Defaults.TailFraction);
        Assert.AreEqual(0.3, Defaults.LegitBelow);
        Assert.AreEqual(0.7, Defaults.FraudAtOrAbove);
    }
}
