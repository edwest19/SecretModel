<!-- Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-12-07, at the direction of Edwin West, who chose to keep the review brief in the repository. Claude wrote the brief itself on 2026-12-01 (Task 12). AI-generated. -->

# The review brief

The independent review of the tests (README SM-VER-002, §12.1; [`review.md`](review.md)) is made by
fresh Claude agents, and each follows the brief below. Until 2026-12-07 the brief was kept only in
Claude's session notes. It is here so that a reader of `review.md` can see what the reviewers were
asked. `CoverageMatrixTests` doesn't read this file.

**Which reviews used it:** groups 1 to 5 used this brief without the `inspection` kind, which was
added after their review ("Changes after the review" in `review.md`). The sixth reviewer and groups 7
to 23 used it as it stands here. The session notes of 2026-12-02 to 2026-12-06 record it as unchanged.

## How a review is run

1. Copy the committed tree to `<review>/repo` without `.git` and `docs/verification` (and without
   `bin`, `obj`, `node_modules` and `TestResults`). Leaving out `docs/verification` keeps this file,
   the coverage matrix, the break records and the earlier reviews out of the reviewer's sight.
2. Write the group's test methods, one per line, to `<review>/lists/group-N.txt`.
3. Save the brief below, without the quote marks, as `<review>/brief.md`.
4. Start a fresh agent with: "Your full instructions are in `<review>/brief.md`. Read that file
   first and follow it exactly. You are group N: wherever the brief says N, use N. Your list is
   `<review>/lists/group-N.txt` and your output file is `<review>/out/group-N.md`. Use only the
   Read, Grep, Glob and Write tools, only on the paths the brief allows (Write only for your output
   file)."
5. Put the agent's rows in `review.md` in place of `not reviewed`. Read each of its findings against
   the code, and record under "How Claude checked the findings" how each was settled.

Two things to know:

- `<review>` is a folder outside the clone, and `<clone>` is the clone itself. The sessions so far
  used `/home/claude/review` and `/home/claude/secretmodel`. Since then the workspace's home folder
  has been `/home/user` or `/root`, so the paths are placeholders here. Nothing else in the brief has
  changed.
- In the sessions of 2026-12-06 and 2026-12-07, the reviewer agents had no Grep or Glob tool, so
  each was told which files to read. Bash is refused (`review.md`, "How it was done").

## The brief

> You are reviewing the automated tests of SecretModel, a C# (.NET 10) test-and-development
> fraud-detection server. Claude wrote the code and the tests in earlier sessions. You have not seen
> how or why the tests were written, and that is the point: your judgment must come from the code.
>
> **What you may read:** your copy of the repository, `<review>/repo` (`README.md` there is
> the specification; the source is in `src/` and `tools/`; the tests are in `tests/SecretModel.Tests/`;
> `GoldenVectors.cs`, `tools/golden`, `reference/python`, `docs/formats` and the README hold the
> sources of expected values), and your group's list, `<review>/lists/group-N.txt`. The copy
> leaves out the git history and `docs/verification`, so that you decide each test's kind without
> seeing anyone else's.
>
> **What you must not do:** open anything outside the copy and your own list and output file (in
> particular `<clone>` or other groups' files); change the copy, build, run tests or
> run git; use the network, web search, memory, project or agent tools. Read and decide.
>
> **For each test method in your list, decide:**
> 1. **Kind**, one or more, in this order:
>    - `behavior`: the test runs the code under test (in `src/` or `tools/`) and checks what it does:
>      its results, output, files, logs, answers or errors. Text the code produces when it runs is
>      behavior.
>    - `known answer`: the test also compares the code's results with fixed expected values from a
>      source independent of the code under test, and the source is named (in the test, a file it
>      cites, the README or `docs/formats`): golden vectors from `reference/python`, a published
>      reference, an independent exact or exhaustive computation, or bytes and examples documented
>      in the README or `docs/formats`. A test that only checks properties, or computes its
>      expectation with other parts of the same code, is `behavior` only.
>    - `source rule`: the test reads source code as text instead of running it.
>    - `inspection`: the test inspects records, build output or types (for example by reading
>      documents or data files, or by reflection) instead of running the code. Use it, not
>      `source rule`, for a test that reads no source code.
> 2. **Source text only:** `yes` if the test's only assertions check source code for the presence or
>    absence of a substring; otherwise `no`. "Source code" means the code files, not the README,
>    other documents or data files. SM-PRIV-006 is the README's one rule about source text; its test
>    may answer `no` only if it really splits identifiers into words. Check that.
> 3. **What it checks:** one line, in your own words. For `known answer`, say where the expected
>    values come from.
>
> If a kind is a close call, choose, and say why under "Other findings".
>
> **Other findings:** anything else wrong with a test in your list: a name that claims more than the
> test checks; an assertion that can't fail, or a test that would pass with the behavior removed;
> expected values produced by the code under test; a test that doesn't reach the code its name says
> it checks. Name the test and say what you saw, with file and line, or write "None."
>
> **Output:** exactly one file, `<review>/out/group-N.md`: a heading `# Group N`; the table
> `| Test | Kind | Source text only | What it checks |` with one row per listed method, in the list's
> order, each name exactly as listed in backticks, no `|` inside a cell; then `## Other findings`.
> Check the table against the list before finishing, then reply with the number of rows, the count of
> each kind, the number of `yes`, and the number of other findings.
