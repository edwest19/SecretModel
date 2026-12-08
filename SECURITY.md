<!-- Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-12-02, at the direction of Edwin West; known gaps updated 2026-12-03 (PRIV-006-e); CodeQL paragraph added 2026-12-07; releases and signing added 2026-12-08. AI-generated. -->

# Security policy

*Written by Claude (Anthropic model, Claude Opus 5.5) at the direction of Edwin West, for the
SecretModel project. Edwin West approves every merge.*

## Read this first

**This software was written by an AI.** Claude, an Anthropic model, writes the source, the tests
and the documentation, this file included. Edwin West decides what it does and approves every
merge. Each file Claude wrote says so in its header; JSON files, which can't hold a comment, are
recorded by `git log`. The Python prototype in
`reference/python` was written by Meta AI in consultation with Edwin and is kept unmodified; its
`PROVENANCE.md` says where it came from.

**It is maintained by one independent developer.** There is no company behind this, no security
team and no on-call rotation. Reports are read by one person, in his own time.

**It has never had an outside security review.** No audit, no penetration test, no third-party
assessment. The tests were reviewed by fresh Claude agents (`docs/verification/review.md`): that
is the same kind of model checking the tests, not a security review. Every security claim in this
repository rests on the specification (`README.md`), the tests, the coverage matrix
(`docs/verification/coverage-matrix.md`) and a reader checking them.

**Automated code scanning is on.** GitHub's CodeQL scans this repository with its default setup,
switched on by Edwin West on 2026-12-02. It covers the GitHub Actions workflows, C#,
JavaScript and TypeScript, and Python, and runs on pull requests and once a week. It is an
automated pattern check, not a review.

**It is for test and development, never for real card data.** SecretModel is a demonstration and
test service. It is built to receive tokenized, synthetic transactions only: the server never
receives, derives or stores a card number, a cardholder name or any other personal data
(README §0), and it refuses any value that may carry a card number (SM-PRIV-002). Production card
data and PCI DSS certification are outside its scope (README §0). Do not send it real card
data, to test it or for any other reason.

**Only Home mode runs.** The server runs in Home mode: Kestrel on one computer, local folders, and
a client certificate from the TLS handshake (README §1, §3.1). Azure mode is not built, and a
server set to `Azure` refuses to start (README §3.1). The Azure Blob stores and the Azure journal
source exist in `src/`, but they have been run only against Azurite, Microsoft's local emulator,
and never against real Azure Storage (README §8.3, §9.2; `docs/azure/storage-setup.md`).

**What it keeps is on disk, in plain JSON.** Profiles, symbol histories and audit logs are files
under `ModelFolder`, in the formats in `docs/formats/` (README §9.1, §9.3, §8.2). They hold only
what SM-PRIV-003 allows, never card data, but anyone with control of the computer running the
server can read or change them.

## Reporting a vulnerability

Use **GitHub private security advisories**: open the Security tab on this repository and choose
*Report a vulnerability*. The report stays private between you and the maintainer until there is
something to publish.

Please do not open a public issue for a security problem.

If private reporting is not visible on the Security tab, the setting has been switched off and
that is a bug in this repository's configuration. Open a public issue saying only that you have a
security report and no private channel, with no details of the finding itself.

**Never put a real card number in a report.** If a finding needs a card number to show, use a
published test number such as `4111111111111111`, as this repository's tests do. Do not include a
real card number, or anyone's personal data, in a report, an issue or a pull request.

### What to expect, stated honestly

**No response-time commitment is offered, because none could be kept.** One person maintains this
alongside everything else in his life. A reply may take days or considerably longer.

**Silence means nothing.** It is not a denial, not an assessment, not a decision that your report
is unimportant, and not an indication of intent of any kind. It most likely means the message has
not been read yet. If a report matters and you have heard nothing, send it again.

**You are not obliged to wait.** No embargo period is demanded, and no disclosure timeline is
imposed on you. Coordinated disclosure is appreciated and gives a fix a chance to exist first, but
this project is in no position to make demands of people doing it a favour.

## What is in scope

