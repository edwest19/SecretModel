// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-25; plurals and interpolation holes
// added 2026-12-02 (PRIV-006-b, found by the independent review); names after numbers, directives'
// symbols, Unicode escapes and formatting characters added 2026-12-03 (PRIV-006-e). AI-generated.
//
// README SM-PRIV-006: no identifier in src/ may name a card-data concept. This scanner removes
// comments, string literals, character literals and the text of preprocessor lines from C# source,
// then splits every remaining identifier into words (CardHolder -> card, holder) and reports
// forbidden ones. It is word-based, not a substring search, so Span and expand are not hits. A
// forbidden word counts in its plural too (CardNumbers, PANs).
//
// It reads names as the C# compiler does (C# language specification, §6.4 and §6.5):
// - A number ends where C# ends it (§6.4.5.3 and §6.4.5.4): digits, a '.' only before a digit, an
//   exponent, a suffix. What follows is code, so the name in a[1..pan] or 1.Pan() is scanned.
// - Identifiers are compared after "\uXXXX" and "\UXXXXXXXX" escapes are decoded and formatting
//   characters (Unicode category Cf) are removed (§6.4.3): \u0070an and pa(U+200D)n are both pan.
//   A hit reports the name as written.
// - The symbols in #define, #undef, #if and #elif lines are scanned (§6.5.4, §6.5.5); a '//' comment
//   ending such a line stays a comment (§6.5.1). Every other directive line is blanked: #region,
//   #endregion, #error and #warning hold free text, like comments; #pragma, #nullable, #line, #else
//   and #endif hold diagnostic IDs, keywords, numbers or nothing.
//
// In an interpolated string only the text is removed. The code in its {holes} is scanned like any
// other code, because a hole can declare names (a lambda's parameter, an out variable, a pattern).
// The whole hole is scanned, its width and format parts included: that can add a hit, never hide one.
// Constructs the scanner does not understand (raw string literals) make it throw, so it can never
// skip code silently.

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SecretModel.Tests.Privacy;

internal static partial class ForbiddenIdentifierScanner
{
    internal sealed record Hit(int Line, string Identifier, string Reason);

    // §6.4.3: a letter (Lu, Ll, Lt, Lm, Lo, Nl) or '_' first, then letters, digits (Nd), connectors (Pc),
    // combining marks (Mn, Mc) and formatting characters (Cf); any of them may be a Unicode escape.
    [GeneratedRegex(@"@?(?:[\p{L}\p{Nl}_]|\\u[0-9A-Fa-f]{4}|\\U[0-9A-Fa-f]{8})(?:[\p{L}\p{Nl}\p{Nd}\p{Pc}\p{Mn}\p{Mc}\p{Cf}]|\\u[0-9A-Fa-f]{4}|\\U[0-9A-Fa-f]{8})*")]
    private static partial Regex IdentifierPattern();

    [GeneratedRegex(@"\\u([0-9A-Fa-f]{4})|\\U([0-9A-Fa-f]{8})")]
    private static partial Regex EscapePattern();

    // Capitals with a final lowercase s stay one word (PANs -> pans), then as before: CVVCode -> CVV, Code.
    [GeneratedRegex(@"\p{Lu}{2,}s(?!\p{Ll})|\p{Lu}+(?!\p{Ll})|\p{Lu}?\p{Ll}+|\p{Nd}+|\p{Lo}+")]
    private static partial Regex WordPattern();

    public static IReadOnlyList<Hit> Scan(string source)
    {
        string code = RemoveNonCode(source);
        var hits = new List<Hit>();
        int line = 1;
        int lineStart = 0;
        foreach (Match m in IdentifierPattern().Matches(code))
        {
            for (int i = lineStart; i < m.Index; i++)
            {
                if (code[i] == '\n')
                {
                    line++;
                }
            }

            lineStart = m.Index;
            string identifier = m.Value.TrimStart('@');
            string? reason = ForbiddenReason(Words(NameAsCompiled(identifier)));
            if (reason is not null)
            {
                hits.Add(new Hit(line, identifier, reason));
            }
        }

        return hits;
    }

