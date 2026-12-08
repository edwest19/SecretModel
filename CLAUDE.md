<!-- Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-25; updated 2026-12-01 (Task 12, SCORE-003-b), 2026-12-02 (PRIV-006-b), 2026-12-03 (PRIV-006-e) and 2026-12-08 (releases). AI-generated. -->

# CLAUDE.md: SecretModel repository rules

Read this at the start of every session. Edwin West's general instructions still apply. Where they
differ from this file, this file wins for this repository.

## What this repository is

- A per-card Hidden Markov Model fraud-detection **server** for test and development, written in
  C# by Claude. It is not a WinUI app: there is no MSIX and no window. A release is a signed,
  self-contained win-x64 zip of the Home-mode server and `SecretModel.TestCerts`, made only by
  `.github/workflows/release.yml` from a tag Edwin pushes, with his approval of the sign job
  (README "Releases"). The version is in `Directory.Build.props` and `CHANGELOG.md`.
- **README.md is the specification.** Requirement IDs (`SM-PRIV-001` and so on) are stable. Change
  the README in the same pull request as the behavior.
- Two run modes (README §1): **Home** (Kestrel, local folders), built and verified first, then
  **Azure** (App Service Linux, Blob Storage).

## Approved packages

Approved by Edwin on 2026-11-25. Anything else, and any version upgrade, needs Edwin's "yes" first.

| Package | Used by | Purpose |
|---|---|---|
| `MSTest` (version from the .NET 10 template) | Tests | Test framework |
| `Microsoft.AspNetCore.Mvc.Testing` | Tests | In-process API tests |
| `Azure.Storage.Blobs` **12.29.2** | Api | Azure-mode model store and journal source. Stay below 12.30.0, which adds Apache.Arrow (third-party), unless Edwin says otherwise. |
| Azurite **3.38.0** (npm, Microsoft) | Tests only | Local Blob Storage emulator; never a runtime dependency. Locked in `tools/azurite/package-lock.json`; always run with `--disableTelemetry`. |

`SecretModel.Core` takes **no** package dependencies. CI installs Node.js 22 with
`actions/setup-node` v7.1.0 (pinned to its commit) only to run Azurite.

## Layout

- `src/SecretModel.Core`: quantizer, token validation, HMM, scorer, the profile and
  history files, the `IModelStore` and `IHistoryStore` interfaces, the Home-mode `FileModelStore`
  and `FileHistoryStore`, the journal file reader, and Home-mode ingestion (`FolderJournalSource`,
  `JournalIngestor`, `FileAuditLog`). No ASP.NET, no Azure.
- `src/SecretModel.Client`: the client tokenizer (README §4), the only code that takes the vault secret.
  The server must never reference it (SM-OPS-003, `VaultSecretTests`).
- `src/SecretModel.Api`: ASP.NET Core host (the Home-mode server, README §3.1), certificate authentication, the Azure Blob model store,
  history store, audit log and journal source.
- `tests/SecretModel.Tests`: MSTest tests.
- `tools/SecretModel.Synthetic`: synthetic shoppers and anomalies (made-up data) for tests, the study and the harness.
- `tools/azurite`: the pinned Azurite emulator (`package.json`, `package-lock.json`) and `wait-for-port.mjs`, for the Blob store tests only.
- `tools/SecretModel.Harness`: the PowerShell harness, `Invoke-Harness.ps1`, and its .NET tool, which makes the synthetic data and sends it to the server (README §11.1); the tool writes journals only outside a git repository. Its tests need PowerShell 7 (and Windows PowerShell on Windows).
- `tools/SecretModel.TestCerts`: makes test certificates for the Home-mode server with .NET's own APIs (README §3.1); writes only outside a git repository.
- `tools/SecretModel.AzureCheck`: checks the Azure-mode stores and journal source against a real storage account, run by
  Edwin on his PC (`docs/azure/storage-setup.md`).
- `tools/SecretModel.ScoringStudy`: the measurement behind README §7.1; its output lives in `docs/studies/`.
- `docs/verification`: the coverage matrix, the independent review of the tests and the record of deliberate breaks (README §12.1), checked by `CoverageMatrixTests`.
- `publish-release.ps1`: makes the release folder (README "Releases"); `.github/workflows/release.yml` runs it.
- `tools/breaks`: `run_breaks.py`, which runs the deliberate breaks in a copy of the repository (`docs/verification/README.md`).
- `reference/python`: the Meta AI prototype. **Read-only.** Never edit it; its attribution stays.
  `PROVENANCE.md` there lists every file's hash.

## Privacy rules (never break these)

- No identifier in `src/`'s C# files, including a symbol in a `#define`, `#undef`, `#if` or `#elif`
  line, may name a PAN-bearing concept, singular or plural: `pan`, `card_number`, `cardholder`,
  `cvv`, `expiry` (SM-PRIV-006).
- Never log or echo a value that failed token validation (SM-PRIV-004, SM-PRIV-005).
- The tokenization vault secret never goes to the server (SM-OPS-003).
- Test data is synthetic only. Use published test PANs (such as `4111111111111111`) only as
  inputs to tests that check they are rejected or tokenized.

## Testing rules

- Every requirement gets at least one test that can fail (SM-VER-001 to SM-VER-005).
- A test is not counted until it has been seen failing with the behavior deliberately broken.
  Record how it was broken in the pull request.
- Keep `docs/verification/coverage-matrix.md` current in the same pull request: a test added,
  removed or recategorized, or a requirement added, fails `CoverageMatrixTests` until the matrix says
  so. Mark a requirement `Met` only after its tests have been seen failing.
- Add each new requirement's breaks to `docs/verification/breaks.json` and record them in
  `break-run.json` with `tools/breaks/run_breaks.py`, in the same pull request.
- A test added or changed goes into `docs/verification/review.md` as `not reviewed`, which puts
  SM-VER-002 back to `Not met` until a fresh agent reviews it. No test can see that a method changed,
  so mark a changed test's entry yourself.
- Never weaken, skip or delete a test to make it pass. Never change a known-answer test's expected
  values. Golden vectors come from `reference/python`, from published sources, or from an
  independent exhaustive computation in exact arithmetic (`tools/golden`), and are cited in the
  test file. Never from the C# being tested.
- Locked file formats live in `docs/formats/`, each with a byte-for-byte known-answer test.
- Report where each test ran: Claude's cloud Linux workspace, CI, or Edwin's PC.

## Never commit

`.pfx`, `.pem`, `.key` and `.cer` files; anything with a private key; `appsettings.*.local.json`;
connection strings; thumbprint allowlists for real deployments; Azurite data folders; generated
test journals larger than a small fixture.

## Code style

- C#, .NET 10, nullable enabled, warnings are errors (`Directory.Build.props`).
- The simplest design that works. Small pull requests, one task each.
- Each file Claude writes starts with a header naming Claude. JSON files are the exception
  (`global.json` can't hold a comment); `git log` records their author. In files generated by `dotnet new`
  templates, mark each line Claude changes with an `AI-generated (Claude):` comment.
- Commits end with the `Co-Authored-By: Claude` trailer.

## Commands for Edwin

Windows PowerShell, one line each, starting from `cd C:\Users\edwes\source\repos\SecretModel`.
