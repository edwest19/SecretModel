// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-25; PRIV-006-b's rows added
// 2026-12-02, after the independent review; PRIV-006-e's rows (names after numbers, directives'
// symbols, Unicode escapes, formatting characters) added 2026-12-03; a char-literal row that can fail and
// interpolated raw strings, 2026-12-03, after review group 9. AI-generated.
//
// Tests for README SM-PRIV-006. The first test scans the real server source; the others check the
// scanner itself. A scanner that silently found nothing would fail ForbiddenIdentifiers_AreFound and
// Hits_ReportTheirLineNumber; OtherWords_CommentsAndStrings_AreNotHits checks that it finds no more
// than it should (header corrected 2026-12-03, after review group 9).

namespace SecretModel.Tests.Privacy;

[TestClass]
public sealed class ForbiddenIdentifierTests
{
    [TestMethod]
    [TestCategory("SM-PRIV-006")]
    public void ServerSource_HasNoForbiddenIdentifiers()
    {
        string src = Path.Combine(RepositoryRoot(), "src");
        string[] files = [.. Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"))
            .Order(StringComparer.Ordinal)];
        Assert.IsGreaterThanOrEqualTo(5, files.Length, $"Expected the server source files under {src}.");

        var hits = new List<string>();
        foreach (string file in files)
        {
            foreach (ForbiddenIdentifierScanner.Hit hit in ForbiddenIdentifierScanner.Scan(File.ReadAllText(file)))
            {
                hits.Add($"{Path.GetRelativePath(src, file)}:{hit.Line} {hit.Identifier} ({hit.Reason})");
            }
        }

        Assert.IsEmpty(hits, string.Join(Environment.NewLine, hits));
    }

    [TestMethod]
    [TestCategory("SM-PRIV-006")]
    [DataRow("int pan = 0;", "pan")]
    [DataRow("string PanToken;", "PanToken")]
    [DataRow("var rawPAN = x;", "rawPAN")]
    [DataRow("int _pan;", "_pan")]
    [DataRow("int @pan;", "pan")]
    [DataRow("string CardNumber;", "CardNumber")]
    [DataRow("string card_number;", "card_number")]
    [DataRow("string cardnumber;", "cardnumber")]
    [DataRow("string CardHolderName;", "CardHolderName")]
    [DataRow("string cardholder;", "cardholder")]
    [DataRow("int cvv2;", "cvv2")]
    [DataRow("int CVVCode;", "CVVCode")]
    [DataRow("DateTime Expiry;", "Expiry")]
    [DataRow("char q = '\"'; int pan;", "pan")]           // a quote in a char literal must not open a string
    [DataRow("string s = @\"a\"\"b\"; int pan;", "pan")]  // verbatim string with an escaped quote
    [DataRow("string s = \"a\\\"b\"; int pan;", "pan")]   // regular string with an escaped quote
    [DataRow("string s = $\"{(a ? \"}\" : \"x\")}\"; int pan;", "pan")] // nested string inside a hole
    [DataRow("/* x */ int pan;", "pan")]
    [DataRow("string CardNumbers;", "CardNumbers")]                       // PRIV-006-b: plurals
    [DataRow("string card_numbers;", "card_numbers")]
    [DataRow("string cardnumbers;", "cardnumbers")]
    [DataRow("string CardHolders;", "CardHolders")]
    [DataRow("string cardholders;", "cardholders")]
    [DataRow("int Pans;", "Pans")]
    [DataRow("var PANs = x;", "PANs")]                                    // capitals and a plural s
    [DataRow("int cvvs;", "cvvs")]
    [DataRow("DateTime[] Expiries;", "Expiries")]
    [DataRow("string s = $\"{items.Select(pan => 1)}\";", "pan")]        // declared in a hole by a lambda
    [DataRow("string s = $\"{(int.TryParse(t, out int pan) ? 1 : 0)}\";", "pan")] // by an out variable
    [DataRow("string s = $\"{(o is int pan ? 1 : 0)}\";", "pan")]        // by a pattern
    [DataRow("string s = $@\"{(o is int pan ? 1 : 0)}\";", "pan")]       // in a verbatim interpolated string
    [DataRow("string s = $\"{$\"{(o is int pan ? 1 : 0)}\"}\";", "pan")] // in a string inside a hole
    [DataRow("var r = a[1..pan];", "pan")]                               // PRIV-006-e: a name after a number
    [DataRow("var r = items.Take(0..cvv);", "cvv")]
    [DataRow("var r = a[0x1F..pan];", "pan")]                            // after a hex number
    [DataRow("var r = a[1..x.Expiry.Days];", "Expiry")]                  // a dotted name after a number
    [DataRow("var r = 1.Pan();", "Pan")]                                 // a member of a number
    [DataRow("var r = 1.5e3.Pan();", "Pan")]                             // a member of a real number
    [DataRow("int x = 1pan;", "pan")]          // not valid C#: the number ends where C# ends it, at 1
    [DataRow("#define pan", "pan")]                                      // directives' symbols
    [DataRow("#undef PAN", "PAN")]
    [DataRow("#if DEBUG && CardNumber", "CardNumber")]
    [DataRow("#elif !cvv", "cvv")]
    [DataRow("  #  if (x || Expiry) // note", "Expiry")]                 // spaces around #, a comment
    [DataRow("int \\u0070an;", "\\u0070an")]                             // Unicode escapes, reported as written
    [DataRow("int \\U00000070an;", "\\U00000070an")]
    [DataRow("string Card\\u004Eumber;", "Card\\u004Eumber")]
    [DataRow("int @\\u0070an;", "\\u0070an")]
    [DataRow("int pa\u200Dn;", "pa\u200Dn")]   // a zero-width joiner (U+200D, a formatting character) in the name
    [DataRow("int pa\\u200Dn;", "pa\\u200Dn")] // the same, written as an escape
    public void ForbiddenIdentifiers_AreFound(string code, string expectedIdentifier)
    {
        IReadOnlyList<ForbiddenIdentifierScanner.Hit> hits = ForbiddenIdentifierScanner.Scan(code);
        Assert.HasCount(1, hits, $"Expected one hit in: {code}");
        Assert.AreEqual(expectedIdentifier, hits[0].Identifier);
    }