- The server and libraries under `src/`: `SecretModel.Core`, `SecretModel.Api` and
  `SecretModel.Client`.
- The tools under `tools/`, above all the test certificate maker (`SecretModel.TestCerts`) and the
  harness (`SecretModel.Harness`), which handle certificates, passwords and journals.
- The CI workflow, `.github/workflows/build.yml`, and the release workflow,
  `.github/workflows/release.yml`, with `publish-release.ps1`, which makes the folder a release is
  made from.
- A release's zip: a SecretModel file in it that is unsigned, signed under another name than the
  one below, or different from what the tagged source builds.
- **A gap between the specification and the code.** `README.md` is the specification, and every
  requirement in it has a stable ID. If the code does something the specification does not
  describe, or fails to do something a `MUST` requires, that is a defect in a project whose claim
  is that the two agree, and worth reporting even with no direct exploit. That includes a
  requirement marked `Met` in the coverage matrix whose tests would still pass with the behavior
  broken: a requirement counts as met only once its tests have been seen failing (README §12).

These are wanted most:

- **A card number getting past the server.** A value that may carry one accepted as a token,
  stored, logged at any level, or repeated in an answer (SM-PRIV-001 to SM-PRIV-005), or a journal
  file holding one ingested in part (SM-JRNL-005). The prototype accepted `tok_4111111111111111`
  as a token; anything of that kind is in scope.
- **One client reaching another's data.** Training, scoring, reading or listing a profile, history
  or audit log that belongs to another client, through the scoring endpoint, a journal folder, a
  link or a storage path (SM-AUTH-006, SM-STOR-001, SM-STOR-006, README §8.2).
- **A request let in without the right certificate, or as the wrong client.** A certificate off
  the allowlist, outside its validity, or not issued by the configured authority being accepted;
  the client taken from anything but the handshake certificate's CN; `X-ARR-ClientCert` being read
  in Home mode (SM-AUTH-001 to SM-AUTH-003, SM-AUTH-005, SM-AUTH-008, SM-AUTH-009).
- **`/health` giving away anything** about a client, a model or the configuration (SM-OPS-001).
- **A secret in the repository**, or the tokenization vault secret reaching the server under any
  configuration (SM-OPS-002, SM-OPS-003).

## What is out of scope

- **The prototype in `reference/python`.** It is kept unmodified as a reference and to produce
  test vectors (`tools/golden`); it is not part of the server. Its CI file never runs
  (`PROVENANCE.md` there). Its defects are known and listed in README §14; they are the reason
  the C# exists. A finding that also holds for the C# code is in scope.
- **Azure itself:** App Service, Blob Storage and its SFTP endpoint, and how a deployment sets them
  up. Whether App Service overwrites an `X-ARR-ClientCert` header sent by a client is an open
  question (README §13, OPEN-5), which SM-AUTH-011 is to test against a deployed App Service. The
  Azure-mode code under `src/` is in scope as code.
- **How journal files reach the server in Home mode.** The server reads a local folder. SFTP, for
  example through Windows OpenSSH Server, is optional and outside this repository (README §8).
  Keeping one client from making a hard link into another client's folder is left to how that
  server is set up (README §8.2).
- **Stated properties**, which are documented and deliberate:
  - The server checks no certificate revocation: the test authority publishes no revocation list,
    and the server makes no network calls (README §3.1).
  - A journal file rejected because it may hold a card number is moved to `quarantine/` unchanged.
    The server never reads it again, and it must be deleted by hand (README §8.2). `archive/` keeps
    each ingested file whole, quarantined lines included, as written.
  - A rejected client certificate is logged with the first 12 characters of its SHA-256
    thumbprint (README §3.1).
  - Published test card numbers, `4111111111111111` above all, appear in the tests and the harness
    as inputs that must be refused or tokenized. They are not real card data.
  - The Blob store tests connect to Azurite with `UseDevelopmentStorage=true`, the emulator's
    public development account. That is not a leaked key (README §9.2).
- **Running it with real card data or in production**, which it is not for (README §0), or outside
  the network it was built for: Home mode is built for Edwin's own network (README §1).

## Supported versions

