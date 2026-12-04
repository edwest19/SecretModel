// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by
// Edwin West the same day (Task 11, decisions D1, D2 and D3). AI-generated.
//
// The coverage matrix, docs/verification/coverage-matrix.md (README §12, §12.1). It must have one row
// per requirement in the README, in the README's order, listing exactly the test methods that carry
// that requirement's ID as a TestCategory, and must list every test that carries no ID (SM-VER-001).
// A requirement may be marked met only with tests, a kind and the pull requests that added those
// tests, and the summary line must count the rows (SM-VER-005). Every recorded deliberate break must
// have built and failed a test that still exists, and every met requirement must have a recorded break
// that failed one of its own tests (SM-VER-003; docs/verification/break-run.json, README §12.1). The
// tests are found by reflection, as MSTest finds them, not by reading the test sources.
//
// Added 2026-12-01 by Claude Opus 5.5, from the design approved by Edwin West the same day (Task 12):
// the independent review, docs/verification/review.md (SM-VER-002). It must list every test method,
// each requirement's kind must be the kinds the review gave its tests, and SM-VER-002 may be marked
// met only while every test is reviewed and none checks only text in the source.
//
// Changed 2026-12-04 by Claude Opus 5.5, from the design approved by Edwin West the same day (PR F,
// Verification and Privacy): a test's categories are read as MSTest reads them (the method's, its
// class's and the assembly's); a row met for Home mode only needs a note saying why; and a review
// entry whose only assertion is text in the source must have the kind source rule alone.

using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SecretModel.Tests.Verification;

[TestClass]
public sealed class CoverageMatrixTests
{
    private const string Met = "Met";
    private const string MetHomeMode = "Met (Home mode)";
    private const string NotMet = "Not met";

    private static readonly string[] Statuses = [Met, MetHomeMode, NotMet];
    private static readonly string[] Kinds = ["behavior", "known answer", "inspection", "source rule", "CI record", "review"];

    // The kinds a test can have in the review, in the order a cell lists them (docs/verification/README.md).
    private static readonly string[] TestKinds = ["behavior", "known answer", "inspection", "source rule"];
    private const string NotReviewed = "not reviewed";

    private static readonly Lazy<Sources> Loaded = new(Sources.Load);

