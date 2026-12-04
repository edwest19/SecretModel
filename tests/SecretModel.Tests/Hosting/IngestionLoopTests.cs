// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-27; one test renamed to what it checks,
// its hash check moved ahead of its exact match, and its SM-PRIV-005 tag removed (no value that fails
// SM-PRIV-002 can reach the loop), 2026-12-03, after the independent review; the same test's retry
// entry given a different value for each number, 2026-12-04 (PR F, Hosting). AI-generated.
//
// Tests for the server's ingestion loop (README §3.3): no run before the server has started, a run
// once it has, then one each time the
// interval has passed since the last run ended; never two runs at once (README §8.2); a run that
// stops with an error is logged and the next one tries again; stopping the server stops the loop at
// once, waiting or running; and one log line per file handled, never a name that breaks the rules.
// The runs here are stand-ins: what a real run does is in ServerIngestionTests.

using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SecretModel.Api.Hosting;
using SecretModel.Core.Journal;

namespace SecretModel.Tests.Hosting;

[TestClass]
public sealed class IngestionLoopTests
{
    private const string Sha256 = "0f0fecc3c5c858de4837dac0f4e33e18f8c30674e622a7fde6087f8327af60d3";
    private static readonly DateTimeOffset Time = new(2026, 11, 27, 23, 0, 0, TimeSpan.Zero);

    [TestMethod]
    public async Task ARun_StartsAsTheLoopStarts()
    {
        var first = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using IngestionLoop loop = Loop(_ => { first.TrySetResult(); return Task.FromResult(None); }, TimeSpan.FromHours(1), out _);

        await loop.StartAsync(CancellationToken.None);

        Assert.AreSame(first.Task, await Task.WhenAny(first.Task, Task.Delay(TimeSpan.FromSeconds(10))), "No run started.");
        await StopAsync(loop);
    }

    [TestMethod]
    public async Task NoRun_StartsBeforeTheServerHasStarted()
    {
        using var serverStarted = new CancellationTokenSource();
        int runs = 0;
        var first = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using IngestionLoop loop = Loop(_ =>
        {
            Interlocked.Increment(ref runs);
            first.TrySetResult();
            return Task.FromResult(None);
        }, TimeSpan.FromHours(1), out _, serverStarted.Token);

        await loop.StartAsync(CancellationToken.None);
        await Task.Delay(300);
        Assert.AreEqual(0, Volatile.Read(ref runs), "A run started before the server did.");
        await serverStarted.CancelAsync();

        Assert.AreSame(first.Task, await Task.WhenAny(first.Task, Task.Delay(TimeSpan.FromSeconds(10))), "No run after the server started.");
        await StopAsync(loop);
    }

    [TestMethod]
    public async Task Stopping_BeforeTheServerHasStarted_EndsAtOnce_WithNoRun()
    {
        using var serverStarted = new CancellationTokenSource();
        int runs = 0;
        using IngestionLoop loop = Loop(_ => { Interlocked.Increment(ref runs); return Task.FromResult(None); }, TimeSpan.FromHours(1), out CapturedLogs logs, serverStarted.Token);
        await loop.StartAsync(CancellationToken.None);

        // Long enough for the loop to be waiting for the server, so the stop has to end that wait.
        await Task.Delay(300);
        long start = Stopwatch.GetTimestamp();
        await StopAsync(loop);

        // Ended either way: had the loop not started yet, .NET cancels it before it begins (measured
        // on .NET 10.0.15: 196 times in 200 when stopped at once), and the time is what this checks.
        Assert.IsLessThan(5.0, Stopwatch.GetElapsedTime(start).TotalSeconds);
        Assert.IsTrue(loop.ExecuteTask!.IsCompleted);
        Assert.AreEqual(0, Volatile.Read(ref runs));
        Assert.IsEmpty(logs.Entries);
    }

