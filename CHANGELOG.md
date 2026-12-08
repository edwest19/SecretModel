<!-- Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-12-08, at the direction of Edwin West. AI-generated. -->

# Changelog

*Written by Claude (Anthropic model, Claude Opus 5.5) at the direction of Edwin West.*

Every release of SecretModel is a tagged commit with an entry here. Versions follow
[Semantic Versioning](https://semver.org/). A tag `vX.Y.Z-rc.N` is a pre-release of `X.Y.Z`, tried
by Edwin West first; `vX.Y.Z` is the release.

The version is in one place, `<Version>` in `Directory.Build.props`. Each entry's heading has the
form `## [X.Y.Z] - YYYY-MM-DD`, and everything under it, up to the next heading, is that version's
release notes. `.github/workflows/release.yml` refuses a tag `vX.Y.Z` or `vX.Y.Z-rc.N` unless
`Directory.Build.props` says `X.Y.Z` and this file has exactly one heading for it, and adds a
section of its own, "Built with", naming the .NET SDK that built the release and the .NET runtime
its zip carries (README "Releases").

**`0.1.0` is the first version meant as a release.** Its pre-release, `0.1.0-rc.1`, was published
on 2026-12-08 and checked on Edwin West's PC the same day (README "Releases"). The entry is dated
the day it was written; if `0.1.0` is published on a later day, the date is corrected then.

## [0.1.0] - 2026-12-08

The first release: **Home mode only.** The server runs on one Windows computer, on Kestrel, with
local folders, and takes each client's certificate from the TLS handshake (README §1, §3.1).

**Azure mode is not in this release.** It is unfinished and paused since 2026-11-27: SM-AUTH-004,
SM-AUTH-007 and SM-AUTH-011 are not met, and OPEN-5 (whether App Service overwrites a client's
`X-ARR-ClientCert` header) is open (README §13). A server set to `Azure` refuses to start. The
Azure Blob stores and journal source in the source code have run only against Azurite, never
against real Azure Storage.

The release is one zip for 64-bit Windows. It holds the server and the test certificate maker
(`SecretModel.TestCerts`), each carrying its own .NET runtime, so nothing else needs installing.
SecretModel's own `.exe` and `.dll` files in it are signed with Azure Artifact Signing as
`CN=Edwin West, O=Edwin West, L=Huntington, S=ny, C=US`.

What the Home-mode server does, as README v0.45 specifies it:

- Scores a transaction against its card's Hidden Markov Model over HTTPS with mutual TLS, letting
  in only allowlisted client certificates issued by the configured authority (§3.1, §3.2).
- Refuses any value that may carry a card number, and never logs or repeats one (§2).
- Trains each card's model from the journal files a client drops in its own folder, archiving each
  file and keeping an audit log, with no transaction content (§3.3, §8.2).
- Keeps each client's profiles, symbol histories and audit log apart from every other client's
  (§9.1, §9.3).
- Answers `/health` without a certificate and without any client, model or configuration data
  (SM-OPS-001).

What is not in this release:

- Azure mode, as above.
- A build for Linux. The server builds and its tests run on Linux (CI on ubuntu-latest), but this
  release is for 64-bit Windows only.
- The PowerShell harness, the scoring study and the other tools under `tools/`. They run from the
  source, as README §11.1 describes.
- Any outside security review (`SECURITY.md`).

It is for test and development with synthetic, tokenized data only, never real card data
(README §0).