**Releases are Home mode only, for 64-bit Windows.** They are published on this repository's
Releases page by the release workflow (README, "Releases"), only from a tag Edwin West pushes:
`vX.Y.Z-rc.N` for a pre-release, `vX.Y.Z` for a release. Azure mode is in no release (see "Known
gaps"). Until the first release is published, the Releases page is empty and the only way to run
SecretModel is to build it from source.

| Version | What it is | Reports about it |
| --- | --- | --- |
| `main` | The source as it stands. | Wanted, as described above, with no response-time commitment and no support promise. A fix, if one is made, comes as a change to `main`. |
| The latest release | The zip on the Releases page. | Wanted. A fix, if one is made, comes in a new release; an older release gets none. |

**A release carries its own .NET runtime.** Edwin West chose that on 2026-12-08: the zip runs on
a computer with no .NET installed. The runtime in it is the one it was built with, named in its
release notes under "Built with". Updating .NET on the computer does not change it: a .NET
security fix reaches a release only through a new SecretModel release.

**Built from source, it uses the .NET on your machine.** `global.json` asks for the .NET SDK
10.0.100 or any later .NET 10 SDK, and a build runs on the .NET 10 runtime installed where it
runs, which Microsoft's .NET updates keep current.

**Only signed files come from this project.** In a release, SecretModel's own `.exe` and `.dll`
files are signed with Azure Artifact Signing as
`CN=Edwin West, O=Edwin West, L=Huntington, S=ny, C=US`, with a timestamp; the .NET runtime and
the Azure Storage libraries keep Microsoft's signatures. A SecretModel binary that is unsigned, or
signed under any other name, does not come from this project, and you should not run it; the one
exception is a build you made yourself from source. README "Releases" gives the commands that
check a download's hash and signatures.

## Dependencies

- `SecretModel.Core` takes no packages. `SecretModel.Api` takes one, `Azure.Storage.Blobs`
  12.29.2, held below 12.30.0, which adds Apache.Arrow, a third-party package. Any other package,
  and any version change, needs Edwin West's approval (`CLAUDE.md`).
- Azurite 3.38.0 runs in the tests only, never at run time. It is pinned, with every one of its
  dependencies and their SHA-512 hashes, in `tools/azurite/package-lock.json`, installed with
  `npm ci --ignore-scripts` and started with `--disableTelemetry` (README §9.2).
- The CI workflow pins every action to a full commit SHA, checks out with
  `persist-credentials: false`, and runs with `contents: read` permission only.
- The release workflow pins every action to a full commit SHA too, and grants each job one
  permission: the build job reads the repository, the sign job may ask GitHub for a sign-in token
  (`id-token: write`) and runs only in the `release` environment, which waits for Edwin West's
  approval, and the release job may create the GitHub Release (`contents: write`). The sign job
  signs in to Azure by OpenID Connect; no password, key or client secret is stored. At run time
  Microsoft's signing action downloads Microsoft's signing tools, which are not shipped.

A report that SecretModel reaches a known vulnerability in one of these is in scope.

## Known gaps

These are already recorded in the repository. A report adding to one is welcome; a report of one
alone tells the maintainer nothing new.

- **Not met:** SM-AUTH-004, SM-AUTH-007 and SM-AUTH-011, which concern Azure mode, paused since
  2026-11-27. SM-PS-006 is met for Home mode only (`docs/verification/coverage-matrix.md`).
- **Fixed: the identifier scan behind SM-PRIV-006** missed a name used after a number and `..`
  in a range, names in `#define` and `#if` lines, and names written with Unicode escapes (found by
  the independent review, `docs/verification/review.md`, Group 8), and names with an invisible
  formatting character inside (found by Claude while fixing them). A search of `src/` found none
  of them in code. Edwin West chose to fix all four together; the scan finds them since README
  v0.34 (PR #36).
- **Not tested yet:** Home-mode store writers in separate processes (README §9.1); in Azure mode,
  listing order with a hierarchical namespace and SFTP access between clients (README §8.3); and
  two servers on different addresses sharing the same folders, which should not be done
  (README §3.3).