    [TestMethod]
    public async Task Runs_AreOneAtATime_WithTheIntervalBetweenTheEndOfOneAndTheStartOfTheNext()
    {
        TimeSpan interval = TimeSpan.FromMilliseconds(100);
        var spans = new ConcurrentQueue<(long Start, long End)>();
        int running = 0, most = 0;
        var enough = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using IngestionLoop loop = Loop(async token =>
        {
            int now = Interlocked.Increment(ref running);
            InterlockedMax(ref most, now);
            long start = Stopwatch.GetTimestamp();

            // Longer than the interval: a loop that started runs on a timer would overlap them.
            await Task.Delay(250, token);
            Interlocked.Decrement(ref running);
            spans.Enqueue((start, Stopwatch.GetTimestamp()));
            if (spans.Count >= 3)
            {
                enough.TrySetResult();
            }

            return None;
        }, interval, out _);

        await loop.StartAsync(CancellationToken.None);
        Assert.AreSame(enough.Task, await Task.WhenAny(enough.Task, Task.Delay(TimeSpan.FromSeconds(20))), "Three runs didn't happen.");
        await StopAsync(loop);

        Assert.AreEqual(1, most, "Two runs went at once.");
        (long Start, long End)[] runs = [.. spans];
        for (int i = 1; i < runs.Length; i++)
        {
            TimeSpan gap = Stopwatch.GetElapsedTime(runs[i - 1].End, runs[i].Start);
            Assert.IsGreaterThanOrEqualTo(interval - TimeSpan.FromMilliseconds(15), gap, $"Run {i + 1} started {gap.TotalMilliseconds} ms after run {i} ended.");
        }
    }

    [TestMethod]
    public async Task ARunThatFails_IsLogged_AndTheNextRunTriesAgain()
    {
        int runs = 0;
        var second = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using IngestionLoop loop = Loop(_ =>
        {
            if (Interlocked.Increment(ref runs) == 1)
            {
                throw new IOException("synthetic: a linked archive folder");
            }

            second.TrySetResult();
            return Task.FromResult(None);
        }, TimeSpan.FromMilliseconds(50), out CapturedLogs logs);

        await loop.StartAsync(CancellationToken.None);
        Assert.AreSame(second.Task, await Task.WhenAny(second.Task, Task.Delay(TimeSpan.FromSeconds(10))), "No second run.");
        await StopAsync(loop);

        Assert.Contains(
            "Error SecretModel.Api.Hosting.IngestionLoop: A journal ingestion run stopped; the next run will try again. System.IO.IOException",
            logs.All);
    }

    [TestMethod]
    public async Task Stopping_EndsTheWaitAtOnce()
    {
        var first = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using IngestionLoop loop = Loop(_ => { first.TrySetResult(); return Task.FromResult(None); }, TimeSpan.FromHours(1), out CapturedLogs logs);
        await loop.StartAsync(CancellationToken.None);
        await first.Task.WaitAsync(TimeSpan.FromSeconds(10));

        long start = Stopwatch.GetTimestamp();
        await StopAsync(loop);

        Assert.IsLessThan(5.0, Stopwatch.GetElapsedTime(start).TotalSeconds);
        Assert.IsTrue(loop.ExecuteTask!.IsCompletedSuccessfully);
        Assert.IsEmpty(logs.Entries);
    }