    [TestMethod]
    [TestCategory("SM-VER-001")]
    public void EveryRequirementInTheReadme_HasOneRow_InTheReadmesOrder()
    {
        Sources s = Loaded.Value;
        string[] repeated = s.ReadmeIds.GroupBy(id => id, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToArray();
        Assert.IsEmpty(repeated, "The README defines these IDs more than once: " + string.Join(", ", repeated));

        string[] rows = s.Rows.Select(r => r.Id).ToArray();
        string[] missing = s.ReadmeIds.Except(rows, StringComparer.Ordinal).ToArray();
        string[] extra = rows.Except(s.ReadmeIds, StringComparer.Ordinal).ToArray();
        Assert.IsEmpty(missing, "No row for: " + string.Join(", ", missing));
        Assert.IsEmpty(extra, "Rows for IDs the README doesn't define: " + string.Join(", ", extra));
        CollectionAssert.AreEqual(s.ReadmeIds.ToArray(), rows, "The rows must follow the README's order, once each.");
    }

    [TestMethod]
    [TestCategory("SM-VER-001")]
    public void EachRowsTests_AreExactlyTheTestMethodsCarryingItsId()
    {
        Sources s = Loaded.Value;
        var problems = new List<string>();
        foreach (Row row in s.Rows)
        {
            string[] expected = s.Tests.Where(t => t.Categories.Contains(row.Id, StringComparer.Ordinal))
                .Select(t => t.Name).Order(StringComparer.Ordinal).ToArray();
            if (!expected.SequenceEqual(row.Tests, StringComparer.Ordinal))
            {
                string[] missing = expected.Except(row.Tests, StringComparer.Ordinal).ToArray();
                string[] extra = row.Tests.Except(expected, StringComparer.Ordinal).ToArray();
                problems.Add($"{row.Id}: missing [{string.Join(", ", missing)}], not carrying the ID [{string.Join(", ", extra)}]"
                    + (missing.Length + extra.Length == 0 ? ", out of order (ordinal)" : ""));
            }
        }

        Assert.IsEmpty(problems, string.Join(Environment.NewLine, problems));
    }

    [TestMethod]
    [TestCategory("SM-VER-001")]
    public void EveryTestCategory_IsARequirementInTheReadme()
    {
        Sources s = Loaded.Value;
        string[] unknown = s.Tests.SelectMany(t => t.Categories.Where(c => !s.ReadmeIds.Contains(c, StringComparer.Ordinal)).Select(c => $"{t.Name}: {c}"))
            .ToArray();

        Assert.IsEmpty(unknown, "Categories that are no requirement in the README: " + string.Join(", ", unknown));
    }

    [TestMethod]
    [TestCategory("SM-VER-001")]
    public void EveryTestWithoutARequirementId_IsListed_WithASectionOfTheReadme()
    {
        Sources s = Loaded.Value;
        string[] expected = s.Tests.Where(t => t.Categories.Length == 0).Select(t => t.Name).Order(StringComparer.Ordinal).ToArray();
        string[] listed = s.Untagged.Select(u => u.Test).ToArray();

        CollectionAssert.AreEqual(expected, listed,
            $"Missing [{string.Join(", ", expected.Except(listed, StringComparer.Ordinal))}], " +
            $"not untagged tests [{string.Join(", ", listed.Except(expected, StringComparer.Ordinal))}] (ordinal order).");

        string[] badSections = s.Untagged.Where(u => !s.HasSection(u.Section)).Select(u => $"{u.Test}: {u.Section}").ToArray();
        Assert.IsEmpty(badSections, "Not a section of the README: " + string.Join(", ", badSections));
    }

    [TestMethod]
    [TestCategory("SM-VER-005")]
    public void EveryCell_HoldsOneOfItsAllowedValues()
    {
        var problems = new List<string>();
        foreach (Row row in Loaded.Value.Rows)
        {
            if (!Statuses.Contains(row.Status, StringComparer.Ordinal))
            {
                problems.Add($"{row.Id}: status \"{row.Status}\"");
            }

            foreach (string kind in row.Kinds.Where(k => !Kinds.Contains(k, StringComparer.Ordinal)))
            {
                problems.Add($"{row.Id}: kind \"{kind}\"");
            }

            if (row.Kinds.Contains("source rule", StringComparer.Ordinal) && row.Id != "SM-PRIV-006")
            {
                problems.Add($"{row.Id}: only SM-PRIV-006 is a rule about the source itself (SM-VER-002)");
            }

            if (row.AddedIn is null)
            {
                problems.Add($"{row.Id}: \"Added in\" must be empty or pull request numbers such as \"#4, #16\"");
            }

            if (row.Status == NotMet && row.Note.Length == 0)
            {
                problems.Add($"{row.Id}: a requirement that isn't met needs a note saying why");
            }

            if (row.Status == MetHomeMode && row.Note.Length == 0)
            {
                problems.Add($"{row.Id}: a requirement met for Home mode only needs a note saying why");
            }
        }

        Assert.IsEmpty(problems, string.Join(Environment.NewLine, problems));
    }

    [TestMethod]
    [TestCategory("SM-VER-005")]
    public void AMetRequirement_HasTestsAKind_AndThePullRequestsThatAddedThem()
    {
        var problems = new List<string>();
        foreach (Row row in Loaded.Value.Rows.Where(r => r.Status is Met or MetHomeMode))
        {
            if (row.Kinds.Length == 0)
            {
                problems.Add($"{row.Id}: no kind");
            }

            if (row.AddedIn is not { Length: > 0 })
            {
                problems.Add($"{row.Id}: no pull request that recorded its tests failing");
            }

            // The one way to be met without a test method: a CI run made to fail on purpose (§12.1).
            bool ciRecord = row.Kinds.SequenceEqual(["CI record"]) && Regex.IsMatch(row.Note, @"\bCI run [0-9]+\b");
            if (row.Tests.Length == 0 && !ciRecord)
            {
                problems.Add($"{row.Id}: no tests");
            }
        }

        Assert.IsEmpty(problems, string.Join(Environment.NewLine, problems));
    }

    [TestMethod]
    [TestCategory("SM-VER-005")]
    public void TheSummary_CountsTheRows()
    {
        Sources s = Loaded.Value;
        string expected = $"**Met: {s.Rows.Count(r => r.Status == Met)} of {s.Rows.Count}.** " +
            $"Met for Home mode only: {s.Rows.Count(r => r.Status == MetHomeMode)}. " +
            $"Not met: {s.Rows.Count(r => r.Status == NotMet)}.";
        string[] summaries = s.MatrixLines.Where(l => l.StartsWith("**Met: ", StringComparison.Ordinal)).ToArray();

        Assert.HasCount(1, summaries, "The matrix needs exactly one summary line.");
        Assert.AreEqual(expected, summaries[0]);
    }

    [TestMethod]
    [TestCategory("SM-VER-003")]
    public void EveryRecordedBreak_IsInTheBreakList_BuiltAndFailedATest()
    {
        Sources s = Loaded.Value;
        var problems = new List<string>();
        string[] repeated = s.BreakList.GroupBy(b => b.Id, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToArray();
        if (repeated.Length > 0)
        {
            problems.Add("Break IDs listed more than once: " + string.Join(", ", repeated));
        }

        foreach (BreakDefinition definition in s.BreakList)
        {
            if (!s.ReadmeIds.Contains(definition.Requirement, StringComparer.Ordinal))
            {
                problems.Add($"{definition.Id}: {definition.Requirement} is no requirement in the README");
            }

            if (!s.Record.Breaks.Any(r => r.Id == definition.Id))
            {
                problems.Add($"{definition.Id}: in the break list but never run");
            }
        }

        foreach (RunInfo run in s.Record.Runs.Where(r => r.BaselineFailedCases != 0 || r.BaselineTotalCases == 0))
        {
            problems.Add($"The baseline at {run.Commit} didn't pass");
        }

        foreach (BreakResult result in s.Record.Breaks)
        {
            BreakDefinition? definition = s.BreakList.FirstOrDefault(d => d.Id == result.Id);
            if (definition is null || definition.Requirement != result.Requirement)
            {
                problems.Add($"{result.Id}: not in the break list for {result.Requirement}");
            }

            if (!s.Record.Runs.Any(r => r.Commit == result.Commit))
            {
                problems.Add($"{result.Id}: no run at {result.Commit}");
            }

            if (result.BuildExit != 0)
            {
                problems.Add($"{result.Id}: didn't build");
            }
            else if (result.FailedCases < 1 || result.FailedTests.Length == 0)
            {
                problems.Add($"{result.Id}: failed no test, so nothing caught it");
            }
        }

        Assert.IsEmpty(problems, string.Join(Environment.NewLine, problems));
    }

    [TestMethod]
    [TestCategory("SM-VER-003")]
    public void EachRowsFreshBreaks_AreItsRecordedBreaks_AndAMetRowsFailedOneOfItsTests()
    {
        Sources s = Loaded.Value;
        var problems = new List<string>();
        foreach (Row row in s.Rows)
        {
            string[] recorded = s.Record.Breaks.Where(r => r.Requirement == row.Id).Select(r => r.Id).Order(StringComparer.Ordinal).ToArray();
            if (!recorded.SequenceEqual(row.FreshBreaks, StringComparer.Ordinal))
            {
                problems.Add($"{row.Id}: the record has [{string.Join(", ", recorded)}], the matrix lists [{string.Join(", ", row.FreshBreaks)}] (ordinal order)");
            }

            bool ciRecord = row.Kinds.SequenceEqual(["CI record"]);
            if (row.Status is Met or MetHomeMode && !ciRecord
                && !s.Record.Breaks.Any(r => r.Requirement == row.Id && r.FailedTests.Intersect(row.Tests, StringComparer.Ordinal).Any()))
            {
                problems.Add($"{row.Id}: met, but no recorded break failed one of its tests");
            }
        }

        Assert.IsEmpty(problems, string.Join(Environment.NewLine, problems));
    }

    [TestMethod]
    [TestCategory("SM-VER-003")]
    public void EveryTestNamedInTheRecord_StillExists()
    {
        Sources s = Loaded.Value;
        var names = new HashSet<string>(s.Tests.Select(t => t.Name), StringComparer.Ordinal);
        string[] gone = s.Record.Breaks.SelectMany(r => r.FailedTests.Where(t => !names.Contains(t)).Select(t => $"{r.Id}: {t}")).ToArray();

        Assert.IsEmpty(gone, "The record names tests that don't exist: " + string.Join(", ", gone));
    }

    [TestMethod]
    [TestCategory("SM-VER-002")]
    public void TheReview_ListsEveryTestMethod_OnceInOrdinalOrder()
    {
        Sources s = Loaded.Value;
        string[] expected = s.Tests.Select(t => t.Name).Order(StringComparer.Ordinal).ToArray();
        string[] listed = s.Review.Select(e => e.Test).ToArray();

        CollectionAssert.AreEqual(expected, listed,
            $"Not in the review [{string.Join(", ", expected.Except(listed, StringComparer.Ordinal))}], " +
            $"not test methods [{string.Join(", ", listed.Except(expected, StringComparer.Ordinal))}] (once each, ordinal order).");
    }

    [TestMethod]
    [TestCategory("SM-VER-002")]
    public void EveryReviewEntry_HoldsAllowedValues_AndAReviewedOneSaysWhatItChecks()
    {
        Sources s = Loaded.Value;
        var problems = new List<string>();
        foreach (ReviewEntry entry in s.Review)
        {
            if (entry.KindCell == NotReviewed)
            {
                if (entry.SourceTextOnly.Length != 0 || entry.WhatItChecks.Length != 0)
                {
                    problems.Add($"{entry.Test}: not reviewed, so its other cells must be empty");
                }

                continue;
            }

            string[] ordered = TestKinds.Where(k => entry.Kinds.Contains(k, StringComparer.Ordinal)).ToArray();
            if (entry.Kinds.Length == 0 || !entry.Kinds.SequenceEqual(ordered, StringComparer.Ordinal))
            {
                problems.Add($"{entry.Test}: kind \"{entry.KindCell}\" must be one or more of {string.Join(", ", TestKinds)}, in that order, or \"{NotReviewed}\"");
            }

            if (entry.SourceTextOnly is not ("yes" or "no"))
            {
                problems.Add($"{entry.Test}: source text only \"{entry.SourceTextOnly}\" must be yes or no");
            }

            // A test whose only assertions are text in the source reads source code (source rule), and checks
            // neither what the code does (not behavior) nor its output against fixed values (not known
            // answer); inspection is for a test that reads no source code (docs/verification/README.md).
            if (entry.SourceTextOnly == "yes" && !entry.Kinds.SequenceEqual(["source rule"], StringComparer.Ordinal))
            {
                problems.Add($"{entry.Test}: its only assertions are text in the source, so its kind must be source rule alone, not \"{entry.KindCell}\"");
            }

            if (entry.WhatItChecks.Length == 0)
            {
                problems.Add($"{entry.Test}: a reviewed test must say what it checks");
            }

            bool privacyTest = s.Tests.Any(t => t.Name == entry.Test && t.Categories.Contains("SM-PRIV-006", StringComparer.Ordinal));
            if (entry.Kinds.Contains("source rule", StringComparer.Ordinal) && !privacyTest)
            {
                problems.Add($"{entry.Test}: only SM-PRIV-006's tests are about the source itself (SM-VER-002)");
            }
        }

        Assert.IsEmpty(problems, string.Join(Environment.NewLine, problems));
    }

    [TestMethod]
    [TestCategory("SM-VER-002")]
    public void TheReviewsSummary_CountsItsEntries()
    {
        Sources s = Loaded.Value;
        int notReviewed = s.Review.Count(e => e.KindCell == NotReviewed);
        string expected = $"**Reviewed: {s.Review.Count - notReviewed} of {s.Review.Count}.** " +
            $"Source text only: {s.Review.Count(e => e.SourceTextOnly == "yes")}. Not reviewed: {notReviewed}.";
        string[] summaries = s.ReviewLines.Where(l => l.StartsWith("**Reviewed: ", StringComparison.Ordinal)).ToArray();

        Assert.HasCount(1, summaries, "The review needs exactly one summary line.");
        Assert.AreEqual(expected, summaries[0]);
    }

    [TestMethod]
    [TestCategory("SM-VER-002")]
    public void EachRequirementsKind_IsTheKindsTheReviewGaveItsTests()
    {
        Sources s = Loaded.Value;
        Dictionary<string, ReviewEntry> byTest = s.Review.GroupBy(e => e.Test, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var problems = new List<string>();
        foreach (Row row in s.Rows)
        {
            if (row.Kinds.Contains("review", StringComparer.Ordinal) && row.Id != "SM-VER-002")
            {
                problems.Add($"{row.Id}: only SM-VER-002 rests on the review");
            }

            // A row whose tests aren't all reviewed yet can't be compared; SM-VER-002 is then not met.
            ReviewEntry?[] entries = row.Tests.Select(t => byTest.GetValueOrDefault(t)).ToArray();
            if (entries.Any(e => e is null || e.KindCell == NotReviewed))
            {
                continue;
            }

            string[] fromReview = TestKinds.Where(k => entries.Any(e => e!.Kinds.Contains(k, StringComparer.Ordinal))).ToArray();
            string[] inMatrix = row.Kinds.Where(k => k is not ("CI record" or "review")).ToArray();
            if (!fromReview.SequenceEqual(inMatrix, StringComparer.Ordinal))
            {
                problems.Add($"{row.Id}: the matrix says [{string.Join(", ", inMatrix)}], the review gives its tests [{string.Join(", ", fromReview)}]");
            }
        }

        Assert.IsEmpty(problems, string.Join(Environment.NewLine, problems));
    }

    [TestMethod]
    [TestCategory("SM-VER-002")]
    public void SmVer002_IsMetOnlyWhenEveryTestIsReviewed_AndNoneChecksOnlySourceText()
    {
        Sources s = Loaded.Value;
        Row row = s.Rows.Single(r => r.Id == "SM-VER-002");
        var problems = new List<string>();
        if (row.Status != NotMet)
        {
            problems.AddRange(s.Review.Where(e => e.KindCell == NotReviewed).Select(e => $"{e.Test} is not reviewed"));
            problems.AddRange(s.Review.Where(e => e.SourceTextOnly == "yes").Select(e => $"{e.Test} checks only text in the source"));
            if (!row.Kinds.Contains("review", StringComparer.Ordinal))
            {
                problems.Add("its kind doesn't include review");
            }
        }

        Assert.IsEmpty(problems, "SM-VER-002 is marked met, but: " + string.Join("; ", problems));
    }

    private sealed record TestInfo(string Name, string[] Categories);

    private sealed record Row(string Id, string Status, string[] Kinds, string[] Tests, int[]? AddedIn, string[] FreshBreaks, string Note);

    private sealed record BreakDefinition(string Id, string Requirement);

    private sealed record RunInfo(string Commit, int BaselineTotalCases, int BaselineFailedCases);

    private sealed record BreakResult(string Id, string Requirement, string Commit, int BuildExit, int FailedCases, string[] FailedTests);

    private sealed record BreakRecord(List<RunInfo> Runs, List<BreakResult> Breaks);

    private sealed record UntaggedRow(string Test, string Section);

    /// <summary>One row of docs/verification/review.md: a test method and what the review found.</summary>
    private sealed record ReviewEntry(string Test, string KindCell, string[] Kinds, string SourceTextOnly, string WhatItChecks);

    private sealed class Sources
    {
        public required string[] ReadmeLines { get; init; }

        public required List<string> ReadmeIds { get; init; }

        public required string[] MatrixLines { get; init; }

        public required List<Row> Rows { get; init; }

        public required List<UntaggedRow> Untagged { get; init; }

        public required List<TestInfo> Tests { get; init; }

        public required List<BreakDefinition> BreakList { get; init; }

        public required BreakRecord Record { get; init; }

        public required string[] ReviewLines { get; init; }

        public required List<ReviewEntry> Review { get; init; }

        /// <summary>"§3.2" or "§5": a heading such as "### 3.2 Scoring endpoint" or "## 5. Quantization".</summary>
        public bool HasSection(string section)
        {
            Match m = Regex.Match(section, @"\A§([0-9]+(?:\.[0-9]+)?)\z");
            if (!m.Success)
            {
                return false;
            }

            string number = Regex.Escape(m.Groups[1].Value);
            return ReadmeLines.Any(l => Regex.IsMatch(l, $@"\A#{{2,3}} {number}\.? "));
        }

        public static Sources Load()
        {
            string root = RepositoryRoot();
            string[] readme = File.ReadAllLines(Path.Combine(root, "README.md"));
            string[] matrix = File.ReadAllLines(Path.Combine(root, "docs", "verification", "coverage-matrix.md"));

            var ids = readme.Select(l => Regex.Match(l, @"\A\| (SM-[A-Z]+-[0-9]{3}) \|")).Where(m => m.Success).Select(m => m.Groups[1].Value).ToList();

            List<Dictionary<string, string>> requirementRows = Table(matrix, "Requirement");
            var rows = requirementRows.Select(c => new Row(
                c["Requirement"],
                c["Status"],
                SplitList(c["Kind"], ","),
                SplitList(c["Tests"], "<br>").Select(Unquote).ToArray(),
                PullRequests(c["Added in"]),
                SplitList(c["Fresh break"], ","),
                c["Note"])).ToList();
            var untagged = Table(matrix, "Test").Select(c => new UntaggedRow(Unquote(c["Test"]), c["README section"])).ToList();
            string[] review = File.ReadAllLines(Path.Combine(root, "docs", "verification", "review.md"));
            var entries = Table(review, "Test", "review").Select(c => new ReviewEntry(
                Unquote(c["Test"]),
                c["Kind"],
                c["Kind"] == NotReviewed ? [] : SplitList(c["Kind"], ","),
                c["Source text only"],
                c["What it checks"])).ToList();

            return new Sources
            {
                ReadmeLines = readme,
                ReadmeIds = ids,
                MatrixLines = matrix,
                Rows = rows,
                Untagged = untagged,
                Tests = TestMethods(),
                BreakList = ReadBreakList(Path.Combine(root, "docs", "verification", "breaks.json")),
                Record = ReadRecord(Path.Combine(root, "docs", "verification", "break-run.json")),
                ReviewLines = review,
                Review = entries,
            };
        }

        /// <summary>The breaks to run (docs/verification/README.md): each one's id and requirement.</summary>
        private static List<BreakDefinition> ReadBreakList(string path)
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllBytes(path));
            return [.. document.RootElement.EnumerateArray().Select(b => new BreakDefinition(
                b.GetProperty("id").GetString()!, b.GetProperty("requirement").GetString()!))];
        }

        /// <summary>What the runs recorded (docs/verification/README.md).</summary>
        private static BreakRecord ReadRecord(string path)
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllBytes(path));
            JsonElement root = document.RootElement;
            List<RunInfo> runs = [.. root.GetProperty("runs").EnumerateArray().Select(r => new RunInfo(
                r.GetProperty("commit").GetString()!,
                r.GetProperty("baseline").GetProperty("total_cases").GetInt32(),
                r.GetProperty("baseline").GetProperty("failed_cases").GetInt32()))];
            List<BreakResult> breaks = [.. root.GetProperty("breaks").EnumerateArray().Select(b => new BreakResult(
                b.GetProperty("id").GetString()!,
                b.GetProperty("requirement").GetString()!,
                b.GetProperty("commit").GetString()!,
                b.GetProperty("build_exit").GetInt32(),
                b.TryGetProperty("failed_cases", out JsonElement cases) ? cases.GetInt32() : 0,
                b.TryGetProperty("failed_tests", out JsonElement tests) ? [.. tests.EnumerateArray().Select(t => t.GetString()!)] : []))];
            return new BreakRecord(runs, breaks);
        }

