// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29. AI-generated.
//
// Tests for the harness's synthetic data, tools/SecretModel.Harness (README §11.1, SM-PS-001): a
// journal for N cards that the server's own reader accepts, one synthetic shopper per seed, and the
// purchases to score afterwards. Expected file names come from the design approved by Edwin West on
// 2026-11-29; expected purchases come from SyntheticShopper, which the tool must follow. The same-arguments
// tests also compare with GoldenVectors/harness.json, made outside the C# (PR F, Harness, 2026-12-04).

using System.Security.Cryptography;
using System.Text;
using SecretModel.Core.Features;
using SecretModel.Core.Journal;
using SecretModel.Harness;
using SecretModel.Synthetic;

namespace SecretModel.Tests.Harness;

[TestClass]
public sealed class HarnessDataTests
{
    [TestMethod]
    [TestCategory("SM-PS-001")]
    [DataRow(1, 0UL, 1L)]
    [DataRow(3, 7UL, 25L)]
    [DataRow(20, 1UL, 300L)]
    public void Journal_ReadsBackWithEveryLineValid(int cards, ulong seed, long history)
    {
        JournalReadResult result = JournalFile.Read(Journal(cards, seed, history));

        Assert.IsFalse(result.IsRejected);
        Assert.IsEmpty(result.Quarantined);
        Assert.HasCount((int)(cards * history), result.Records);
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void Journal_HoldsOneCardPerSeed_WithSeq1ToHistoryInOrder()
    {
        IReadOnlyList<JournalRecord> records = JournalFile.Read(Journal(4, 5, 30)).Records;

        var byCard = records.GroupBy(r => r.CardToken).ToList();
        Assert.HasCount(4, byCard);
        foreach (var card in byCard)
        {
            CollectionAssert.AreEqual(Enumerable.Range(1, 30).Select(i => (long)i).ToArray(), card.Select(r => r.Seq).ToArray());
            Assert.HasCount(1, card.Select(r => r.CustomerToken).Distinct());
        }

        Assert.HasCount(4, records.Select(r => r.CustomerToken).Distinct());
        Assert.HasCount(120, records.Select(r => r.TransactionToken).Distinct());
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void Journal_FollowsEachSeedsSyntheticShopper()
    {
        IReadOnlyList<JournalRecord> records = JournalFile.Read(Journal(3, 10, 50)).Records;

        for (int c = 0; c < 3; c++)
        {
            int[] expected = new SyntheticShopper(10UL + (ulong)c).History(50);
            int[] actual = [.. records.Skip(c * 50).Take(50).Select(Symbol)];
            CollectionAssert.AreEqual(expected, actual, $"Card {c} doesn't follow seed {10 + c}'s shopper.");
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken()
    {
        CollectionAssert.AreEqual(Journal(2, 1, 40), Journal(2, 1, 40));

        // The same bytes in every process, on every machine (README §11.1): harness.json was made by
        // tools/golden/generate_harness_vectors.py, an independent Python port of the harness's data.
        GoldenVectors.HarnessFile golden = GoldenVectors.Harness();
        byte[] pinned = Journal(golden.Cards, golden.Seed, golden.History);
        Assert.AreEqual(golden.JournalFirstLine, Encoding.UTF8.GetString(pinned).Split('\n')[0]);
        Assert.HasCount(golden.JournalBytes, pinned);
        Assert.AreEqual(golden.JournalSha256, Convert.ToHexStringLower(SHA256.HashData(pinned)));

        HashSet<string> first = Tokens(JournalFile.Read(Journal(1, 1, 40)).Records);
        HashSet<string> second = Tokens(JournalFile.Read(Journal(1, 2, 40)).Records);
        Assert.HasCount(42, first);
        Assert.HasCount(42, second);
        Assert.IsFalse(first.Overlaps(second), "Two seeds share a token.");
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    [DataRow(1UL, 20, "harness-seed1-cards20.jsonl")]
    [DataRow(999_999_999_999UL, 1_000, "harness-seed999999999999-cards1000.jsonl")]
    public void FileName_IsTheApprovedName_AndFollowsTheJournalNameRule(ulong seed, int cards, string expected)
    {
        Assert.AreEqual(expected, HarnessData.FileName(seed, cards));
        Assert.IsTrue(JournalNames.IsValidFileName(expected));
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    [DataRow(0, 1UL, 300L)]
    [DataRow(1_001, 1UL, 300L)]
    [DataRow(20, 1UL, 0L)]
    [DataRow(20, 1UL, 100_001L)]
    [DataRow(20, 1_000_000_000_000UL, 300L)]
    public void Problem_RefusesArgumentsOutOfRange(int cards, ulong seed, long history)
    {
        Assert.IsNotNull(HarnessData.Problem(cards, seed, history));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => HarnessData.WriteJournal(Stream.Null, cards, seed, history));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => HarnessData.ScoredPurchases(cards, seed, history));
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    [DataRow(1, 0UL, 1L)]
    [DataRow(1_000, 999_999_999_999UL, 100_000L)]
    public void Problem_AcceptsTheLimits(int cards, ulong seed, long history)
    {
        Assert.IsNull(HarnessData.Problem(cards, seed, history));
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void ScoredPurchases_Are100HabitualThen100TakeoverPerCard_ThenOneUnknownCard()
    {
        IReadOnlyList<ScoredPurchase> purchases = HarnessData.ScoredPurchases(3, 1, 40);

        Assert.HasCount(601, purchases);
        for (int c = 0; c < 3; c++)
        {
            Assert.IsTrue(purchases.Skip(c * 200).Take(100).All(p => p.Kind == ScoredKind.Habitual), $"Card {c}: the first 100 should be habitual.");
            Assert.IsTrue(purchases.Skip(c * 200 + 100).Take(100).All(p => p.Kind == ScoredKind.Takeover), $"Card {c}: the next 100 should be takeovers.");
        }

        Assert.AreEqual(ScoredKind.UnknownCard, purchases[600].Kind);
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void ScoredPurchases_AreValidRequests_OnTheJournalsCards_WithNewTransactionTokens()
    {
        IReadOnlyList<JournalRecord> journal = JournalFile.Read(Journal(3, 1, 40)).Records;
        IReadOnlyList<ScoredPurchase> purchases = HarnessData.ScoredPurchases(3, 1, 40);

        var requests = purchases.Select(p => (p.Kind, Request: JournalFile.ReadTransaction(Encoding.UTF8.GetBytes(p.Body)).Transaction)).ToList();
        Assert.IsTrue(requests.All(r => r.Request is not null), "A body is not a valid scoring request.");
        for (int c = 0; c < 3; c++)
        {
            JournalRecord first = journal[c * 40];
            foreach (var (_, request) in requests.Skip(c * 200).Take(200))
            {
                Assert.AreEqual(first.CardToken, request!.CardToken);
                Assert.AreEqual(first.CustomerToken, request.CustomerToken);
            }
        }

        TransactionRequest unknown = requests[600].Request!;
        Assert.IsFalse(journal.Any(r => r.CardToken == unknown.CardToken || r.CustomerToken == unknown.CustomerToken));
        var transactions = journal.Select(r => r.TransactionToken).Concat(requests.Select(r => r.Request!.TransactionToken)).ToList();
        Assert.HasCount(transactions.Count, transactions.Distinct(), "A transaction token repeats.");
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void ScoredPurchases_HabitualContinueTheShopper_TakeoversAreTakeovers()
    {
        IReadOnlyList<ScoredPurchase> purchases = HarnessData.ScoredPurchases(2, 3, 40);
        string[] takeoverCategories = ["travel", "online_market", "atm"];

        for (int c = 0; c < 2; c++)
        {
            var shopper = new SyntheticShopper(3UL + (ulong)c);
            shopper.History(40);
            int[] expected = [.. Enumerable.Range(0, 100).Select(_ => shopper.Next().Symbol)];
            int[] actual = [.. purchases.Skip(c * 200).Take(100).Select(p => Symbol(Request(p)))];
            CollectionAssert.AreEqual(expected, actual, $"Card {c}'s habitual purchases don't continue its shopper.");

            foreach (ScoredPurchase p in purchases.Skip(c * 200 + 100).Take(100))
            {
                TransactionRequest t = Request(p);
                Assert.IsTrue(t.AmountBin is 6 or 7, $"A takeover has amount bin {t.AmountBin}.");
                CollectionAssert.Contains(takeoverCategories, t.MerchantCategory);
            }
        }
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void ScoredPurchases_SameArguments_GiveTheSameList()
    {
        CollectionAssert.AreEqual(
            HarnessData.ScoredPurchases(2, 9, 30).ToArray(),
            HarnessData.ScoredPurchases(2, 9, 30).ToArray());

        // The same list in every process, on every machine: see harness.json above.
        GoldenVectors.HarnessFile golden = GoldenVectors.Harness();
        IReadOnlyList<ScoredPurchase> pinned = HarnessData.ScoredPurchases(golden.Cards, golden.Seed, golden.History);
        Assert.HasCount(golden.ScoredCount, pinned);
        Assert.AreEqual(golden.ScoredFirstHabitual, pinned[0].Body);
        Assert.AreEqual(golden.ScoredFirstTakeover, pinned[HarnessData.HabitualPerCard].Body);
        Assert.AreEqual(golden.ScoredUnknownCard, pinned[^1].Body);
        Assert.AreEqual(golden.ScoredSha256, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', pinned.Select(p => p.Body))))));
    }

    private static byte[] Journal(int cards, ulong seed, long history)
    {
        using var stream = new MemoryStream();
        HarnessData.WriteJournal(stream, cards, seed, history);
        return stream.ToArray();
    }

    private static TransactionRequest Request(ScoredPurchase p) =>
        JournalFile.ReadTransaction(Encoding.UTF8.GetBytes(p.Body)).Transaction ?? throw new AssertFailedException("Not a valid request.");

    private static int Symbol(JournalRecord r) => Quantizer.ToSymbol(r.AmountBin, r.MerchantCategory, r.Hour, r.IsOnline);

    private static int Symbol(TransactionRequest t) => Quantizer.ToSymbol(t.AmountBin, t.MerchantCategory, t.Hour, t.IsOnline);

    private static HashSet<string> Tokens(IEnumerable<JournalRecord> records) =>
        [.. records.SelectMany(r => new[] { r.TransactionToken, r.CustomerToken, r.CardToken })];
}