    [TestMethod]
    public async Task Stopping_EndsARunAtOnce_WithoutAnError()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using IngestionLoop loop = Loop(async token =>
        {
            started.TrySetResult();
            await Task.Delay(Timeout.Infinite, token);
            return None;
        }, TimeSpan.FromHours(1), out CapturedLogs logs);
        await loop.StartAsync(CancellationToken.None);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(10));

        long start = Stopwatch.GetTimestamp();
        await StopAsync(loop);

        Assert.IsLessThan(5.0, Stopwatch.GetElapsedTime(start).TotalSeconds);
        Assert.IsTrue(loop.ExecuteTask!.IsCompletedSuccessfully);
        Assert.IsEmpty(logs.Entries, "A stop is not an error.");
    }

    [TestMethod]
    public async Task EachFileHandled_GetsOneLogLine_AndTheBadNameLineNamesOnlyTheClient()
    {
        // A bad name never reaches the loop: AuditEntry refuses one (AuditFileTests) and a bad-name
        // entry holds none. That no bad name is logged is checked end to end, in ServerIngestionTests.
        IngestedFile[] files =
        [
            new("client-a", AuditEntry.Archived(Time, "day1.jsonl", Sha256, 300, 290, [new QuarantinedLine(7, JournalQuarantineReason.InvalidHour)], 2)),
            // Every number in an entry differs from the others, so a line that swaps two of them fails.
            new("client-a", AuditEntry.Retry(Time, "day2.jsonl", Sha256, 40, 35, [new QuarantinedLine(5, JournalQuarantineReason.NotJson), new QuarantinedLine(9, JournalQuarantineReason.InvalidHour)], 1, 3)),
            new("client-b", AuditEntry.Rejected(Time, "day3.jsonl", Sha256, 12)),
            new("client-b", AuditEntry.BadName(Time, Sha256)),
        ];
        int runs = 0;
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using IngestionLoop loop = Loop(_ =>
        {
            if (Interlocked.Increment(ref runs) == 1)
            {
                done.TrySetResult();
                return Task.FromResult<IReadOnlyList<IngestedFile>>(files);
            }

            return Task.FromResult(None);
        }, TimeSpan.FromHours(1), out CapturedLogs logs);

        await loop.StartAsync(CancellationToken.None);
        await done.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await StopAsync(loop);

        string[] expected =
        [
            "Information SecretModel.Api.Hosting.IngestionLoop: Journal file day1.jsonl for client-a: archived. 300 records, 290 new, 1 lines quarantined, 2 cards trained. ",
            "Warning SecretModel.Api.Hosting.IngestionLoop: Journal file day2.jsonl for client-a: kept for the next run, because 3 cards could not be saved. 40 records, 35 new, 2 lines quarantined, 1 cards trained. ",
            "Warning SecretModel.Api.Hosting.IngestionLoop: Journal file day3.jsonl for client-b: rejected and moved to quarantine, because line 12 may hold a card number. Delete it by hand. ",
            "Warning SecretModel.Api.Hosting.IngestionLoop: A journal file for client-b has a name that breaks the rules: moved to quarantine under its SHA-256, unread. ",
        ];
        Assert.DoesNotContain(Sha256[..12], logs.All);
        CollectionAssert.AreEqual(expected, logs.Entries.ToArray());
    }

    private static IReadOnlyList<IngestedFile> None => [];

    // A stop that would otherwise wait for ever gives up after 10 seconds, so a broken loop fails
    // its test instead of hanging the run.
    private static async Task StopAsync(IngestionLoop loop)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await loop.StopAsync(limit.Token);
    }

    // serverStarted: when the server has started; already, if not given.
    private static IngestionLoop Loop(
        Func<CancellationToken, Task<IReadOnlyList<IngestedFile>>> run, TimeSpan interval, out CapturedLogs logs, CancellationToken? serverStarted = null)
    {
        logs = new CapturedLogs();
        CapturedLogs copy = logs;
        ILoggerFactory factory = LoggerFactory.Create(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(copy));
        return new IngestionLoop(run, interval, new Lifetime(serverStarted ?? new CancellationToken(true)), factory.CreateLogger<IngestionLoop>());
    }

    private sealed class Lifetime(CancellationToken started) : IHostApplicationLifetime
    {
        public CancellationToken ApplicationStarted => started;

        public CancellationToken ApplicationStopping => CancellationToken.None;

        public CancellationToken ApplicationStopped => CancellationToken.None;

        public void StopApplication()
        {
        }
    }

    private static void InterlockedMax(ref int target, int value)
    {
        int seen;
        while (value > (seen = Volatile.Read(ref target)) && Interlocked.CompareExchange(ref target, value, seen) != seen)
        {
        }
    }
}