    public static IReadOnlyList<string> Words(string identifier) =>
        [.. WordPattern().Matches(identifier).Select(w => w.Value.ToLowerInvariant())];

    // The name as the compiler compares it (§6.4.3): escapes decoded, formatting characters removed.
    internal static string NameAsCompiled(string identifier)
    {
        string decoded = EscapePattern().Replace(identifier, e => e.Groups[1].Success
            ? ((char)Convert.ToInt32(e.Groups[1].Value, 16)).ToString()
            : char.ConvertFromUtf32(Convert.ToInt32(e.Groups[2].Value, 16)));
        return string.Concat(decoded.Where(c => char.GetUnicodeCategory(c) != UnicodeCategory.Format));
    }

    private static string? ForbiddenReason(IReadOnlyList<string> words)
    {
        for (int i = 0; i < words.Count; i++)
        {
            string w = Singular(words[i]);
            string? next = i + 1 < words.Count ? Singular(words[i + 1]) : null;
            if (w is "pan" or "cvv" or "expiry" or "cardholder" or "cardnumber")
            {
                return w;
            }

            if (w == "card" && next is "number" or "holder")
            {
                return $"card {next}";
            }
        }

        return null;
    }

    // The plurals of the forbidden words, as their singular: a plural names the same concept.
    private static string Singular(string word) => word switch
    {
        "pans" or "cvvs" or "cardholders" or "cardnumbers" or "numbers" or "holders" => word[..^1],
        "expiries" => "expiry",
        _ => word,
    };

    // Replaces comments, literals and directives' text with spaces, keeping newlines so line numbers
    // hold. The code in an interpolated string's holes and the symbols of #define, #undef, #if and
    // #elif lines are kept.
    internal static string RemoveNonCode(string s) => RemoveNonCode(s, inHole: false);

    private static string RemoveNonCode(string s, bool inHole)
    {
        var output = new StringBuilder(s.Length);
        int i = 0;
        bool atLineStart = true;
        while (i < s.Length)
        {
            char c = s[i];
            if (!inHole && atLineStart && c == '#')
            {
                int lineEnd = s.IndexOf('\n', i) is int nl and >= 0 ? nl : s.Length;
                if (EndOfSymbolDirectiveName(s, i, lineEnd) is int nameEnd and > 0)
                {
                    // Only "#" and the directive's name are blanked: its symbols, and any comment
                    // ending the line, are read like other code.
                    i = Blank(s, i, nameEnd, output);
                    atLineStart = false;
                    continue;
                }

                i = Blank(s, i, lineEnd, output);
                continue;
            }

            if (c == '/' && Peek(s, i + 1) == '/')
            {
                i = Blank(s, i, s.IndexOf('\n', i) is int nl and >= 0 ? nl : s.Length, output);
                continue;
            }

            if (c == '/' && Peek(s, i + 1) == '*')
            {
                int end = s.IndexOf("*/", i + 2, StringComparison.Ordinal);
                if (end < 0)
                {
                    throw new FormatException("Unterminated /* comment.");
                }

                i = Blank(s, i, end + 2, output);
                continue;
            }

            if (c == '\'')
            {
                i = Blank(s, i, EndOfCharLiteral(s, i), output);
                atLineStart = false;
                continue;
            }

            if (StringPrefixLength(s, i) is int prefix and > 0)
            {
                i = AppendString(s, i, prefix, output);
                atLineStart = false;
                continue;
            }

            if (char.IsAsciiDigit(c) && (i == 0 || !IsIdentifierChar(s[i - 1])))
            {
                i = Blank(s, i, EndOfNumber(s, i), output);
                atLineStart = false;
                continue;
            }

            output.Append(c);
            atLineStart = c == '\n' || (atLineStart && c is ' ' or '\t' or '\r');
            i++;
        }

        return output.ToString();
    }

