// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29. AI-generated. The bad-arguments
// test checks every value typed, 2026-12-04 (PR F, Harness).
//
// Tests for the harness tool's command line (README §11.1, SM-PS-001): `journal` writes the journal
// into a folder outside any git repository and prints its path, with the approved defaults (20
// cards, seed 1, 300 purchases each), and refuses anything else without repeating what was typed.
// Each test uses its own new folder under the system temp folder and deletes it afterwards.

using SecretModel.Core.Journal;
using SecretModel.Harness;

namespace SecretModel.Tests.Harness;

[TestClass]
public sealed class HarnessCommandTests
{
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
    [TestCategory("SM-PS-001")]
    public void Journal_WritesTheFile_AndPrintsItsPath()
    {
        string folder = Path.Combine(root, "work");
        var (code, output, error) = Run("journal", "--out", folder, "--cards", "2", "--seed", "4", "--history", "15");

        string path = Path.Combine(folder, "harness-seed4-cards2.jsonl");
        Assert.AreEqual(0, code, error);
        Assert.AreEqual(path + Environment.NewLine, output);
        using var expected = new MemoryStream();
        HarnessData.WriteJournal(expected, 2, 4, 15);
        CollectionAssert.AreEqual(expected.ToArray(), File.ReadAllBytes(path));
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void Journal_Defaults_Are20Cards_Seed1_300PurchasesEach()
    {
        var (code, _, error) = Run("journal", "--out", root);

        Assert.AreEqual(0, code, error);
        JournalReadResult result = JournalFile.Read(File.ReadAllBytes(Path.Combine(root, "harness-seed1-cards20.jsonl")));
        Assert.HasCount(6_000, result.Records);
        Assert.HasCount(20, result.Records.Select(r => r.CardToken).Distinct());
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    public void Journal_RefusesAFolderInsideAGitRepository()
    {
        string repository = Path.Combine(root, "repo");
        Directory.CreateDirectory(Path.Combine(repository, ".git"));
        string folder = Path.Combine(repository, "journals");

        var (code, output, error) = Run("journal", "--out", folder);

        Assert.AreEqual(2, code);
        Assert.AreEqual("", output);
        Assert.Contains("outside any git repository", error);
        Assert.IsFalse(Directory.Exists(folder));
    }

    [TestMethod]
    [TestCategory("SM-PS-001")]
    [DataRow("")]
    [DataRow("score --out {out}")]
    [DataRow("journal")]
    [DataRow("journal --out")]
    [DataRow("journal --out {out} --cards")]
    [DataRow("journal --out {out} --cards abc")]
    [DataRow("journal --out {out} --cards -1")]
    [DataRow("journal --out {out} --cards 0")]
    [DataRow("journal --out {out} --history 100001")]
    [DataRow("journal --out {out} --seed 1000000000000")]
    [DataRow("journal --out {out} --bogus 1")]
    [DataRow("journal --out {out} --cards 4111111111111111")]
    public void Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing(string line)
    {
        // Split before putting the folder in, so a folder with a space in its name stays one argument.
        string[] args = [.. line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(a => a == "{out}" ? root : a)];
        var (code, output, error) = Run(args);

        Assert.AreEqual(2, code);
        Assert.AreEqual("", output);
        Assert.IsEmpty(Directory.GetFileSystemEntries(root));
        Assert.DoesNotContain("4111111111111111", error);
        Assert.DoesNotContain("bogus", error);

        // Every value typed is never repeated (README §11.1). A one-character value ("0") can't be
        // searched for, and the tool's own option names are in its usage text.
        foreach (string typed in args.Skip(1).Where(a => a.Length > 1 && !KnownOptions.Contains(a)))
        {
            Assert.DoesNotContain(typed, error, $"{line}: {typed} is repeated");
        }
    }

    private static readonly string[] KnownOptions = ["--out", "--cards", "--seed", "--history", "--url", "--client-pfx", "--other-client-pfx", "--server-thumbprint"];

    private static (int Code, string Output, string Error) Run(params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        int code = HarnessCommand.Run(args, output, error);
        return (code, output.ToString(), error.ToString());
    }
}