        /// <summary>The rows of the table whose header's first cell is <paramref name="firstColumn"/>, as column name to cell.</summary>
        private static List<Dictionary<string, string>> Table(string[] lines, string firstColumn, string file = "matrix")
        {
            int header = Array.FindIndex(lines, l => l.StartsWith($"| {firstColumn} |", StringComparison.Ordinal));
            if (header < 0)
            {
                throw new InvalidDataException($"The {file} has no table starting with the column \"{firstColumn}\".");
            }

            string[] names = Cells(lines[header]);
            var rows = new List<Dictionary<string, string>>();
            for (int i = header + 2; i < lines.Length && lines[i].StartsWith('|'); i++)
            {
                string[] cells = Cells(lines[i]);
                if (cells.Length != names.Length)
                {
                    throw new InvalidDataException($"Line {i + 1} of the {file} has {cells.Length} cells, not {names.Length}.");
                }

                rows.Add(names.Zip(cells).ToDictionary(p => p.First, p => p.Second, StringComparer.Ordinal));
            }

            return rows;
        }

        private static string[] Cells(string line) => line.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray();

        private static string[] SplitList(string cell, string separator) =>
            cell.Length == 0 ? [] : cell.Split(separator).Select(p => p.Trim()).ToArray();

        private static string Unquote(string name) =>
            name.Length > 2 && name[0] == '`' && name[^1] == '`'
                ? name[1..^1]
                : throw new InvalidDataException($"A test name in the matrix must be in backticks: {name}");