    // If the directive starting with '#' at i is #define, #undef, #if or #elif (spaces may follow the
    // '#', §6.5.1), returns the index after its name; otherwise 0.
    private static int EndOfSymbolDirectiveName(string s, int i, int lineEnd)
    {
        int j = i + 1;
        while (j < lineEnd && s[j] is not ('\r' or '\n') && char.IsWhiteSpace(s[j]))
        {
            j++;
        }

        int nameStart = j;
        while (j < lineEnd && char.IsAsciiLetterLower(s[j]))
        {
            j++;
        }

        bool nameEnds = j == lineEnd || !IsIdentifierChar(s[j]);
        return nameEnds && s[nameStart..j] is "define" or "undef" or "if" or "elif" ? j : 0;
    }

    // Returns the index after the number starting at i, which ends where C# ends it (§6.4.5.3 and
    // §6.4.5.4). A '.' belongs to the number only before a digit, so 1..pan and 1.Pan() end it at 1.
    private static int EndOfNumber(string s, int i)
    {
        if (s[i] == '0' && Peek(s, i + 1) is 'x' or 'X')
        {
            return EndOfIntegerSuffix(s, SkipDigits(s, i + 2, char.IsAsciiHexDigit));
        }

        if (s[i] == '0' && Peek(s, i + 1) is 'b' or 'B')
        {
            return EndOfIntegerSuffix(s, SkipDigits(s, i + 2, d => d is '0' or '1'));
        }

        i = SkipDigits(s, i, char.IsAsciiDigit);
        bool real = false;
        if (Peek(s, i) == '.' && char.IsAsciiDigit(Peek(s, i + 1)))
        {
            i = SkipDigits(s, i + 1, char.IsAsciiDigit);
            real = true;
        }

        if (Peek(s, i) is 'e' or 'E')
        {
            int j = Peek(s, i + 1) is '+' or '-' ? i + 2 : i + 1;
            if (char.IsAsciiDigit(Peek(s, j)))
            {
                i = SkipDigits(s, j, char.IsAsciiDigit);
                real = true;
            }
        }

        if (Peek(s, i) is 'F' or 'f' or 'D' or 'd' or 'M' or 'm')
        {
            return i + 1;
        }

        return real ? i : EndOfIntegerSuffix(s, i);
    }

    // Digits and the '_' separators between them.
    private static int SkipDigits(string s, int i, Func<char, bool> isDigit)
    {
        while (i < s.Length && (isDigit(s[i]) || s[i] == '_'))
        {
            i++;
        }

        return i;
    }

    // U, L, UL or LU in any case.
    private static int EndOfIntegerSuffix(string s, int i)
    {
        char a = char.ToLowerInvariant(Peek(s, i));
        char b = char.ToLowerInvariant(Peek(s, i + 1));
        if ((a == 'u' && b == 'l') || (a == 'l' && b == 'u'))
        {
            return i + 2;
        }

        return a is 'u' or 'l' ? i + 1 : i;
    }

    // Length of the prefix ($, @, $@, @$ then ") if a string literal starts at i, else 0.
    private static int StringPrefixLength(string s, int i)
    {
        int j = i;
        while (j < s.Length && s[j] is '$' or '@' && j - i < 2)
        {
            j++;
        }

        if (Peek(s, j) != '"')
        {
            return 0;
        }

        // Three quotes open a raw string literal, unless the string is verbatim (@"""" is a verbatim
        // string holding one quote). Raw strings can't be verbatim.
        bool verbatim = s.AsSpan(i, j - i).Contains('@');
        if (!verbatim && Peek(s, j + 1) == '"' && Peek(s, j + 2) == '"')
        {
            throw new NotSupportedException(
                "Raw string literals (\"\"\") are not supported by ForbiddenIdentifierScanner; extend it first.");
        }

        return j - i + 1;
    }