    [TestMethod]
    [TestCategory("SM-PRIV-006")]
    [DataRow("Span<byte> buffer; int expand; Company company; Pane pane; panel x;")]
    [DataRow("// the cardholder's pan and cvv")]
    [DataRow("/* pan\n cvv */")]
    [DataRow("/// <summary>Never stores a pan.</summary>")]
    [DataRow("string s = \"pan cvv expiry\";")]
    [DataRow("string s = @\"card number\";")]
    [DataRow("string s = $\"value {x} pan\";")]
    [DataRow("char q = '\"'; string s = \"pan\";")]                 // a quote in a char literal opens no string
    [DataRow("#region pan helpers")]
    [DataRow("int x = 0x3A3;")]   // fails only if the scanner throws: no forbidden word is spelled with a number's letters
    [DataRow("string CardToken; int Number; string Holder;")]
    [DataRow("Span<byte> spans; int expands; string Companies; Pane[] panes; string URLs; int IDs;")]
    [DataRow("string s = $\"{x} pans cvvs card numbers\";")]           // plural words in a string's text
    [DataRow("string s = $@\"{x /* pan */}\";")]                       // a comment inside a hole
    [DataRow("#error pan cvv\n#warning card number\n#endregion pan")]  // PRIV-006-e: directives' free text
    [DataRow("#if DEBUG // the pan")]                                  // a comment on a directive line
    [DataRow("string s = \"\\u0022pan\\u0022\"; // \\u000A cvv")]   // escapes stay text: a quote in a string, a newline in a comment
    public void OtherWords_CommentsAndStrings_AreNotHits(string code)
    {
        Assert.IsEmpty(ForbiddenIdentifierScanner.Scan(code), $"Unexpected hit in: {code}");
    }

    [TestMethod]
    [TestCategory("SM-PRIV-006")]
    public void Hits_ReportTheirLineNumber()
    {
        IReadOnlyList<ForbiddenIdentifierScanner.Hit> hits =
            ForbiddenIdentifierScanner.Scan("// one\nstring s = @\"two\nnot code\";\nint pan;"); // a verbatim string may span lines
        Assert.HasCount(1, hits);
        Assert.AreEqual(4, hits[0].Line);
    }

    [TestMethod]
    [TestCategory("SM-PRIV-006")]
    [DataRow("string s = \"\"\"raw\"\"\";")]
    [DataRow("string s = $\"\"\"raw {x}\"\"\";")]
    [DataRow("string s = $$\"\"\"raw {{x}}\"\"\";")]
    public void UnsupportedRawStringLiteral_Throws(string code)
    {
        Assert.ThrowsExactly<NotSupportedException>(() => ForbiddenIdentifierScanner.Scan(code));
    }

    private static string RepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "SecretModel.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException("SecretModel.slnx was not found above the test output folder.");
    }
}