        /// <summary>"#4, #16" as [4, 16]; empty as []; anything else as null.</summary>
        private static int[]? PullRequests(string cell) =>
            cell.Length == 0 ? []
            : Regex.IsMatch(cell, @"\A#[1-9][0-9]*(, #[1-9][0-9]*)*\z") ? cell.Split(", ").Select(p => int.Parse(p[1..], System.Globalization.CultureInfo.InvariantCulture)).ToArray()
            : null;

        /// <summary>
        /// Every test method MSTest would run in this assembly, as Class.Method, with its categories as
        /// MSTest gives them: the method's, its class's and the assembly's, each once.
        /// </summary>
        private static List<TestInfo> TestMethods()
        {
            Assembly assembly = typeof(CoverageMatrixTests).Assembly;
            string[] assemblyCategories = Categories(assembly.GetCustomAttributes<TestCategoryAttribute>());
            var tests = assembly.GetTypes()
                .Where(t => !t.IsAbstract && t.GetCustomAttribute<TestClassAttribute>() is not null)
                .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                    .Where(m => m.GetCustomAttribute<TestMethodAttribute>() is not null)
                    .Select(m => new TestInfo(
                        t.Name + "." + m.Name,
                        [.. Categories(m.GetCustomAttributes<TestCategoryAttribute>())
                            .Concat(Categories(t.GetCustomAttributes<TestCategoryAttribute>()))
                            .Concat(assemblyCategories)
                            .Distinct(StringComparer.Ordinal)])))
                .ToList();

            // Class.Method names one test: two classes or overloads of the same name would make a row ambiguous.
            string[] repeated = tests.GroupBy(t => t.Name, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToArray();
            if (repeated.Length > 0)
            {
                throw new InvalidDataException("These test names are not unique: " + string.Join(", ", repeated));
            }

            return tests;
        }

        private static string[] Categories(IEnumerable<TestCategoryAttribute> attributes) =>
            [.. attributes.SelectMany(c => c.TestCategories)];

        private static string RepositoryRoot()
        {
            for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, "SecretModel.slnx")))
                {
                    return dir.FullName;
                }
            }

            throw new DirectoryNotFoundException("SecretModel.slnx was not found above the test output folder.");
        }
    }
}