    // Blanks a string literal. In an interpolated string only the text is blanked: each hole's code is
    // kept, with its own comments and literals removed, so names declared in a hole are scanned.
    private static int AppendString(string s, int start, int prefixLength, StringBuilder output)
    {
        var holes = new List<(int Start, int End)>();
        int end = EndOfString(s, start, prefixLength, holes);
        int k = start;
        foreach ((int from, int to) in holes)
        {
            Blank(s, k, from, output);
            output.Append(RemoveNonCode(s[from..to], inHole: true));
            k = to;
        }

        return Blank(s, k, end, output);
    }

    // Returns the index after the literal's closing quote. For an interpolated string, adds each hole's
    // code (between its braces) to holes, if given.
    private static int EndOfString(string s, int start, int prefixLength, List<(int Start, int End)>? holes = null)
    {
        string prefix = s.Substring(start, prefixLength - 1);
        bool verbatim = prefix.Contains('@');
        bool interpolated = prefix.Contains('$');
        int i = start + prefixLength;
        while (i < s.Length)
        {
            char c = s[i];
            if (!verbatim && c == '\\')
            {
                i += 2;
                continue;
            }

            if (c == '"')
            {
                if (verbatim && Peek(s, i + 1) == '"')
                {
                    i += 2;
                    continue;
                }

                return i + 1;
            }

            if (interpolated && c == '{')
            {
                if (Peek(s, i + 1) == '{')
                {
                    i += 2;
                    continue;
                }

                int holeEnd = EndOfHole(s, i + 1);
                holes?.Add((i + 1, holeEnd - 1));
                i = holeEnd;
                continue;
            }

            if (!verbatim && c == '\n')
            {
                throw new FormatException("Newline inside a regular string literal.");
            }

            i++;
        }

        throw new FormatException("Unterminated string literal.");
    }

    // Skips an interpolation hole's code up to its closing brace, stepping over nested literals.
    private static int EndOfHole(string s, int i)
    {
        int depth = 0;
        while (i < s.Length)
        {
            char c = s[i];
            if (c == '\'')
            {
                i = EndOfCharLiteral(s, i);
                continue;
            }

            if (StringPrefixLength(s, i) is int prefix and > 0)
            {
                i = EndOfString(s, i, prefix);
                continue;
            }

            if (c == '{')
            {
                depth++;
            }
            else if (c == '}')
            {
                if (depth == 0)
                {
                    return i + 1;
                }

                depth--;
            }

            i++;
        }

        throw new FormatException("Unterminated interpolation hole.");
    }

    private static int EndOfCharLiteral(string s, int start)
    {
        int i = start + 1;
        if (Peek(s, i) == '\\')
        {
            i += 2;
        }
        else
        {
            i += 1;
        }

        while (i < s.Length && s[i] != '\'' && s[i] != '\n')
        {
            i++;
        }

        if (Peek(s, i) != '\'')
        {
            throw new FormatException("Unterminated character literal.");
        }

        return i + 1;
    }

    private static int Blank(string s, int from, int to, StringBuilder output)
    {
        for (int k = from; k < to; k++)
        {
            output.Append(s[k] == '\n' ? '\n' : ' ');
        }

        return to;
    }

    private static char Peek(string s, int i) => i < s.Length ? s[i] : '\0';

    // A character that can be part of an identifier (§6.4.3), so a digit after it is not a number.
    private static bool IsIdentifierChar(char c) => char.GetUnicodeCategory(c) is
        UnicodeCategory.UppercaseLetter or UnicodeCategory.LowercaseLetter or UnicodeCategory.TitlecaseLetter
        or UnicodeCategory.ModifierLetter or UnicodeCategory.OtherLetter or UnicodeCategory.LetterNumber
        or UnicodeCategory.DecimalDigitNumber or UnicodeCategory.ConnectorPunctuation
        or UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.Format;
}
