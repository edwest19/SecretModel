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
    private static readonly string[] Kinds = ["behavior", "known answer", "source rule", "CI record", "review"];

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

    private sealed record TestInfo(string Name, string[] Categories);

    private sealed record Row(string Id, string Status, string[] Kinds, string[] Tests, int[]? AddedIn, string[] FreshBreaks, string Note);

    private sealed record BreakDefinition(string Id, string Requirement);

    private sealed record RunInfo(string Commit, int BaselineTotalCases, int BaselineFailedCases);

    private sealed record BreakResult(string Id, string Requirement, string Commit, int BuildExit, int FailedCases, string[] FailedTests);

    private sealed record BreakRecord(List<RunInfo> Runs, List<BreakResult> Breaks);

    private sealed record UntaggedRow(string Test, string Section);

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
        private static List<Dictionary<string, string>> Table(string[] lines, string firstColumn)
        {
            int header = Array.FindIndex(lines, l => l.StartsWith($"| {firstColumn} |", StringComparison.Ordinal));
            if (header < 0)
            {
                throw new InvalidDataException($"The matrix has no table starting with the column \"{firstColumn}\".");
            }

            string[] names = Cells(lines[header]);
            var rows = new List<Dictionary<string, string>>();
            for (int i = header + 2; i < lines.Length && lines[i].StartsWith('|'); i++)
            {
                string[] cells = Cells(lines[i]);
                if (cells.Length != names.Length)
                {
                    throw new InvalidDataException($"Line {i + 1} of the matrix has {cells.Length} cells, not {names.Length}.");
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

        /// <summary>Every test method MSTest would run in this assembly, as Class.Method, with its categories.</summary>
        private static List<TestInfo> TestMethods()
        {
            var tests = typeof(CoverageMatrixTests).Assembly.GetTypes()
                .Where(t => !t.IsAbstract && t.GetCustomAttribute<TestClassAttribute>() is not null)
                .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                    .Where(m => m.GetCustomAttribute<TestMethodAttribute>() is not null)
                    .Select(m => new TestInfo(
                        t.Name + "." + m.Name,
                        m.GetCustomAttributes<TestCategoryAttribute>().SelectMany(c => c.TestCategories).ToArray())))
                .ToList();

            // Class.Method names one test: two classes or overloads of the same name would make a row ambiguous.
            string[] repeated = tests.GroupBy(t => t.Name, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToArray();
            if (repeated.Length > 0)
            {
                throw new InvalidDataException("These test names are not unique: " + string.Join(", ", repeated));
            }

            return tests;
        }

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
