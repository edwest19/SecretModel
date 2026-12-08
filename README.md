<!-- Written by Claude (Anthropic) for SecretModel. v0.1 drafted 2026-09-13; v0.2 to v0.47 by Claude Opus 5.5, 2026-11-25 to 2026-12-08. AI-generated. -->

# SecretModel

SecretModel is a test and development fraud-detection service. Each payment card is modeled as its
own Hidden Markov Model. A historical journal of tokenized test debit-card transactions arrives by
SFTP and trains the per-card models. Real-time scoring requests are evaluated against those models
over HTTPS with mutual TLS.

**This is AI-generated code.** Claude (Anthropic) writes the code, tests and documentation; Edwin
West decides what it does and approves every merge. It is for demonstration, testing and comparison,
not production, and it never handles real card or cardholder data.

**Status:** in progress. Implemented so far: the client tokenizer (§4), the quantizer (§5), token
validation and the identifier check (SM-PRIV-001, -002, -006), the HMM core (§6), the scorer
(§7), the profile file, the Home-mode and Azure Blob model stores (§9), the journal file reader
(§8.1), the Home-mode symbol history store (§9.3), Home-mode journal ingestion
with its audit log (§8.2), the Azure-mode journal source (§8.3), the Azure-mode history store
and audit log (§9.2), and the Home-mode server: its host and certificate login (§3.1), its scoring
endpoint (§3.2) and its ingestion loop (§3.3); and the PowerShell harness, its script and its .NET
tool (§11.1). A requirement counts as met only when its test has been seen passing *and* seen failing (§12).
The coverage matrix, [`docs/verification/coverage-matrix.md`](docs/verification/coverage-matrix.md), says which
requirements are met and which tests cover each one (§12.1).

**Releases:** Home mode only. Azure mode is unfinished and paused: SM-AUTH-004, SM-AUTH-007 and
SM-AUTH-011 are not met, and OPEN-5 is open (§13). The first pre-release, `0.1.0-rc.1`, was
published on 2026-12-08, signed, and checked on Edwin's PC; `0.1.0` is the first version meant as a
release. [`CHANGELOG.md`](CHANGELOG.md) says what it holds, and
[Releases](#releases) below says how a release is made, signed and checked.

**License:** MIT, in [`LICENSE`](LICENSE). Copyright (c) 2026 Edwin West. The code, tests and
documents were written by Claude (Anthropic) at Edwin's direction, as each file's header says. The
license covers the whole repository, `reference/python` included: Edwin's decision (2026-11-29) is
that Meta AI makes no ownership claim on the prototype it wrote in consultation with him. Those
files stay unmodified, with their original attribution.

**This README is the specification.** It changes in the same pull request as the behavior it
describes.

## Building

Requires the .NET 10 SDK.

```powershell
dotnet build SecretModel.slnx -c Release
```

CI (`.github/workflows/build.yml`) builds and tests every pull request and every push to `main` on
ubuntu-latest and windows-latest. A failing test or a compiler warning fails the run. The Blob store
tests also need Azurite, which CI starts (§9.2).

## Releases

A release is made by `.github/workflows/release.yml`, and only when Edwin West pushes a tag:
`vX.Y.Z-rc.N` for a pre-release he tries first, `vX.Y.Z` for the release. Its design is copied from
SecretPrinter's release workflow (`edwest19/SecretPrinter`). It refuses a tag whose `X.Y.Z` is not
`<Version>` in `Directory.Build.props`, or that has no `## [X.Y.Z] - YYYY-MM-DD` entry in
`CHANGELOG.md`, and it builds and runs every test on windows-latest, with Azurite, as CI does. A
failing test or a warning stops it before anything is signed.

**What a release is.** Home mode only (§1, §3.1). On the repository's Releases page, one zip,
`SecretModel-<version>-win-x64.zip`, and its SHA-256 in `SecretModel-<version>-win-x64.zip.sha256`.
The zip holds the folder `publish-release.ps1` makes: the server, `SecretModel.Api.exe`, and the
certificate maker, `SecretModel.TestCerts.exe`, for 64-bit Windows, with the .NET runtime beside
them ("self-contained", Edwin's choice), so the computer needs no .NET installed. The runtime is the
one the release was built with, named in its release notes under "Built with": a .NET security fix
reaches a release only through a new release. The harness and the other tools run from the source.
The notes are the version's `CHANGELOG.md` entry.

**Signing.** SecretModel's own `.exe` and `.dll` files are signed with Azure Artifact Signing (account
`edwest19`, certificate profile `CodeSigning-Apps`) as
`CN=Edwin West, O=Edwin West, L=Huntington, S=ny, C=US`, with a timestamp, in a job that waits for
Edwin's approval and signs in to Azure by OpenID Connect, with no stored secret. The other `.exe`
and `.dll` files, the .NET runtime and the Azure Storage libraries, keep Microsoft's own signatures.
Before publishing, the workflow checks that every `.exe` and `.dll` in the folder is validly signed,
that SecretModel's files are signed under that name, and that signing changed no other file. **A
SecretModel binary that is unsigned, or signed under any other name, is not an official release.**

**One-time setup**, done by Edwin West, as for SecretLetter and SecretKey. The repository uses
GitHub's immutable OIDC subject claims (Settings, Actions, OIDC, "Use immutable subject claim"), so
the sign-in token names the repository by its numeric IDs as well as its name, and the Azure app
registration `SecretModel-GitHubActions-Signing` trusts exactly this subject:

`repo:edwest19@5809459/SecretModel@1472163195:environment:release`

- **Azure:** that app registration, with no certificate and no secret, and one federated credential:
  issuer `https://token.actions.githubusercontent.com`, the subject above, and audience
  `api://AzureADTokenExchange`. It has the role **Artifact Signing Certificate Profile Signer** on
  the signing account `edwest19`.
- **GitHub:** the environment `release`, which requires Edwin as reviewer and accepts only tags
  beginning with `v`. It holds three secrets, `AZURE_CLIENT_ID` (the registration's application
  ID), `AZURE_TENANT_ID` and `AZURE_SUBSCRIPTION_ID`, which are identifiers, not passwords.

Renaming the repository, its owner or the `release` environment changes the subject, and the
federated credential must then be changed to match.

**Checking a download**, in Windows PowerShell, in the folder holding the two files. These two lines
print the same hash:

```powershell
(Get-FileHash .\SecretModel-0.1.0-win-x64.zip -Algorithm SHA256).Hash; (Get-Content .\SecretModel-0.1.0-win-x64.zip.sha256).Split(' ')[0]
```

After `Expand-Archive .\SecretModel-0.1.0-win-x64.zip -DestinationPath <folder>`, this prints
nothing when every program file is validly signed, then the name the server is signed as:

```powershell
Get-ChildItem <folder> -Recurse -Include *.exe,*.dll | Get-AuthenticodeSignature | Where-Object Status -ne 'Valid'; (Get-AuthenticodeSignature <folder>\SecretModel.Api.exe).SignerCertificate.Subject
```

**Running a release.** Everything in §3.1 holds, with the release's programs in place of
`dotnet run`: `<folder>\SecretModel.Api.exe` starts the server, with the same settings file and
environment variables (`appsettings.json` is read from the program's own folder), and
`<folder>\SecretModel.TestCerts.exe <certificate folder> [client id ...]` makes a certificate set.
**First run (2026-12-08).** The tag `v0.1.0-rc.1`, on `dbc3e24`, ran the workflow three times
(run 48109106555). The first two attempts stopped at "Sign in to Azure", signing nothing: the
`release` environment first had no secrets and no reviewer, then lacked `AZURE_TENANT_ID`. The third,
after Edwin's approval, signed SecretModel's 5 files; all 346 `.exe` and `.dll` files carried a valid
signature, SecretModel's under the name above, and no other file changed. It published the
pre-release: a 52,010,138-byte zip whose SHA-256 is
`CB040B24B20C115808D194B3B2C0F9D189F3BC82B29DC3588B4150FF810E0563`, built with .NET SDK 10.0.404
and carrying runtime 10.0.15. All 1153 tests passed in its build job.

**Run on Edwin's PC (2026-12-08)**, Windows PowerShell 5.1, with Claude's commands, from a folder
outside the repository:

- `gh release download v0.1.0-rc.1`; the zip's `Get-FileHash` matched its `.sha256`.
- After `Expand-Archive`, `Get-AuthenticodeSignature` found no `.exe` or `.dll` that was not
  `Valid`, and `SecretModel.Api.exe`'s signer was `CN=Edwin West, O=Edwin West, L=Huntington, S=ny,
  C=US`.
- `SecretModel.TestCerts.exe` made a certificate set; a settings file allowlisted `client-a`.
- `SecretModel.Api.exe` started ("SecretModel is running in Home mode on https://localhost:7443").
  With `curl.exe`, trusting the test authority for the call only: `/health` answered
  `{"status":"ok"}`, and `POST /v1/score` with no certificate answered 401
  `{"error":"certificate_required"}`.
- **Not checked from the release:** scoring with a client certificate, ingestion, and a computer
  with no .NET installed (Edwin's PC has the .NET SDK). The tests cover those from the source, and
  §3.4 records them run on the PC with `dotnet run`.

## Repository layout

| Path | What it holds |
|---|---|
| `LICENSE` | The MIT license, which covers the whole repository. |
| `CHANGELOG.md` | Each release's notes. |
| `publish-release.ps1` | Makes the folder a release is made from (see Releases). |
| `SECURITY.md` | The security policy: how to report a vulnerability, what is in scope, and the known gaps. |
| `src/SecretModel.Core` | Logic: quantizer, token validation, HMM, scoring, the profile and history files, the Home-mode model and history stores, the journal file reader, and Home-mode journal ingestion (folder source, ingestor, audit log). No ASP.NET or Azure dependencies. |
| `src/SecretModel.Client` | The client tokenizer (§4), the only code that takes the vault secret. The server doesn't reference it (SM-OPS-003). |
| `src/SecretModel.Api` | ASP.NET Core host: the Home-mode server and its client-certificate login (§3.1), and the Azure Blob model store, history store, audit log and journal source. |
| `tests/SecretModel.Tests` | MSTest tests, one or more per requirement. |
| `reference/python` | The Meta AI Python prototype, unmodified. See its `PROVENANCE.md`. |
| `docs/formats` | Locked file formats, each with a known-answer test. |
| `tools/golden` | Produces the tests' golden vectors: by running the Python reference, by exhaustive exact computation, or (the synthetic shoppers and the harness's data) by independent Python ports checked against published SplitMix64 outputs. |
| `tools/unicode` | Measures Python's lowercasing to produce `PythonLowercaseData.g.cs` (SM-TOK-008). |
| `tools/breaks` | Runs the deliberate breaks and records what each made fail (§12.1). |
| `tools/SecretModel.Synthetic` | Synthetic shoppers and injected anomalies, for tests, the study and the harness. |
| `tools/SecretModel.Harness` | The PowerShell harness: the script `Invoke-Harness.ps1` and its .NET tool, which makes the synthetic data and sends it to the server (§11.1). |
| `tools/SecretModel.TestCerts` | Makes test certificates for the Home-mode server with .NET's own APIs (§3.1). |
| `tools/SecretModel.AzureCheck` | Checks the Azure-mode stores and journal source against a real storage account (§8.3; `docs/azure/storage-setup.md`). |
| `tools/SecretModel.ScoringStudy` | The measurement behind §7.1. |
| `tools/azurite` | Azurite, Microsoft's Blob Storage emulator, pinned for the tests only (§9.2). |
| `docs/studies` | Full output of each measurement that decided a setting. |
| `docs/verification` | The coverage matrix: each requirement, its tests and whether it is met, the record of deliberate breaks, and the independent review of the tests with the brief its reviewers follow (§12.1). |

---

# Requirements Specification

**Version:** 0.47
**Date:** 2026-12-08
**Prior art:** Python prototype by Meta AI in consultation with edwest19, kept unmodified in
`reference/python`. This C# work is new and attributed to Claude.

## 0. Purpose and scope

SecretModel models each payment card as its own Hidden Markov Model. A historical journal of
tokenized test transactions trains the per-card models; real-time scoring requests are evaluated
against them over HTTPS with mutual TLS.

The server never receives, derives, or stores a PAN, a cardholder name, or any other PII. All
identifying values are tokenized client-side before transmission.

**Out of scope for v1:** production card data, PCI-DSS certification, real settlement systems,
model retraining scheduling, multi-region failover.

### 0.1 How to read this document

Every requirement has a stable ID. Every requirement must have at least one automated test that
can fail. A requirement with no failing-capable test is not satisfied, regardless of whether the
code appears to implement it. SM-VER-002 and SM-VER-004 are rules about the tests and CI
themselves; §12.1 says how each is verified.

**Explicit lesson from the prototype:** its CI asserted the string `"Raw PAN detected"` existed in
the source. The assertion passed while the code containing that string was unreachable. Substring
presence is not a test. See §12.

Keywords MUST / MUST NOT / SHOULD follow RFC 2119.

---

## 1. Platform and run modes

SecretModel runs in one of two modes, chosen by configuration. Everything outside §1, §3, §8 and
§9 is identical in both.

| Concern | Home mode (Edwin's network, built first) | Azure mode |
|---|---|---|
| Host | Kestrel on Windows or Linux | Azure App Service, **Linux** |
| TLS termination | Kestrel | App Service front end |
| Client certificate | From the TLS handshake | From the `X-ARR-ClientCert` header, base64 DER |
| Model storage | Local folder | Azure Blob Storage, container `models/` |
| Journal landing | Local folder | Blob Storage SFTP endpoint, container `journal/` |
| Secrets | Environment variables or a local config file excluded by `.gitignore` | App Settings or Key Vault |

Common to both:

| Concern | Decision |
|---|---|
| Runtime | .NET 10, ASP.NET Core |
| Test framework | MSTest |
| Test harness | Windows PowerShell 5.1 or PowerShell 7 (§11.1) |
| Repository | `edwest19/SecretModel` |

Linux App Service avoids the Windows/IIS failure where large request bodies fail when client
certificates are required. Azure mode uses a single storage account with hierarchical namespace
enabled for both `journal/` and `models/`. Its SFTP endpoint bills hourly while enabled.

---

## 2. Privacy and tokenization (SM-PRIV)

| ID | Requirement |
|---|---|
| SM-PRIV-001 | The server MUST reject any token that does not match `^tok_(cus\|card\|txn\|merch)_[0-9a-f]{24}$` as a whole value. A trailing newline is not allowed (in .NET, `$` would allow one, so the code uses `\z`). Prefix-only checking is insufficient. |
| SM-PRIV-002 | A value that fails SM-PRIV-001 MUST be treated as possibly carrying a card number when, ignoring every character that is not a letter or digit, it contains 13 or more consecutive decimal digits in any script. It is rejected like any malformed token and handled as personal data (SM-PRIV-004, SM-PRIV-005, SM-JRNL-005). **This closes the `tok_4111111111111111` bypass confirmed in the prototype**, and also catches `tok_card_4111…`, dots, slashes, no-break or zero-width spaces between digits, and full-width digits. |
| SM-PRIV-003 | The server MUST NOT persist any value other than: tokens, amount bins, observation symbols, sequence numbers (journal `seq`, at most 12 digits), timestamp buckets, country codes, merchant category codes, and derived model parameters; and, in the ingestion audit log (SM-JRNL-008), file names that follow §8.2, file SHA-256 hashes, times, counts, line numbers and reasons. |
| SM-PRIV-004 | Rejection responses MUST NOT echo the rejected value in the body, headers, or logs. |
| SM-PRIV-005 | No log statement at any level MAY emit a field that failed SM-PRIV-002. |
| SM-PRIV-006 | No identifier in the server source (`src/`) MAY name a PAN-bearing concept (`pan`, `card_number`, `cardholder`, `cvv`, `expiry`). Enforced by a test that splits identifiers into words (`cardNumber` → `card`, `number`) and fails on a forbidden word or its plural (`CardNumbers`, `PANs`). It reads names as the C# compiler does: a number ends where C# ends it, so the name in `a[1..pan]` or `1.Pan()` is scanned; a Unicode escape is decoded (`\u0070an` is `pan`); and a formatting character inside a name, such as a zero-width joiner, is ignored. The code inside an interpolated string's holes is scanned too, and so are the symbols in `#define`, `#undef`, `#if` and `#elif` lines; the string's own text and the text of other directives (`#region`, `#error`, `#pragma` and so on) are not. A raw substring search is not acceptable, because it matches `Span` and `expand`. |

**Tests:** parameterized negative tests over a set of malformed tokens, including raw PANs in
plain, spaced, hyphenated and `tok_`-prefixed form; a reflection/serialization test asserting the
persisted model type exposes no field outside the SM-PRIV-003 allowlist; a log-capture test.

---

## 3. Authentication and tenant isolation (SM-AUTH)

| ID | Requirement |
|---|---|
| SM-AUTH-001 | Every endpoint except `/health` MUST require a validated client certificate. |
| SM-AUTH-002 | Certificate validation MUST check, at minimum: SHA-256 thumbprint against a configured allowlist, issuer, `NotBefore`/`NotAfter`, and that the certificate parses as well-formed X.509. |
| SM-AUTH-003 | `client_id` MUST be derived from the validated certificate's subject CN, never from a request header, body field, or query parameter. |
| SM-AUTH-004 | In Azure mode, a request bearing an `X-ARR-ClientCert` for a certificate not on the allowlist MUST be rejected with 403. **The service MUST NOT rely on the platform stripping the header.** |
| SM-AUTH-005 | A request with no client certificate MUST be rejected with 401. |
| SM-AUTH-006 | **Tenant isolation.** Client A MUST NOT train, score, read, or enumerate any model belonging to client B, even when both present an identical `card_token`. |
| SM-AUTH-007 | App Service MUST be configured `clientCertEnabled=true`, `clientCertMode=Required`, with `clientCertExclusionPaths` covering only `/health`. |
| SM-AUTH-008 | In Home mode, Kestrel MUST ask for a client certificate during the TLS handshake and allow a connection without one, so `/health` works and other requests get 401. Only a certificate presented in the handshake counts, and it MUST pass SM-AUTH-002. |
| SM-AUTH-009 | In Home mode, the service MUST ignore `X-ARR-ClientCert` entirely. A request whose only certificate is in that header MUST be rejected exactly as if it carried no certificate. |
| SM-AUTH-010 | The run mode MUST come from configuration only, never from a request. An absent or unrecognized mode MUST start in Home mode, which never trusts the header. |
| SM-AUTH-011 | In Azure mode, a request that presents certificate X in the TLS handshake and an `X-ARR-ClientCert` header for a different, allowlisted certificate Y MUST be rejected or authenticated as X, never as Y. Verified against a deployed App Service. See OPEN-5. |

**Tests:** integration tests with real self-signed certificate pairs; a forged-header test that
sends a valid-looking public certificate with no proof of possession and asserts 403; a
cross-tenant test where two clients train the same card token and each sees only its own model; a
Home-mode test proving the header is ignored.

### 3.1 Home-mode server

The Home-mode server runs from a PowerShell window:

```powershell
dotnet run -c Release --project src/SecretModel.Api --no-launch-profile
```

`--no-launch-profile` keeps the template's launch profile from setting other addresses. The server
always runs as `Production`, so no page ever shows exception details.

**Settings**, in the `SecretModel` section:

| Setting | Meaning |
|---|---|
| `Mode` | `Home`. Absent or unrecognized also means Home (SM-AUTH-010). `Azure`, in any case, stops the server: Azure mode is not built yet. |
| `Url` | `https://localhost:7443` by default. An `https` address with no path, whose host is `localhost` or an IP address. `0.0.0.0` listens on every address of the computer. |
| `ServerCertificate` | Path of the server's `.pfx`. Its password comes from the environment variable `SECRETMODEL_CERT_PASSWORD`, never from a file. |
| `ClientCertificateAuthority` | Path of the `.cer` of the authority that issues the client certificates. |
| `AllowedClientThumbprints` | The SHA-256 thumbprints (64 hex characters, any case) of the client certificates let in. At least one. |
| `ModelFolder` | The folder of the card profiles, histories and audit logs (§9.1, §9.3, §8.2). It must already exist: the server never creates it, so a mistyped path stops the server instead of making every card cold-start. |
| `JournalFolder` | The journal root, with one folder per client (§8.2). It must already exist, and it and `ModelFolder` must be separate folders, neither inside the other: the model root holds a folder per client hash, which could pass for a client folder. |

The committed `appsettings.json` holds no secrets and no paths. The real values go in a JSON file
outside the repository, named by the environment variable `SECRETMODEL_SETTINGS`; environment
variables such as `SecretModel__Url` override both. Every setting is checked before the server
starts. A wrong one stops it with a message that names the setting and never shows the password.

**Tested as it runs here.** `ServerProcessTests` start the built server as its own process, with
`dotnet SecretModel.Api.dll`, a settings file named by `SECRETMODEL_SETTINGS`, the password in
`SECRETMODEL_CERT_PASSWORD`, and certificates from `TestCerts`, run as its own process too. They
check that a journal placed before the server starts is archived by the first ingestion run and its
cards score as the harness expects; that a restart (the process killed and started again on the
same folders) changes no answer, byte for byte (SM-STOR-005); the 401 without a certificate and
`/health`; and exit code 1 for a settings file that isn't there, an address in use, or the wrong
password, which is never shown. The difference from the window above: the test output folder's copy
of the server, not `dotnet run`, which would build again. Stopping with Ctrl+C is not tested.

**Certificates.** `tools/SecretModel.TestCerts` makes a test set with .NET's own APIs, no packages:

```powershell
dotnet run -c Release --project tools/SecretModel.TestCerts -- <folder> [client id ...]
```

Into a new or empty folder outside any git repository, it writes `ca.cer` (the test authority,
`CN=SecretModel Test CA`),
`server.pfx` (for `localhost`, `127.0.0.1`, `::1` and the computer's name), and `<client id>.pfx`
and `<client id>.cer` for each client (`client-a` and `client-b` if none are given), then prints
their SHA-256 thumbprints. RSA 2048 with SHA-256, valid for a year. The `.pfx` files use the
password in `SECRETMODEL_CERT_PASSWORD`. The authority's private key is not kept, so more
certificates means a new set. A client trusts the server by pinning its thumbprint, so the test
authority is never added to Windows' trusted roots.

**Login.** Kestrel asks for a client certificate during the TLS handshake, and the handshake
finishes with or without one, so the server answers with a status code instead of dropping the
connection. (Measured on .NET 10.0.15: with `AllowCertificate` and no validation callback, a
certificate that doesn't chain to a trusted root ends the connection.) Then, for every path except
`/health`:

1. No certificate from the handshake: 401 `{"error":"certificate_required"}` (SM-AUTH-005). The
   `X-ARR-ClientCert` header is never read (SM-AUTH-009).
2. The checks of SM-AUTH-002, in this order. The first that fails gives 403
   `{"error":"certificate_not_accepted"}`.
   - Its SHA-256 thumbprint is on the allowlist.
   - It chains to the configured authority, which is the only root trusted (not the computer's
     trusted roots), and it is not the authority itself. No revocation check, because the test
     authority publishes no revocation list, and no network calls.
   - The time now is within its `NotBefore` and `NotAfter`, both included, and within the
     authority's.
   - Its subject has exactly one CN, in a name of its own, and the CN is a client id (§8.2). That CN
     is the client id (SM-AUTH-003).

   *Well-formed X.509:* the TLS layer parses the certificate before any of these checks, and one
   that doesn't parse ends the handshake, so the server never sees it. There is no separate check,
   because it could not change any answer.
3. A certificate that fails is logged as one warning with the reason and the first 12 characters of
   its SHA-256 thumbprint, never its subject: a CN that breaks the rules may hold a card number.
   12 characters can't hold 13 digits in a row, so the log guard never withholds the line (about
   4.4% of full thumbprints would be withheld, by exact count). Approved by Edwin.

**Answers.** `GET /health` is 200 `{"status":"ok"}`, with or without a certificate (SM-OPS-001).
After login, an unknown path is 404 `{"error":"not_found"}` and a wrong method is 405
`{"error":"method_not_allowed"}`. Any exception is 500 `{"error":"internal"}`, with no detail. No
error answer repeats what the client sent (SM-PRIV-004), and there is no `Server` header. Every
answer with a body, errors included, has `Content-Type: application/json; charset=utf-8`.

**Logs** go to the console; `Microsoft.*` logs only warnings and errors. Every entry, at every
level, passes through a guard before it is written (SM-PRIV-005):

- an exception is written as its type name only, because its message can hold request data;
- an entry whose text then holds 13 or more digits in a row, by the rule of SM-PRIV-002, is written
  as `log entry withheld`;
- scopes are dropped, because ASP.NET Core's hold the request path.

The server writes no log entry for a request it answers, only for a refused certificate and for an
exception.

### 3.2 Scoring endpoint

`POST /v1/score` scores one transaction for the client named by the certificate (§3.1). Design
approved by Edwin on 2026-11-27.

**Request.** `Content-Type: application/json`, with no parameter or with `charset=utf-8` (any
case), and a body of at most 4,096 bytes: one JSON object with the seven properties of a journal
record except `seq` (`transaction_token`, `customer_token`, `card_token`, `amount_bin`,
`merchant_category`, `hour`, `is_online`), each once, in any order, by exactly the rules of
`docs/formats/journal-v1.md`. So `seq`, `client_id` or any other property is unknown. The body is
read by `JournalFile.ReadTransaction`, which applies the journal's checks in the journal's order.

**Answers,** checked in this order:

| Status | Body | When |
|---|---|---|
| 415 | `{"error":"unsupported_media_type"}` | Any other `Content-Type`, or none. |
| 413 | `{"error":"request_too_large"}` | The body is longer than 4,096 bytes, with or without a `Content-Length`. No more than 4,097 bytes are read. |
| 400 | `{"error":"invalid_request","reason":"PossibleCardNumber"}` | Anything in the body may hold a card number (SM-PRIV-002), checked before any other rule, as in a journal line (SM-PS-004). |
| 400 | `{"error":"invalid_request","reason":"…"}` | The first journal rule the body breaks, by its name in `docs/formats/journal-v1.md` (`BlankLine`, `NotJson`, `UnknownProperty`, `InvalidHour` and so on). An empty body is `BlankLine`. |
| 200 | The score, format `docs/formats/score-response-v1.md` | Otherwise. |

**Scoring.** The profile is the one stored for (this client, `customer_token`, `card_token`) in
`ModelFolder` (§9.1), read on every request (SM-STOR-003). The key always holds the client from the
certificate, so one client can never reach another's profile, even for the same tokens
(SM-AUTH-006): it gets a cold start, exactly as for a card it has never trained (SM-PS-004). The
transaction's symbol (§5) is scored by `FraudScorer` with the default options (§7), read-only
(SM-SCORE-015). Thresholds have no setting yet. A damaged profile file is 500.

**Answer format** (`docs/formats/score-response-v1.md`, locked with a known answer): nine
properties in a fixed order, `transaction_token`, `fraud_score`, `verdict`, `confidence`,
`anomaly_factors`, `window_log_likelihood`, `baseline_tail`, `expected_range` and `viterbi_path`.
At cold start, `window_log_likelihood`, `baseline_tail` and `expected_range` are `null` and
`viterbi_path` is `[]`. Numbers are written
as .NET writes a `double`, which can differ in text from Python (`1` and `5E-05` against `1.0` and
`5e-05`, measured), so clients compare numbers, not text. Every number is finite: `ScoreResponse`
refuses one that isn't. Approved by Edwin.

**Latency** (SM-SCORE-010): for a warm card with a 300-transaction history, over real TLS on one
connection, 200 timed requests after 20 to warm up. Measured in Claude's Linux workspace: median
1.49 ms, p95 2.01 ms. The test fails at a p95 of 200 ms or more.

**Tests:** `ReadTransactionTests`, `ScoreResponseTests` (the format's known answer),
`ServerScoreTests` (over real TLS) and `LogGuardTests`.

### 3.3 Ingestion in the server

The server runs journal ingestion (§8.2) itself, from `JournalFolder` into `ModelFolder`. Design
approved by Edwin on 2026-11-27.

- **When:** one run once the server has started, that is once it is listening on its address, then
  another each time 5 minutes have passed since the last run ended. Each run is waited for before the next wait begins, so only one run ever goes at
  a time (§8.2). The wait has no setting.
- **While it runs:** the server answers as usual. A card is scored with whatever profile is stored
  when its request arrives.
- **Log:** one line per file handled, naming the file and the client, with the outcome and the
  counts (`archived`, kept for the next run, rejected, or a bad name). A rejected file's line says
  to delete it by hand. A bad name is never logged. Nothing else is logged for a run with no files.
- **Errors:** a run that stops with an error (for example, a linked `archive/` folder) is logged as
  one error line, by the error's type only (§3.1), and the next run tries again.
- **Stopping:** Ctrl+C ends the wait at once, and ends a run at its next step. A run stopped part
  way through a file is finished by the next one, exactly as after a failed save (§8.2).
- **Two servers:** a second server on an address already in use prints one line (`The server could
  not start: …`), exits with code 1 and never touches the folders, because ingestion waits until the
  server is listening. Measured: before that wait was added, such a server ingested a file and then
  crashed. Two servers on *different* addresses sharing the same folders would both run ingestion;
  that is not tested, and shouldn't be done.

**Tests:** `IngestionLoopTests` and `ServerIngestionTests` (over real TLS).

### 3.4 Run on Edwin's PC (2026-11-28)

Edwin ran the Home-mode server from `main` at `8730ae5` on his Windows PC, in two Windows PowerShell
5.1 windows, following steps Claude gave one at a time. This is a record of one run, not an
automated test.

- **Tools on the PC:** .NET SDK 10.0.404, Windows PowerShell 5.1.19041.7844, and the `curl.exe`
  that comes with Windows (8.13.0, Schannel). No Visual Studio, Node.js or npm.
- **Set-up:**
  - `tools/SecretModel.TestCerts` made a certificate set in a folder outside the repository.
  - The settings file allowlisted `client-a` only; its thumbprint was taken from `client-a.cer` with
    `Get-FileHash`, since a `.cer` file's SHA-256 is the certificate's thumbprint.
  - The server started on `https://localhost:7443`.
- **The client:** Windows' curl can't load a `.pfx` file, only a certificate in a Windows store
  (curl's manual). So, with Edwin's yes, both client certificates were imported into
  `Cert:\CurrentUser\My` for the run and removed afterwards; none were left.
  - curl trusted the test authority for these calls only (`--cacert`, a PEM made with
    `certutil -encode`). Nothing went into Windows' trusted roots.
  - `--ssl-revoke-best-effort` ignored only the missing revocation list: the test authority
    publishes none.
- **Answers, all as expected:**

  | Request | Answer |
  |---|---|
  | `GET /health`, no certificate | 200 `{"status":"ok"}` |
  | `POST /v1/score`, no certificate | 401 `certificate_required` |
  | `client-a`, before any journal | 200, the cold start, byte for byte example C of `docs/formats/score-response-v1.md` |
  | `client-b`, not allowlisted | 403 `certificate_not_accepted` |
  | `client-a`, `card_token` `4111111111111111` | 400 `PossibleCardNumber` |

- **Ingestion and scoring:**
  - A 300-line journal for `client-a`'s card was built on the PC from `[Random]::new(7)`. Its
    SHA-256, `D9B7C814B0CCEF44E74E17640756BF0FF2281E65EFC5478FDBB3482F49C004EB`, matched the same
    file built in Claude's Linux workspace.
  - The server ingested it on its own schedule and archived it.
  - A usual purchase (grocery, noon, amount bin 3) got `LEGIT` with score 0.
  - An unusual one (ATM, 3 a.m., amount bin 7, online) got `FRAUD_SUSPECTED` with score 0.8 and
    all three anomaly factors.
  - **Both answers were identical, byte for byte, to the ones the same journal gave on Linux,**
    long decimals included. That is one journal on two systems, not a guarantee for every input.
- **Not checked:** the server window's own log lines on the PC (the 403 warning and the
  `archived` line) were not compared.

---

## 4. Client tokenizer (SM-TOK)

Runs client-side. The vault secret never leaves the client. The tokenizer is `ClientTokenizer` in
`src/SecretModel.Client`, a library the server doesn't reference, so the only code that takes the
secret is never deployed with the server (SM-OPS-003, verified by `VaultSecretTests`, which build
the server in Debug and in Release and allow its own assemblies only cryptography that takes no key).

| ID | Requirement |
|---|---|
| SM-TOK-001 | Tokens MUST be `tok_{domain}_{h}` where `h` is the first 24 hex characters of HMAC-SHA256(secret, `"{domain}:{value}"`). |
| SM-TOK-002 | Tokenization MUST be deterministic: same secret and same input yield the same token across processes and machines. |
| SM-TOK-003 | A different secret MUST yield a different token for the same input. |
| SM-TOK-004 | Domain separation MUST hold: `card`, `cus`, `merch` tokens of the identical input string MUST differ. |
| SM-TOK-005 | A vault secret shorter than 32 bytes MUST be rejected at construction. |
| SM-TOK-006 | PANs MUST be normalized (spaces and hyphens removed) before HMAC, so `4111 1111 1111 1111` and `4111-1111-1111-1111` produce the same token. |
| SM-TOK-007 | The C# tokenizer MUST produce byte-identical tokens to the Python reference in `reference/python` for a shared golden-vector file. |
| SM-TOK-008 | Merchant names (and category names, §5) MUST be lowercased exactly as Python 3.13's `str.lower()` does (Unicode 15.1), on every operating system. The C# uses data measured from Python (`tools/unicode/generate_python_lowercase.py`), not the OS's Unicode tables. Verified against Python's output for every code point, for the context-dependent final-sigma rule next to every code point, and for 400 random mixed strings. |

As in the reference, only card values are stripped of spaces and hyphens, only merchant names are
lowercased, and customer IDs are used exactly as given. The reference has no `txn` tokenizer
method, so none exists yet; one will be added, with its own requirement, when a task needs it.

---

## 5. Quantization (SM-QNT)

| ID | Requirement |
|---|---|
| SM-QNT-001 | `symbol = ((amount_bin * 8 + mcc_group) * 4 + time_bucket) * 2 + is_online`. |
| SM-QNT-002 | The mapping MUST be a bijection onto exactly 0–511 with zero collisions. *(Verified to hold in the Python reference.)* |
| SM-QNT-003 | Time buckets: hour ∈ [0,6) → 0, [6,12) → 1, [12,18) → 2, [18,24) → 3. Hours outside 0–23 MUST be rejected. *(The prototype accepted any hour: −1 became bucket 0 and 25 or 99 became bucket 3.)* |
| SM-QNT-004 | An unrecognized merchant category MUST map to group 7 (`other`), never throw. |
| SM-QNT-005 | `amount_bin` MUST be 0–7 inclusive; out-of-range input is rejected, not clamped silently. |
| SM-QNT-006 | The C# quantizer MUST produce identical symbols to the Python reference across a shared golden-vector file covering all 512 combinations. |
| SM-QNT-007 | The client MUST turn an amount in whole US cents into `amount_bin` by the fixed table below, the same for every client and card and never refitted. Each bin includes its lower limit. |
| SM-QNT-008 | A larger amount MUST never get a smaller bin. *(The prototype's fallback for fewer than 8 amounts put the largest amount, and anything above it, in bin 0, and an amount below the smallest in bin 7; its KMeans bin numbers were not ordered by size and changed when it was refitted. Measured 2026-11-29.)* |
| SM-QNT-009 | A negative amount MUST be rejected, not clamped. |

**Amount bins (resolves OPEN-7).** Approved by Edwin on 2026-11-29. The amount is in whole US cents
($42.17 is `4217`); there is no currency conversion. An amount on a limit goes to the higher bin, so
$5.00 is bin 1, as hour 6 is time bucket 1. Zero is bin 0, and there is no upper limit.

| Bin | Amount |
|---|---|
| 0 | $0.00 to $4.99 |
| 1 | $5.00 to $9.99 |
| 2 | $10.00 to $24.99 |
| 3 | $25.00 to $49.99 |
| 4 | $50.00 to $99.99 |
| 5 | $100.00 to $249.99 |
| 6 | $250.00 to $499.99 |
| 7 | $500.00 and up |

The limits are round numbers, each 2 or 2.5 times the one before, so every bin covers a similar
range in proportion. They are a judgment, not a measurement: there is no real data to measure
from. They fit the synthetic shoppers already in use (`tools/SecretModel.Synthetic`, §7.1), whose
habits use bins 0 to 5 (under $250) and whose takeover anomalies use bins 6 and 7.

The client runs `Quantizer.AmountBin(long amountCents)`. The server never receives an amount: a
scoring request and a journal line carry only `amount_bin` (§3.2, §8.1). The bin numbers mean
nothing to the server's arithmetic, which treats each bin as one of eight categories, but they let
synthetic data say "a larger purchase" and mean it.

---

## 6. HMM core (SM-HMM)

| ID | Requirement |
|---|---|
| SM-HMM-001 | The forward algorithm MUST use per-timestep scaling. Log-likelihood MUST match a hand-computed value for a 3-state / 3-symbol fixture to within 1e-9. |
| SM-HMM-002 | Baum-Welch log-likelihood MUST be monotonically non-decreasing across iterations on a fixed training set, allowing for rounding of at most 1e-9 × \|log-likelihood\| per iteration. A decrease beyond that indicates an implementation error and MUST fail the build. |
| SM-HMM-003 | Viterbi MUST return the known-optimal state path for a published textbook fixture. |
| SM-HMM-004 | Training MUST be deterministic given a fixed seed: two runs produce bit-identical parameters. Seeds go through SplitMix64, checked against its published reference outputs, not `System.Random`, whose seeded sequence .NET does not promise to keep. |
| SM-HMM-005 | Serialize → deserialize MUST preserve A, B, Pi exactly (bitwise for IEEE-754 doubles). The file format is locked in `docs/formats/hmm-model-v1.md`. |
| SM-HMM-006 | After every training iteration, rows of A, rows of B, and Pi MUST each sum to 1.0 within 1e-9. |
| SM-HMM-007 | A 10,000-symbol sequence MUST score without underflow, overflow, NaN, or infinity. |
| SM-HMM-008 | `n_states = 5`, `n_symbols = 512` by default, both configurable. |
| SM-HMM-009 | One Baum-Welch update MUST match, within 1e-12, the update computed exactly by enumerating every hidden-state path, over several sequences including a one-symbol sequence. *(The prototype skipped sequences shorter than 2.)* |
| SM-HMM-010 | Invalid input MUST be rejected: empty sequences, symbols outside 0 to `n_symbols − 1`, and parameter rows that are negative, not finite, or don't sum to 1 within 1e-9. A sequence the model can't produce MUST score −∞, never NaN, and can't be trained on. |
| SM-HMM-011 | The model file MUST follow `docs/formats/hmm-model-v1.md`: the writer produces the documented example byte for byte, and the reader rejects anything that deviates from the format. |
| SM-HMM-012 | The model MUST give each step's log-likelihood conditioned on everything observed before it (the forward algorithm's scaling factors, which sum to the sequence's log-likelihood) and the hidden-state distribution after a sequence. Continuing from that distribution MUST give the same steps as scoring the whole sequence. |

Training is plain maximum-likelihood Baum-Welch, which is what guarantees SM-HMM-002. A state that
expects no visits keeps its previous rows instead of dividing by zero. Smoothing is applied after
training, when a card's profile is built (SM-SCORE-013).

Known answers for SM-HMM-001, -003, -009 and -012 come from `tools/golden/generate_hmm_vectors.py`, which
enumerates every state path in exact fractions instead of running a forward-backward or Viterbi
algorithm, and from the worked example in Wikipedia's "Viterbi algorithm" article.

### 6.1 Sparsity (OPEN-2)

5 states × 512 symbols = 2,560 emission parameters per card, fit from a few hundred transactions.
This is badly underdetermined; the model will train without error and learn largely noise.
Candidate mitigations: stronger Dirichlet smoothing on B; a backoff prior toward a population-level
emission matrix; or a coarser alphabet (e.g. folding `is_online` into the MCC group, giving 256).
**Resolved by measurement (§7.1):** after training, each emission row is mixed with the product of
that state's per-feature distributions (SM-SCORE-013). Uniform smoothing did not help at all.

---

## 7. Scoring (SM-SCORE)

**This section replaces the prototype's scoring logic, which was measured to return `LEGIT` for all
512 possible symbols.** Root cause: a length-1 log-likelihood was z-scored against a distribution
of length-20 log-likelihoods, saturating the sigmoid.

| ID | Requirement |
|---|---|
| SM-SCORE-001 | Scoring MUST evaluate a window of the card's `W` most recent transactions, ending with the transaction under test. Its likelihood MUST be conditioned on the card's journal history before the window (forward filtering), not on the model's initial distribution π. `W` configurable; **default 1** (§7.1). |
| SM-SCORE-002 | Likelihood MUST be length-normalized (mean log-likelihood per symbol) so window length cannot bias the score. |
| SM-SCORE-003 | The baseline distribution MUST be built from windows of the same length `W` used at scoring time, conditioned the same way. Comparing unlike lengths MUST be impossible by construction, not by convention: the profile fixes `W`, and scoring builds its window from the profile alone, so a window length in the scoring settings is never used. |
| SM-SCORE-004 | **Discrimination.** With default options, over 20 synthetic shoppers (seeds 1–20; 300 journal transactions each, then 300 later habitual purchases and 100 each of random, takeover and subtle anomalies), the mean AUC of `fraud_score` MUST be ≥ 0.80. A sweep of all 512 symbols MUST produce more than one verdict class for every shopper. *This test would have failed the prototype.* |
| SM-SCORE-005 | Cold start (no trained model for the card) MUST return `REVIEW` with confidence ≤ 0.3 and anomaly factor `cold_start_no_history`, and a fraud score halfway between the two verdict thresholds of SM-SCORE-006 (0.5 with the defaults). |
| SM-SCORE-006 | Verdict thresholds: `fraud_score < 0.3` → `LEGIT`; `< 0.7` → `REVIEW`; otherwise `FRAUD_SUSPECTED`. Thresholds configurable. |
| SM-SCORE-007 | Scoring MUST be deterministic: identical input and identical model yield an identical score. |
| SM-SCORE-008 | `fraud_score` MUST lie in [0,1] and MUST never be NaN or infinity for any input accepted by §2 and §5, including a window the model gives probability zero. |
| SM-SCORE-009 | The response MUST include the Viterbi path over the scored window and the expected-likelihood range: the 5th and 95th percentiles (nearest rank) of the card's baseline. |
| SM-SCORE-010 | p95 scoring latency MUST be under 200 ms for a warm model. |
| SM-SCORE-011 | `fraud_score` = clamp(1 − p / α, 0, 1), where p = (1 + the number of baseline windows at most as likely as the scored window) / (n + 1) for n baseline windows, and α = 0.05 by default. A window more ordinary than the card's least-likely α share of its baseline scores 0. |
| SM-SCORE-012 | **Out-of-sample baseline.** The model MUST be trained on the oldest 1 − h of the card's journal (h = 0.33 by default), and the baseline built only from windows whose newest transaction is in the held-out part, so it measures how surprising unseen transactions were. |
| SM-SCORE-013 | **Emission smoothing (resolves OPEN-2).** After training, each emission row MUST be mixed, with weight λ = 0.3, with the product of that state's four per-feature distributions (amount bin, merchant group, time bucket, online), each floored with weight μ = 0.01 toward uniform. Uniform smoothing remains available. Holding data out requires λ > 0. |
| SM-SCORE-014 | `confidence` = max(0, 1 − 1 / ((n + 1)·α)): the highest `fraud_score` the profile can produce. It is 0 at cold start, so a profile too small to raise an alarm says so. |
| SM-SCORE-015 | Scoring is read-only: it MUST NOT change the profile. The window's earlier transactions come from the journal. |

### 7.1 How the defaults were chosen (OPEN-2, OPEN-3)

`tools/SecretModel.ScoringStudy` builds profiles for synthetic shoppers (`tools/SecretModel.Synthetic`),
scores later habitual purchases and injected anomalies, and reports AUC and how often each verdict
comes out. Each shopper is made from a seed: the same seed gives the same purchases, and another seed
different ones. Full output: `docs/studies/scoring-study.md`. History 300, 10 shoppers per row:

| Design | AUC | Normal REVIEW+ | Normal FRAUD | Anomaly REVIEW+ | Anomaly FRAUD |
|---|---|---|---|---|---|
| Windows conditioned on π (first design), W 5, uniform λ 0.01 | 0.678 | 9.6 % | 6.0 % | 28.9 % | 28.3 % |
| Conditioned on history, W 1, uniform λ 0.01, in-sample baseline | 0.894 | 24.1 % | 20.7 % | 93.6 % | 93.1 % |
| … feature backoff λ 0.3 μ 0.01, in-sample baseline | 0.921 | 22.4 % | 15.8 % | 93.0 % | 91.2 % |
| **… held-out baseline h 0.33 (the defaults)** | **0.891** | **2.6 %** | **0.9 %** | **77.9 %** | **70.9 %** |

What the measurements showed:

- **The first design was wrong.** Scoring each window from π, the initial-state distribution, made AUC
  collapse to about 0.54–0.68 as soon as any smoothing was used. Training on one long history fits π
  to its first transaction only. Conditioning each window on the history before it fixed this.
- **An in-sample baseline floods alerts.** Built from the training data itself, the baseline is
  optimistic, and 16–21 % of normal purchases came out FRAUD. Holding out the newest third brought
  that to 0.9 %, close to what α = 0.05 intends, at a small cost in AUC.
- **W = 1 is best (OPEN-3).** With a held-out baseline, longer windows dilute the new transaction's
  surprise with history the model has already seen. AUC by W: 0.891 (1), 0.878 (2), 0.842 (3),
  0.785 (5), 0.826 (10), 0.814 (20).
- **Uniform smoothing makes no difference; feature backoff helps (OPEN-2).** An unseen combination of
  habitual features (usual merchant, amount and time) stays plausible, while unusual features don't.
- **By anomaly kind** (defaults): random 0.921, takeover 0.996, subtle 0.758. A subtle anomaly is a
  habitual purchase with one feature changed and is sometimes still habitual, so it is the hardest.
- **History length limits what a card can say.** With these defaults a card needs at least 85 journal
  transactions before any score can reach `REVIEW`, and at least 200 before `FRAUD_SUSPECTED` is
  possible; `confidence` (SM-SCORE-014) is exactly that ceiling. AUC by history: 0.500 (30), 0.500 (60),
  0.811 (100), 0.891 (300), 0.938 (1,000).
- **Read-only scoring costs nothing here.** Scoring each purchase against its true predecessors
  instead of the journal's tail gave AUC 0.890 vs 0.891 (SM-SCORE-015).
- **Shoppers vary.** Across seeds 1–20 the mean AUC is 0.887; the weakest shopper scored 0.779.

These are synthetic shoppers, not real fraud. The numbers compare designs; they don't predict
performance on real cards.

---

## 8. Journal ingestion (SM-JRNL)

Written against an `IJournalSource` abstraction. **Home mode:** a local folder; files can be placed
there by any means (SFTP through Windows OpenSSH Server is optional and outside this repository).
**Azure mode:** the `journal/` container behind the storage account's SFTP endpoint.

| ID | Requirement |
|---|---|
| SM-JRNL-001 | Journal files are newline-delimited JSON, one tokenized transaction per line, UTF-8, in the locked format `secretmodel-journal` version 1 (`docs/formats/journal-v1.md`). |
| SM-JRNL-002 | A malformed record MUST be quarantined with its line number and reason; the remainder of the batch MUST continue processing. |
| SM-JRNL-003 | Ingestion MUST be idempotent. Reprocessing an already-processed file MUST NOT alter model state. |
| SM-JRNL-004 | Records MUST be grouped by `(client_id, customer_token, card_token)` and ordered by sequence before training. |
| SM-JRNL-005 | A file containing any value that fails SM-PRIV-002 MUST be rejected in full and quarantined. No partial ingestion of a PII-bearing file. |
| SM-JRNL-006 | Successfully processed files MUST move to an archive prefix. A partially failed file MUST remain in place for retry. |
| SM-JRNL-007 | A card with fewer than 10 transactions MUST NOT be trained; it remains cold-start. |
| SM-JRNL-008 | Ingestion MUST record a per-file audit entry: filename, record count, quarantine count, cards trained, timestamp. No transaction content. |

### 8.1 Journal file

- **Format:** `docs/formats/journal-v1.md`, approved by Edwin on 2026-11-26. Each line is one JSON
  object with exactly eight properties, in any order: `seq` (0 to 999,999,999,999), the
  transaction, customer and card tokens, `amount_bin`, `merchant_category` (one of the quantizer's
  eight names, exactly), `hour` and `is_online`. There is no `country_code`, because the model
  doesn't use it. A file names no client: the client comes from the folder the file is in, never
  from its contents (SM-AUTH-003).
- **Reader:** `SecretModel.Core.Journal.JournalFile`. It reads a whole file and returns either the
  valid records and the quarantined lines (line number and reason only, SM-JRNL-002), or a
  rejection of the whole file with the number of the first line that may carry a card number
  (SM-JRNL-005). It never returns anything else from a line. Strings follow JSON; .NET's parser
  turned out to accept a repeated property name, invalid UTF-8 inside a string and an escape such as
  `\ud800` (measured), so the reader checks for each of them itself.
- **Possible card number (SM-PRIV-002 applied to a file):** in a line that is valid JSON, each
  property name and each value is scanned on its own, with an array or object counted as one value
  and well-formed tokens exempt. In any other line the whole text is scanned, both as written and
  with JSON's escapes decoded, and nothing is exempt.
  So a malformed line that holds a well-formed token rejects the file if the token happens to have
  13 decimal digits in a row: for a random token that chance is 1.138%, and 3.375% for a line with
  three tokens (computed exactly, and matched by a simulation of 1,000,000 tokens: 1.150%).
- **Ingestion** (grouping, ordering, training, idempotency, archiving and the audit entry) is §8.2.

**Tests:** `JournalFileTests`, including the format's byte-for-byte known answer.

### 8.2 Home-mode ingestion

Folders, names and rules approved by Edwin on 2026-11-26 and 2026-11-27. `SecretModel.Core.Journal.JournalIngestor`
works against `IJournalSource`; in Home mode that is `FolderJournalSource`.

- **Folders:** each client has its own journal folder, `{journal root}/{client id}/`, and places its
  files there by any means. The server adds `archive/` and `quarantine/` inside it when it first
  needs them. The histories, the profiles and the audit log stay under the model root (§9), which
  only the server uses.
- **Client id:** the folder's name, 1 to 64 ASCII letters, digits, `.`, `_` or `-`, starting with a
  letter or digit, with no run of 13 digits (SM-PRIV-002). Task 9 will hold certificate CNs to the
  same rule (SM-AUTH-003). A folder with any other name is not a client, and its files are left alone.
- **Which files:** only files directly in a client folder whose names end in exactly `.jsonl`. A
  client uploads under another name and renames the file when it is complete. A symbolic link is
  never read, even one named `*.jsonl`, because it could point at another client's file
  (SM-AUTH-006); it is left where it is.
- **File name:** 1 to 100 characters by the client-id rule, then `.jsonl`, with no run of 13 digits
  (SM-PRIV-002, which ignores the dots, dashes and underscores between digits). A file with any other
  name moves to `quarantine/`, unread, renamed as its SHA-256 followed by `.jsonl`, and the audit log
  records no name.
- **Order:** one run handles every waiting file once, by client folder and then by file name
  (ordinal). Only one run may go at a time: the ingestor takes no lock of its own, so the server that
  runs it (Task 9) must not start a run while another is going.
- **Rejected file** (SM-JRNL-005): it moves to `quarantine/` unchanged and nothing from it is used.
  **It then holds what may be a card number.** The server never reads it again; it must be deleted by
  hand.
- **Grouping and order** (SM-JRNL-004): a file's records are grouped by (client, customer token, card
  token) and merged with each card's stored history (§9.3) in `seq` order.
- **Idempotency** (SM-JRNL-003): a `seq` the card already has, with the same symbol, counts once, so a
  file sent again changes nothing. The same `seq` with a different symbol quarantines those lines as
  `SeqConflict`, and what is stored stays. When lines of one file give a new `seq` different symbols,
  all of them are `SeqConflict`, because nothing says which one is right.
- **Training** (SM-JRNL-007): a card with at least 14 transactions in its history (the least the
  default options can build a profile from, `CardProfile.MinimumHistoryFor`) is retrained on its whole
  history, oldest `seq` first, and its profile replaced. With fewer, its history is kept and it stays
  cold-start (SM-SCORE-005), so a card with fewer than 10 is never trained.
- **Archive and retry** (SM-JRNL-006): when every card was saved, the file moves to `archive/`
  unchanged. The archive keeps the whole file, quarantined lines included, so whatever a client puts
  in a line that breaks the format (an unknown property, say) is kept there as written. When a card could not be saved (a damaged stored file, a lost write race, a disk error),
  the file stays where it is and the next run reads it again. What was saved the first time is then
  already stored and is skipped, and a history saved without its profile gets its profile built,
  because the profile's transaction count differs from the history's.
- **Names already taken:** if `archive/` or `quarantine/` already holds a name, the file gets the
  lowest free number before `.jsonl` (`day1.1.jsonl`, `day1.2.jsonl`, …). Nothing is overwritten.
- **Linked folders** (SM-AUTH-006): if a client's `archive/` or `quarantine/` is a link, which could
  point at another client's folder, nothing is moved into it. The run stops with an error that names
  no file, and the file stays where it is. Hard links cannot be told from ordinary files this way;
  keeping clients from making them is left to how the SFTP server is set up.
- **Audit log** (SM-JRNL-008): `{model root}/{client hash}/audit.jsonl`, in the locked format
  `secretmodel-audit` version 1 (`docs/formats/audit-v1.md`). One line is added for every file a run
  handles, a file kept for retry included: the time, the file's name and SHA-256, the outcome
  (`archived`, `retry`, `rejected` or `bad_name`), and the counts of records, new transactions and
  cards trained or failed, with each quarantined line's number and reason. Never transaction content.
  In Azure mode the same bytes are kept in a blob (§9.2).
- **Azure mode:** the same rules, with the journal source of §8.3.
- **In the server:** at startup and every 5 minutes (§3.3).

**Tests:** `JournalIngestorTests`, `FolderJournalSourceTests`, `JournalNamesTests`, `AuditFileTests`
(including the audit format's byte-for-byte known answer) and `FileAuditLogTests`.

### 8.3 Azure-mode journal source

Design approved by Edwin on 2026-11-27. `SecretModel.Api.Storage.BlobJournalSource`, used by the
same ingestor with the same rules as §8.2. **Not yet tried on real Azure** (Task 8c step 6).

- **Container:** `journal`, in the storage account with the hierarchical namespace and the SFTP
  endpoint (§1), created by the deployment; the server never creates a container.
- **Clients kept apart:** each client has its own folder, `journal/{client id}/`, owned by that
  client's SFTP local user, which has no container permissions and is authorized by ACLs only. A
  client then sees and writes only its own folder: with container permissions it could reach the
  whole container. The deployment sets this up (Task 8c step 6 has the steps).
- **Which files:** each folder at the top of the container is a client's (§8.2 decides whether its
  name is a client id). In it, only blobs directly inside whose names end in exactly `.jsonl`.
  With a hierarchical namespace a directory is listed as a zero-length blob marked with the
  metadata `hdi_isfolder`; such an entry is never read. Files are handled in name order (ordinal):
  a hierarchical namespace lists in depth-first order, so the source sorts them itself.
- **Versions:** each listed file carries its ETag, and reading gets exactly that version. A file
  changed or removed after it was listed is not read: the run stops with an error that names no
  file, and the file is read again on the next run.
- **Moving:** Blob Storage has no rename without a further package. The version that was read is
  written into `archive/` or `quarantine/` only if the name is free (`If-None-Match: *`; otherwise
  the lowest free number, as in §8.2), and the original is then deleted only if it is unchanged
  (`If-Match`). If the client replaced or removed it in between, the copy of what was read stays,
  and a replacement is read on the next run. Nothing is overwritten.
- **Links:** the SFTP endpoint doesn't support symbolic links, so §8.2's link rules have nothing to
  act on in Azure mode.

**Setup and the real-Azure check:** `docs/azure/storage-setup.md`, with
`tools/SecretModel.AzureCheck`. **Not run:** paused by Edwin on 2026-11-27 because of the cost; the
server runs on his PC in Home mode first.

**Tests:** `BlobJournalSourceTests`, against Azurite (§9.2), including four runs of the ingestor
with this source and the Azure-mode stores. Azurite has no hierarchical namespace: directory
entries are imitated there with the metadata, and listing order and SFTP access between clients
are not tested yet.

---

## 9. Persistence (SM-STOR)

Written against an `IModelStore` abstraction (`SecretModel.Core.Storage`). Each card has one
**profile**: its trained model together with its likelihood history, the baseline (SM-SCORE-012).
**Home mode:** a local folder (§9.1). **Azure mode:** Blob Storage (§9.2). Each card also has a
**symbol history**, every transaction ingested for it, kept so it can be retrained (§9.3, behind
`IHistoryStore`).

| ID | Requirement |
|---|---|
| SM-STOR-001 | Models MUST persist at a path derived solely from a `client_id` hash plus card and customer tokens. No PII in the path. |
| SM-STOR-002 | Concurrent writers MUST use optimistic concurrency (Blob ETags in Azure mode; an equivalent version check in Home mode). A losing writer MUST retry or fail loudly; it MUST NOT silently overwrite. |
| SM-STOR-003 | Likelihood history MUST persist alongside the model. **In-process state is prohibited** — the prototype's `history_db` dict is lost on restart and diverges across instances. |
| SM-STOR-004 | In Azure mode, two App Service instances scoring the same transaction MUST return identical results. |
| SM-STOR-005 | A service restart MUST NOT change any score. |
| SM-STOR-006 | `client_id` MUST be part of every storage key so SM-AUTH-006 holds at the storage layer, not just in application logic. |
| SM-STOR-007 | A profile MUST be stored as one file in the locked format `secretmodel-profile` version 1 (`docs/formats/profile-v1.md`), which holds only observation symbols and derived model parameters, counting among those the window length and the number of transactions the profile was built from (SM-PRIV-003). A reader MUST reject a file that does not follow the format exactly. A damaged file MUST be reported, never treated as missing. |
| SM-STOR-008 | A card's symbol history MUST be stored next to its profile, at a path derived like the profile's (SM-STOR-001, SM-STOR-006), as one file in the locked format `secretmodel-history` version 1 (`docs/formats/history-v1.md`), which holds only sequence numbers and observation symbols (SM-PRIV-003). Writes MUST follow SM-STOR-002. A reader MUST reject a file that does not follow the format exactly. A damaged file MUST be reported, never treated as missing. |

### 9.1 Home-mode store

- **Path:** `{root}/{client hash}/{customer token}/{card token}.profile.json`. The client hash is the
  SHA-256 of the `client_id`'s UTF-8 bytes, as 64 lowercase hex characters. Both tokens must pass
  SM-PRIV-001 and be of the right kind (`tok_cus_`, `tok_card_`), so a path can't leave its folder,
  and a rejected token is never repeated in an error.
- **No profile:** no file means no profile, and the card is scored as a cold start (SM-SCORE-005). A
  file that can't be read is reported, never taken for no profile (SM-STOR-007).
- **Version:** the SHA-256 of the file's bytes, as lowercase hex. A write names the version it read,
  or none to create, and fails with a conflict when the stored version differs (SM-STOR-002).
  Because the version comes from the content, a file put back byte for byte counts as unchanged.
- **Writing:** a write holds an exclusive lock on `{profile}.lock`, an empty file that stays next to
  the profile. It writes `.{random}.tmp` in the same folder and renames it over the profile, so a
  reader sees the old profile or the new one, never part of one. Windows refuses that rename while a
  reader has the profile open (measured in CI), so on Windows the writer tries again every few
  milliseconds, still holding the lock, and fails loudly after 10 seconds. A failed or interrupted
  write can leave a `.tmp` file behind; it is never read.
- **No cache** (SM-STOR-003): every read opens the file.

**Tests:** `CardProfileFileTests`, `ProfileKeyTests` and `FileModelStoreTests`. The concurrency
tests use several store objects in one process. Writers in separate processes rely on the same
operating-system lock, but that is not tested yet. Azure mode is tested in §9.2.

### 9.2 Azure-mode store

- **Blob name:** the same path as §9.1, `{client hash}/{customer token}/{card token}.profile.json`,
  stored as a block blob with content type `application/json` in one container. The deployment
  creates the container; the server never creates or deletes one. Only a missing blob means no
  profile: a missing container is an error, never "no profile".
- **Version:** the blob's ETag. A create sends `If-None-Match: *`, and a replace sends `If-Match`
  with the version that was read. Blob Storage itself refuses a write that lost a race: 409 when a
  profile already exists, 412 when it was changed or removed (measured on Azurite). The store reports
  either as a conflict (SM-STOR-002). Because Blob Storage does the check, it holds across any number
  of App Service instances (SM-STOR-004).
- **No cache** (SM-STOR-003): every read downloads the blob.
- **Package:** `Azure.Storage.Blobs` 12.29.2. Version 12.30.0 and later depend on Apache.Arrow, a
  third-party package.

**Tests:** `BlobModelStoreTests`, run against **Azurite** 3.38.0, Microsoft's local Blob Storage
emulator. It is pinned with all 369 of its dependencies, each with a SHA-512 hash, in
`tools/azurite/package-lock.json`. Each separate store object stands in for a server instance. CI
installs Azurite with `npm ci --ignore-scripts` and starts it with `--disableTelemetry`; without that
flag, Azurite sends usage data to Microsoft. The tests connect with `UseDevelopmentStorage=true`, the
emulator's public development account, so no key is stored anywhere. If Azurite isn't running, every
Blob store test fails and says how to start it; none is skipped. To run these tests yourself, start
Azurite as the workflow's "Start Azurite" step does, which needs Node.js 22 or newer. Microsoft also
documents Docker, the VS Code extension, and the copy that ships with Visual Studio 2022; none of
those has been tried here. Real Azure Blob Storage is not tested yet.

**History and audit log** (design approved by Edwin on 2026-11-27):
- **History:** one block blob per card, `{client hash}/{customer token}/{card token}.history.json`,
  next to the card's profile in the same container, in the locked format of §9.3
  (`docs/formats/history-v1.md`). Versions, conditional writes and conflicts are exactly as for
  profiles above.
- **Audit log** (SM-JRNL-008): one block blob per client, `{client hash}/audit.jsonl`, in the same
  container, holding exactly the bytes the Home-mode log would (`docs/formats/audit-v1.md`), with
  content type `application/x-ndjson`. Adding a line reads the blob, adds the line and writes it back
  only if the blob is unchanged since the read (`If-Match` its ETag; `If-None-Match: *` for a
  client's first line). An append that lost a race fails loudly with a conflict and drops no other
  writer's line. Only one ingestion run may go at a time (§8.2), so a conflict means something else
  wrote to the log.

**Tests:** `BlobHistoryStoreTests` and `BlobAuditLogTests`, against Azurite as above.
`BlobAuditLogTests` also ingests the same journal into the Home-mode stores and into the Azure-mode
stores and checks that every stored byte is the same.

### 9.3 Symbol history (Home mode)

- **What:** every transaction ingested for a card, as its journal `seq` and its observation symbol,
  in ascending `seq` order (`docs/formats/history-v1.md`, approved by Edwin on 2026-11-26). A profile
  keeps only what scoring needs, so this is what lets a card be retrained on its full history when a
  later journal file brings more transactions. A card with too short a history to train still has
  one, and stays cold-start.
- **Path:** next to the profile, `{root}/{client hash}/{customer token}/{card token}.history.json`,
  under the same root as the profiles, with the same key rules (§9.1).
- **Version, locking and writing:** exactly as for profiles (§9.1), with its own
  `{history}.lock` file. Both stores share one implementation (`VersionedFile`).
- **No cache** (SM-STOR-003): every read opens the file.
- **Azure mode:** §9.2.

**Tests:** `CardHistoryFileTests` (including the format's byte-for-byte known answer) and
`FileHistoryStoreTests`.

---

## 10. Operations (SM-OPS)

| ID | Requirement |
|---|---|
| SM-OPS-001 | `/health` MUST be unauthenticated and MUST return no tenant, model, or configuration data. |
| SM-OPS-002 | No secret, connection string, thumbprint, private key or certificate file may appear in source or in the repository. Secrets come from App Settings or Key Vault (Azure mode) or environment variables or a git-ignored local file (Home mode). |
| SM-OPS-003 | The vault secret used for tokenization MUST NOT be deployed to the server under any configuration. |

---

## 11. PowerShell test harness (SM-PS)

| ID | Requirement |
|---|---|
| SM-PS-001 | Generate a synthetic tokenized journal for N cards with configurable habitual patterns, and a set of purchases to score with injected anomalies. *(Anomalies go only into the purchases to score: in the journal, the model would learn them as habitual. Reworded with Edwin's approval, 2026-11-29.)* |
| SM-PS-002 | Place the journal in the landing zone and wait for ingestion to complete. |
| SM-PS-003 | Score a set of transactions using a client certificate and assert expected verdicts. |
| SM-PS-004 | Negative suite: no cert → 401; unlisted cert → 403; forged `X-ARR-ClientCert` → 403 (Azure) or 401 (Home); raw PAN → 400; `tok_`-prefixed PAN → 400; a cross-tenant card token gets cold-start `REVIEW` (200), the same answer as a card this client has never trained, never the other client's model. |
| SM-PS-005 | Emit a pass/fail summary and exit non-zero on any failed assertion, so CI can consume it. |
| SM-PS-006 | Scripts MUST be runnable against a Home-mode instance as well as a deployed App Service. |

### 11.1 The harness

Design approved by Edwin on 2026-11-29. The harness has two parts in `tools/SecretModel.Harness`:
the script `Invoke-Harness.ps1`, and a .NET tool beside it that makes the synthetic data and talks to
the server. The script runs on Windows PowerShell 5.1 and on PowerShell 7, so Edwin's PC needs
nothing installed.

**Running it** (SM-PS-002 to -005), from the repository's folder:

```
.\tools\SecretModel.Harness\Invoke-Harness.ps1 -ServerUrl https://localhost:7443 -ClientPfx <client .pfx> -OtherClientPfx <other client .pfx> -ServerThumbprint <server SHA-256> -JournalFolder <journal folder>\<client id>
```

- The client's `.pfx` password comes from `SECRETMODEL_CERT_PASSWORD`, the variable `TestCerts` and
  the server use (§3.1). It is never a parameter.
- `-OtherClientPfx` is a second client's `.pfx` (added 2026-11-30, required), with the same password.
  It must be on the server's allowlist too: the negative suite checks that it can't reach the first
  client's card (SM-PS-004). `TestCerts` makes `client-a` and `client-b`.
- `-ServerThumbprint` is the server certificate's SHA-256 thumbprint, as `TestCerts` prints it. The
  harness accepts only that certificate; the test authority is never trusted.
- `-JournalFolder` is the client's own folder in the server's journal folder (§3.3).
- Optional: `-Cards 20`, `-Seed 1` and `-History 300` (the journal, below), `-WaitSeconds 420`, and
  `-ToolDll`, a tool already built (the tests use it; otherwise the script builds the tool from its
  own folder with `dotnet build`).
- Every setting is checked before anything is touched, and what was typed is never repeated.

**What it does:**

1. **The journal:** the tool's `journal` command (below) writes it into a new temporary folder,
   which is deleted at the end.
2. **Placing it and waiting** (SM-PS-002): the journal is copied in as `<name>.part`, a name the
   server ignores, then renamed (§8.2). Every 5 seconds the script looks for it:
   - a new copy with the same name stem and SHA-256 in `archive/` (the server adds a number to a
     taken name, so reruns work): the check passes;
   - a new copy in `quarantine/`: it fails;
   - still waiting after `-WaitSeconds`: it fails. The server's runs are 5 minutes apart (§3.3),
     hence the default of 7 minutes.

   A file of that name already waiting in the folder means the harness can't run.
3. **Scoring** (SM-PS-003): the tool's `score` command sends each purchase to score as its own
   `POST /v1/score`, presenting the client's certificate and accepting only the pinned server
   certificate. It reads each answer against the locked format
   (`docs/formats/score-response-v1.md`) and prints the counts in the locked format of
   `docs/formats/harness-counts-v1.md`. If the server can't be reached, or its certificate isn't the
   pinned one, nothing is counted and the harness can't run.
4. **The negative suite** (SM-PS-004, added 2026-11-30): the tool's `negative` command sends six
   requests, each over its own connection, and prints what came back in the locked format of
   `docs/formats/harness-negative-v1.md`. The body is the first purchase to score, a habitual one on
   the journal's first card, except where it says otherwise:
   - with no client certificate;
   - with a self-signed certificate on no allowlist, which the tool makes for the run (no file is
     written);
   - with no certificate in the handshake and the client's own certificate in an `X-ARR-ClientCert`
     header;
   - with the client's certificate and the published test card number `4111111111111111` as the card
     token, and again as `tok_4111111111111111`;
   - with the other client's certificate, for the client's card.

   A request that gets no HTTP answer, such as a server that closes the connection during the TLS
   handshake, is reported as such. If the server can't be reached at all, nothing is reported and
   the harness can't run.
5. **The checks**, which have no settings, like the server's thresholds:

   | Check | Passes when |
   |---|---|
   | Journal ingested | The journal was archived within `-WaitSeconds`. |
   | Answers | Every answer was `200` in the locked format. |
   | Habitual purchases | At least 90 % got `LEGIT`. |
   | Takeover purchases | At least 90 % got `FRAUD_SUSPECTED`. |
   | The card in no journal | It got `REVIEW` with `cold_start_no_history`. |
   | No certificate | `401`. |
   | An unlisted certificate | `403`. |
   | A forged `X-ARR-ClientCert` alone | `401`, Home mode's answer (SM-AUTH-009). |
   | A card number | `400`, and the answer's body and headers don't hold it. |
   | A `tok_`-prefixed card number | `400`, and the answer's body and headers don't hold it. |
   | Another client's request for this card | `200` with `REVIEW` and `cold_start_no_history`. |

   The 90 % is a margin Edwin approved below what was measured on 2026-11-29 over the scoring
   study's 20 shoppers, with the server's scorer and defaults: 97.0 % of habitual purchases got
   `LEGIT` (93 % for the lowest single shopper) and 99.7 % of takeover purchases got
   `FRAUD_SUSPECTED` (95 % for the lowest).
6. **The summary** (SM-PS-005): one `PASS` or `FAIL` line per check, then `RESULT: PASS` or
   `RESULT: FAIL`, out of 11 checks. The exit code is 0 when every check passed, 1 when a check failed, and 2 when the
   harness couldn't run: a setting missing or wrong, the password not set, the tool not built, or
   the server not reached.

**Azure** (SM-PS-006): `-ServerUrl` can name any `https` address, but putting a journal into Azure
by SFTP (§8.3) is not built while Azure is paused. So SM-PS-006 is met for Home mode only, and it is
not counted as met. The negative suite expects Home mode's `401` for a forged `X-ARR-ClientCert`;
Azure mode's answer would be `403` (SM-AUTH-004).

**One run in Claude's Linux workspace** (2026-11-29, PowerShell 7.6.10, the real Home-mode server
started with `dotnet run`, default settings): the journal was archived after 290 s, the server's
next run; the 4,001 answers then took about 9 s. Every answer was `200` in the locked format;
1,939 of 2,000 habitual purchases got `LEGIT` (97.0 %); 1,993 of 2,000 takeover purchases got
`FRAUD_SUSPECTED` (99.7 %); the card in no journal got the cold start. `RESULT: PASS`, exit code 0.

**Run on Edwin's PC** (2026-11-29). Edwin ran the harness from `main` at `645c683` on his Windows
PC, in two Windows PowerShell 5.1 windows, following steps Claude gave one at a time. This is a
record of one run, not an automated test.

- **Tools on the PC:** Windows PowerShell 5.1.19041.7844 and .NET SDK 10.0.404. No PowerShell 7,
  Visual Studio, Node.js or npm. Scripts run under the `RemoteSigned` policy set for his user.
- **Window 1:** the Home-mode server with the certificates and settings of §3.4 (`client-a`
  allowlisted), started with `dotnet run`.
- **Window 2:** the harness with its defaults, pinning the server by the SHA-256 thumbprint
  `TestCerts` printed on 2026-11-28. The script built its tool itself.
- **What it showed:**
  - The journal was archived after 216 s, at the server's next run. The server logged 6,000
    records, 6,000 new, 0 lines quarantined and 20 cards trained.
  - Every answer was `200` in the locked format, 4,001 of 4,001.
  - 1,939 of 2,000 habitual purchases got `LEGIT` (97.0 %).
  - 1,993 of 2,000 takeover purchases got `FRAUD_SUSPECTED` (99.7 %).
  - The card in no journal got `REVIEW` with `cold_start_no_history`.
  - `RESULT: PASS (5 of 5 checks)`, exit code 0.
- **The counts were the same as in Claude's Linux workspace,** under PowerShell 7.6.10. That is one
  run on two systems, not a guarantee for every input.
- **Afterwards** `git status --short` showed nothing, so the run left no file in the repository. The
  journal stays in `archive/` and the 20 harness cards in the models folder, outside the repository.
- **Not checked:** how long the scoring itself took on the PC, because the summary doesn't show it.

**Second run on Edwin's PC** (2026-11-30), with the negative suite. Edwin ran the harness from
`main` at `9be7f30`, on the same PC and in the same two windows, following steps Claude gave one
at a time. This is a record of one run, not an automated test.

- **Tools on the PC:** Windows PowerShell 5.1.19041.7844 and .NET SDK 10.0.404.
- **Window 1:** the Home-mode server with the settings of 2026-11-29, plus `client-b`'s thumbprint,
  which Edwin added to `AllowedClientThumbprints` because `-OtherClientPfx` must be allowlisted.
- **Window 2:** the harness with its defaults, `client-a` as `-ClientPfx` and `client-b` as
  `-OtherClientPfx`, pinning the same server thumbprint.
- **What it showed:**
  - The journal was archived after 171 s. The server logged 6,000 records, 0 new, 0 lines
    quarantined and 0 cards trained: it had ingested the same journal on 2026-11-29, so it scored
    with the 20 models it trained then.
  - Every answer was `200` in the locked format, 4,001 of 4,001.
  - 1,939 of 2,000 habitual purchases got `LEGIT` (97.0 %), and 1,993 of 2,000 takeover purchases
    got `FRAUD_SUSPECTED` (99.7 %), the same counts as on 2026-11-29.
  - The card in no journal got `REVIEW` with `cold_start_no_history`.
  - The negative suite: no certificate got `401`; the unlisted certificate got `403`; the forged
    `X-ARR-ClientCert` alone got `401`; the card number and the `tok_`-prefixed card number each got
    `400` and weren't repeated; `client-b`'s request for `client-a`'s card got `200` with `REVIEW`
    and `cold_start_no_history`.
  - `RESULT: PASS (11 of 11 checks)`, exit code 0.
  - The server logged one warning, for the certificate on no allowlist that the tool makes for the
    run. It named only the first 12 hex digits of its thumbprint.
- **Afterwards** `git status --short` showed nothing, so the run left no file in the repository.
- **Not checked:** a run on the PC from an empty models folder with this version, since this run
  trained no card; how long the scoring took; stopping the server with Ctrl+C.

**The journal** (SM-PS-001):

```
dotnet run -c Release --project tools/SecretModel.Harness -- journal --out <folder> [--cards 20] [--seed 1] [--history 300]
```

- One card per seed, from `seed` to `seed + cards − 1`, each a synthetic shopper
  (`tools/SecretModel.Synthetic`, §7.1) with its own habits. The card's first `history` purchases are
  its journal lines, `seq` 1 upwards, in the format of §8.1. The defaults are those of the scoring
  study: 20 cards, 300 purchases each.
- **Tokens** are `tok_{kind}_` and the first 24 hex digits of SHA-256 over
  `secretmodel-harness:{kind}:{seed}:{number}`. So the harness holds no vault secret and no card
  number, and the same arguments give the same file byte for byte.
- **The hour** is `6 × time bucket + seq mod 6`, an hour within the shopper's time bucket (SM-QNT-003).
- **Amount bins** come from the shopper directly. The harness has no amounts, so it doesn't use
  `Quantizer.AmountBin` (SM-QNT-007), which is for clients that start from amounts.
- **The file** is `harness-seed{seed}-cards{cards}.jsonl`, a name that follows §8.2. The folder must
  be outside any git repository, because generated journals are never committed. The tool prints the
  file's full path.
- **Limits:** 1 to 1,000 cards, 1 to 100,000 purchases each, and a seed of at most 12 digits, so the
  file name never holds a run of 13 digits. Anything else is refused with exit code 2, without
  repeating what was typed.

**The purchases to score** (SM-PS-001): for each card, its next 100 habitual purchases and then 100
takeover purchases (ATM, travel or online market, amount bin 6 or 7, mostly online and at night,
§7.1), then one purchase on a card that is in no harness journal, whose tokens use the label
`unknown-card` in place of a seed. Each is one request body (§3.2). Their transaction tokens continue
each card's `seq` numbering, so none repeats a journal line's. Random and subtle anomalies are not
used: measured on 2026-11-29 over the scoring study's 20 shoppers with the server's scorer and
defaults, they came out 16.5 % and 50.8 % `LEGIT`, which shows the model's limits rather than a pass
or a fail.

**Tests:** `HarnessDataTests`, `HarnessCommandTests`, `HarnessScoreTests`, `HarnessNegativeTests`
and `HarnessScriptTests`.
The script tests run the real script as its own process, against the real Home-mode server and
against stand-ins that misbehave: on Windows with both Windows PowerShell 5.1 and PowerShell 7,
elsewhere with PowerShell 7. So the tests need PowerShell installed; GitHub's runners have it.

---

## 12. Verification policy (SM-VER)

| ID | Requirement |
|---|---|
| SM-VER-001 | Every requirement in §2–§11 MUST map to at least one automated test, tracked in a coverage matrix. |
| SM-VER-002 | Tests MUST exercise behavior. A test whose only assertion is the presence of a substring in source code does not satisfy SM-VER-001. SM-PRIV-006 is the one rule about source text itself, and its test splits identifiers rather than matching substrings. |
| SM-VER-003 | Every test MUST be demonstrated to fail when the behavior it covers is deliberately broken. An assertion that cannot fail is not a test. |
| SM-VER-004 | CI MUST fail the build on any failing test. |
| SM-VER-005 | No requirement may be marked satisfied before its test has been observed passing **and** observed failing per SM-VER-003. |

### 12.1 How §12 is verified

Design approved by Edwin on 2026-11-30.

- **The coverage matrix** is [`docs/verification/coverage-matrix.md`](docs/verification/coverage-matrix.md):
  one row per requirement in this README, in this README's order, with its status (`Met`,
  `Met (Home mode)` or `Not met`), the kind of its tests, the test methods that carry its ID as a
  `TestCategory`, the pull requests that added them, and its fresh breaks. Tests that carry no ID are
  listed too, each with the section of this README it covers.
- **`CoverageMatrixTests`** checks the matrix against this README and the test assembly (found by
  reflection, as MSTest finds the tests) in every test run, so a test or requirement added without
  updating the matrix fails the suite:
  - SM-VER-001: every requirement has its row, each row lists exactly the tests that carry its ID
    (on the method, its class or the assembly, as MSTest reads them), every ID on a test is a
    requirement here, and every test without an ID is listed;
  - SM-VER-005: a row marked met has tests, a kind and the pull requests that recorded those tests
    failing; a row not met, or met for Home mode only, says why; the summary line counts the rows;
  - SM-VER-003: every recorded break is in the break list, built, and failed a test that still exists;
    each row lists exactly its recorded breaks; and a row marked met has one that failed one of its
    own tests;
  - SM-VER-002: the independent review lists exactly the test methods, each entry holds allowed
    values (an entry whose only assertion is text in the source has the kind `source rule` alone),
    its summary counts its entries, each row's kind is the kinds the review gave its tests,
    and SM-VER-002 is marked met only while every test is reviewed and none checks only text in the
    source.
- **SM-VER-003:** each pull request that added tests records in its description how every one was
  seen failing. The fresh run breaks every met requirement again, all at one commit, and keeps what
  happened in the repository: `docs/verification/breaks.json` (each break's exact edit) and
  `break-run.json` (what each one made fail), run by `tools/breaks/run_breaks.py`
  ([`docs/verification/README.md`](docs/verification/README.md)). A pull request that adds a
  requirement or tests adds its breaks there too.
- **SM-VER-002** can't be decided by a test alone: whether an assertion only checks for text in the
  source is a judgment. An independent review makes it. Fresh Claude agents, which saw the README,
  the source and the tests but not the matrix, the break records or the pull requests, read every
  test method and recorded in [`docs/verification/review.md`](docs/verification/review.md) each
  test's kind, whether its only assertion is text in the source, and what it checks (at `f89902e`,
  2026-12-01, Task 12; the five SM-VER-002 tests, and later a changed test, were reviewed the same way
  in the pull requests that added or changed them). Each reviewer follows the brief in
  [`docs/verification/review-brief.md`](docs/verification/review-brief.md). It found no test whose only assertion is text in
  the source, so SM-VER-002 is met; its five tests were seen failing by breaks VER-002-a to -e at
  `cbaad46`. `CoverageMatrixTests` keeps that record current:
  - it must list every test method, and a test added or changed later is listed as `not reviewed`
    until a fresh agent reviews it. No test can see that a method changed, so the pull request that
    changes a test marks its entry;
  - each requirement's kind must be the kinds the review gave its tests;
  - SM-VER-002 may be marked met only while every test is reviewed and none checks only text in the
    source.
- **SM-VER-004** is shown by a pull request made to fail on purpose, with one test that always
  fails, and closed without merging. The matrix cites its CI run. It was shown by #30 on
  2026-11-30: CI run 46528419112 failed in its Test step on windows-latest and ubuntu-latest, with
  1 of 1,087 tests failing, the one that always fails.

---

## 13. Open decisions

| ID | Decision needed | Blocks | Status |
|---|---|---|---|
| OPEN-1 | Journal landing in Azure | §8 | **Resolved 2026-11-25:** Blob Storage SFTP endpoint |
| OPEN-2 | Emission sparsity mitigation | §7 tuning | **Resolved 2026-11-25 by measurement:** feature backoff, SM-SCORE-013 (§7.1) |
| OPEN-3 | Scoring window size `W` | §7 | **Resolved 2026-11-25 by measurement:** W = 1 (§7.1) |
| OPEN-4 | Repository | project setup | **Resolved 2026-11-25:** new repo `edwest19/SecretModel` |
| OPEN-5 | Does the App Service front end overwrite a client-supplied `X-ARR-ClientCert`? Not verified. SM-AUTH-011 tests it against a deployed instance. | Azure deployment | Open |
| OPEN-6 | License for distribution on GitHub | public release | **Resolved 2026-11-29:** MIT, in `LICENSE`, covering the whole repository |
| OPEN-7 | How the client turns an amount into `amount_bin`. The prototype uses KMeans on log amounts, whose bin numbers are not ordered by size, and its fallback for fewer than 8 amounts was measured to put the largest amount (and anything above it) in bin 0, the same bin as the smallest. | client tooling, §11 harness | **Resolved 2026-11-29:** a fixed table in whole US cents, SM-QNT-007 to SM-QNT-009 (§5) |

---

## 14. Traceability to prototype findings

| Prototype defect (measured) | Addressed by |
|---|---|
| All 512 symbols scored `LEGIT` — length-1 log-likelihood vs length-20 baseline | SM-SCORE-001/002/003/004 |
| `tok_4111111111111111` accepted; the PAN branch was unreachable | SM-PRIV-001, SM-PRIV-002 |
| mTLS was header-string trust (`X-SSL-Client-Verify: SUCCESS`) | SM-AUTH-002, SM-AUTH-004, SM-AUTH-008–011 |
| Models in `/tmp`, history in a process dict | SM-STOR-001, SM-STOR-003, SM-STOR-004 |
| Tests were substring greps | SM-VER-002, SM-VER-003 |
| No journal ingestion existed | §8 |
| No PowerShell harness existed | §11 |
| 2,560 emission parameters per card from a few hundred observations | OPEN-2 |
| Any hour accepted (−1 → bucket 0, 25 → bucket 3) | SM-QNT-003 |
| Fallback amount binning puts the largest amount in bin 0 | SM-QNT-007, SM-QNT-008 |
| Fallback amount binning puts an amount below the smallest in bin 7 | SM-QNT-007, SM-QNT-008 |
| KMeans amount bins are not ordered by size and change when refitted | SM-QNT-007, SM-QNT-008 |

---

## 15. Revision history

**v0.47 (2026-12-08)**
- "Releases" records the first run of the release workflow (`v0.1.0-rc.1`) and the pre-release's
  check on Edwin's PC; the status line, `CHANGELOG.md` and `SECURITY.md` say the pre-release was
  published. No requirement changes.

**v0.46 (2026-12-08)**
- "Releases": how a release is made (`.github/workflows/release.yml`, copied from SecretPrinter's),
  what it holds (a self-contained win-x64 zip of the server and `SecretModel.TestCerts`, made by
  `publish-release.ps1`), how it is signed, and how to check and run one. `SECURITY.md` says the
  same. No requirement changes.

**v0.45 (2026-12-08)**
- Preparing the first release, `0.1.0`, Home mode only, as Edwin chose. `CHANGELOG.md` holds its
  notes; the status above says releases are Home mode only and Azure mode is unfinished and paused.
  No requirement changes.
- The "Date" line at the top of the specification said 2026-12-04 in v0.44, whose date is
  2026-12-07; it was not updated with v0.41 to v0.44.

**v0.44 (2026-12-07)**
- The open problems carried over from the 2026-12-06 handoff, as Edwin chose them.
- SM-SCORE-003 says what the code does and the tests check: scoring builds its window from the
  profile alone, and a window length in the scoring settings is never used. It said scoring takes
  no window length, but `FraudScorer.Score` takes settings that carry one (review group 7's second
  finding). No code changes; break SCORE-003-b already fails a test if the settings' length is used.
- SM-SCORE-005 says the cold start's fraud score: halfway between the two verdict thresholds, 0.5
  with the defaults. `docs/formats/score-response-v1.md` and its example C already said 0.5, and a
  test already asserted it. Break SCORE-005-b (the score is the lower threshold) is recorded.
- `docs/verification/review-brief.md`: the brief the reviewers follow, kept in the repository.
- `docs/verification/review.md` records the names that claim more than their test checks and the
  limits by design that stay as they are, and why.
- `SECURITY.md` says CodeQL scans the repository, since 2026-12-02.

**v0.43 (2026-12-07)**
- Harness gaps that review group 17 left for later are closed; no requirement changes.
  `HarnessScriptTests.ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing` checks that the
  test's whole folder, not only the client's journal folder, is left as it was.
  `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing` runs the tool as
  its own process in an empty working folder and checks that nothing is written there either, checks
  the command word for repetition too, and has two rows with an unknown command word.

**v0.42 (2026-12-07)**
- Scoring and HMM gaps that review group 16 left for later are closed; no requirement changes.
  `CardProfileTests.SmoothedEmissions_AreTheDocumentedMixture` checks the mixture at all 512 symbols
  of every state, and that pi and every transition are kept exactly (SM-SCORE-013), with the training
  length worked out from the options. `CardProfileFileTests.File_HoldsOnlySymbolsCountsAndModelParameters`
  checks that `recent` and `seen` hold only symbols, 0 to 511 (SM-PRIV-003, SM-QNT-002).

**v0.41 (2026-12-06)**
- Hosting gaps that review group 14 left for later are closed; no requirement changes. §3.1 names the
  test authority, `CN=SecretModel Test CA`, so `CertificateSetTests.Write_MakesAnAuthorityAServerAndClientsTheValidatorAccepts`
  checks the name against the README, not the tool's own constant, and also checks `server.pfx`'s
  names (`localhost`, `127.0.0.1`, `::1`, the computer's name), its year of validity and that `ca.cer`
  issued it. `ServerScoreTests.ADamagedProfile_Is500_WithNoDetail_AndLoggedByTypeOnly` checks that the
  profile reader's message is never logged. `ServerTests.RejectedCertificate_Is403_AndOnlyItsReasonAndThumbprintStartAreLogged`
  checks the whole warning and that the certificate's issuer, serial number and subject are never
  logged. `ServerTests.NoCertificate_Is401_WithoutRepeatingTheRequest` and
  `UnknownPath_Is404_WithoutRepeatingIt` check the answer's headers too.

**v0.40 (2026-12-04)**
- Verification and Privacy tests that couldn't catch their own fault, found by the independent
  review, now can; no requirement changes. `CoverageMatrixTests` reads a test's requirement IDs as
  MSTest does (the method's, its class's and the assembly's), needs a note on a row met for Home mode
  only, and needs the kind `source rule` alone on a review entry whose only assertion is text in the
  source (§12.1). `VaultSecretTests` build the server in Debug and in Release and allow the server's
  own assemblies only the cryptography they use today, none of which takes a key (§4, SM-OPS-003).
  `ReferenceTextTests.TableUnicodeVersion_MatchesTheGoldenFile` also checks both labels against
  SM-TOK-008's Unicode 15.1. Changed tests: `CoverageMatrixTests.EachRowsTests_AreExactlyTheTestMethodsCarryingItsId`,
  `EveryTestCategory_IsARequirementInTheReadme`, `EveryTestWithoutARequirementId_IsListed_WithASectionOfTheReadme`,
  `EveryReviewEntry_HoldsAllowedValues_AndAReviewedOneSaysWhatItChecks`, `EveryCell_HoldsOneOfItsAllowedValues`,
  both `VaultSecretTests` and `ReferenceTextTests.TableUnicodeVersion_MatchesTheGoldenFile`.

**v0.39 (2026-12-04)**
- Harness tests that couldn't catch their own fault, found by the independent review, now can; no
  requirement changes. A new `tools/golden/generate_harness_vectors.py`, an independent Python port of
  the harness's data, pins a journal and its purchases to score byte for byte (2 cards, seed 9, 50
  purchases), as §11.1 promises. Changed tests: `HarnessScoreTests.Score_AgainstTheRealServer_CountsEveryAnswer_AsTheScorerGivesThem`
  (the expected counts by position, not by the tool's own mapping), `HarnessDataTests.Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken`
  and `ScoredPurchases_SameArguments_GiveTheSameList` (pinned), and four bad-settings tests that now check
  every value typed, not only the card number or the changed one: `HarnessScoreTests.Score_RefusesBadSettings_Exit2_RepeatingNothing`,
  `HarnessNegativeTests.Negative_RefusesBadSettings_Exit2_RepeatingNothing`,
  `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing` and
  `HarnessScriptTests.ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing`.

**v0.38 (2026-12-04)**
- Scoring and HMM tests that couldn't catch their own fault, found by the independent review, now
  can; no requirement changes. `tools/golden/generate_hmm_vectors.py` also gives the exact
  probability of each prefix of its fixture sequence, so each conditional step (SM-HMM-012) is checked
  on its own. A new `tools/golden/generate_synthetic_vectors.py`, an independent Python port of
  SplitMix64 and the synthetic shopper, pins shoppers 9 and 10 (§7.1). Changed tests:
  `CardProfileTests.Model_IsTrainedOnTheOlderPartOnly` (the baseline exactly),
  `FeatureBackoff_IsADistribution_ForEveryState` and `SmoothedEmissions_AreTheDocumentedMixture` (the
  backoff against SM-SCORE-013's formula), `FraudScorerTests.Window_IsTheLastWMinus1HistorySymbolsPlusTheNewOne`
  (the window scored), `Result_HasTheViterbiPath_AndThe5thTo95thPercentileRange` (the path itself),
  `SyntheticShoppers_AreReproducible`, `ConditionalLikelihoodTests.Steps_SumToTheLogLikelihood_AndMatchTheExactFixture`
  and `CardProfileFileTests.File_HoldsOnlySymbolsCountsAndModelParameters` (what each number is).

**v0.37 (2026-12-04)**
- Hosting tests that couldn't catch their own fault, found by the independent review, now can; no
  requirement changes. §3.1 now says every answer with a body has
  `Content-Type: application/json; charset=utf-8`, as the server already did; the server tests
  compare with that documented type, not with the server's own constant.
  `ServerProcessTests.ARestartOfTheServerProcess_ChangesNoAnswer_ByteForByte` checks that the answers
  before the restart are warm. `IngestionLoopTests.EachFileHandled_GetsOneLogLine_AndTheBadNameLineNamesOnlyTheClient`
  gives each number of its retry entry a different value. `ServerIngestionTests.AServerThatCantTakeItsAddress_NeverIngests`
  watches the second server for three times as long as the first took to ingest the same journal, and
  checks its model folder too. `ServerScoreTests.ABrokenRequest_Is400_WithTheFirstBrokenRule` has four
  rows that break two rules. `CertificateSetTests.Write_MakesAnAuthorityAServerAndClientsTheServerAccepts`
  is renamed `..._ClientsTheValidatorAccepts`.

**v0.36 (2026-12-03)**
- Requirement tags that didn't fit, found by the independent review, now fit; no requirement changes,
  and no test changes other than their tags and the one below. `ServerIngestionTests.AServerThatCantTakeItsAddress_NeverIngests`
  no longer carries SM-AUTH-006 (§3.3, two servers). `ScoreResponseTests.Write_ANumberThatIsNotFinite_IsRefused`
  no longer carries SM-SCORE-008: it checks the answer format's rule that every number is finite,
  which §3.2 now states, and on review group 12's finding it now tries each of the answer's six
  numbers with positive infinity, negative infinity and NaN (it tried one number, with two of them).
  `ScoreResponseTests.Write_TheDocumentedExamples_GiveTheDocumentedBytes`
  no longer carries SM-SCORE-006, whose verdict names `VerdictName_IsTheDocumentedName` still checks.
  The two damaged-profile store tests carry SM-STOR-007 instead of SM-STOR-005, and
  `BlobAuditLogTests.TheIngestor_StoresTheSameBytes_OnTheAzureStores_AsOnTheHomeStores` carries
  SM-STOR-007 instead of SM-STOR-004. `FraudScorerTests.SyntheticShoppers_AreReproducible` no longer
  carries SM-SCORE-004 (§7.1, which now says a shopper is made from its seed).
  `IngestionLoopTests.EachFileHandled_GetsOneLogLine_AndTheBadNameLineNamesOnlyTheClient` no longer
  carries SM-PRIV-005, because no value that fails SM-PRIV-002 can reach the loop; break PRIV-005-b,
  which fails only that test and doesn't break SM-PRIV-005, moves from the break records to
  `docs/verification/README.md`. Four store tests with no path assertion no longer carry SM-STOR-001
  (§9.1 and §9.2, which now say what no profile means). SM-SCORE-006's kind is now `behavior`.
  Design approved by Edwin. SCORE-006-b, STOR-007-b, STOR-007-c and STOR-007-d recorded at
  `95b78fd`; 132 breaks recorded in all. S3.2-a, which breaks the §3.2 rule and so has no
  requirement ID, recorded at `0ae0072` and listed in `docs/verification/README.md` with PRIV-005-b.
- The twelve changed test methods were reviewed again by fresh agents (groups 12 and 13 in
  `docs/verification/review.md`), so SM-VER-002 is met again. Met: 87 of 91.

**v0.35 (2026-12-03)**
- Assertions that couldn't fail, found by the independent review, now can; no requirement changes.
  The harness's bad-settings test checks that nothing typed is repeated (§11.1), not for text the
  tool never writes. SM-SCORE-012's split comes from the default options, so its `101` check fails
  if the default holdout changes. The Development-environment test checks the whole error body,
  `{"error":"internal"}` (§3.1). Two audit tests check for leaked content before their exact match.
  `IngestionLoopTests` names its bad-name test for what it checks (a bad name never reaches the loop,
  and the end-to-end test checks that none is logged) and checks for a logged hash first. SM-PRIV-006: a char-literal row that can fail
  replaces one that couldn't, and the raw-string test also covers `$"""` and `$$"""` (review group 9).
  Design approved by Edwin. PS-003-b, SCORE-012-b, PRIV-004-b, JRNL-008-b and PRIV-002-b recorded at
  `696e194`, PRIV-005-b at `49050d2`; 129 breaks recorded in all.
- The eight changed test methods were reviewed again by fresh agents (groups 10 and 11 in
  `review.md`), so SM-VER-002 is met again. Met: 87 of 91. SM-PRIV-004's kind is now
  `behavior, known answer`; the reviews' other findings are recorded in `review.md`.

**v0.34 (2026-12-03)**
- SM-PRIV-006: the scan also finds a name right after a number (`a[1..pan]`, `1.Pan()`), the
  symbols in `#define`, `#undef`, `#if` and `#elif` lines, names written with Unicode escapes
  (`\u0070an`), and names with a formatting character inside (`pa`, a zero-width joiner, `n`, which
  C# reads as `pan`). The independent review (group 8) found the first three; Claude found the
  fourth while measuring for the fix (PRIV-006-e). Design approved by Edwin. PRIV-006-e to -i
  recorded at `c4c1b0d`; 123 breaks recorded in all.
- The five SM-PRIV-006 tests were reviewed again by a fresh agent (group 9 in `review.md`), so
  SM-VER-002 is met again. Met: 87 of 91. Edwin kept the four scanner tests' kind as
  `source rule`; the review's other findings are recorded in `review.md`.

**v0.33 (2026-12-02)**
- The repository layout lists `SECURITY.md`, the security policy (documentation only).

**v0.32 (2026-12-02)**
- SM-PRIV-006: the scan also fails on a forbidden word's plural (`CardNumbers`, `cardholders`,
  `PANs`) and scans the code inside interpolated strings' holes, where a lambda, an `out` variable
  or a pattern can declare a name (PRIV-006-b, found by the independent review). Design approved
  by Edwin. PRIV-006-b, -c and -d recorded at `537a9fa`; 118 breaks recorded in all.
- The five SM-PRIV-006 tests were reviewed again by a fresh agent (group 8 in `review.md`), so
  SM-VER-002 is met again. Met: 87 of 91. The review found two older gaps in the scan, recorded in
  `review.md` for a later pull request.

**v0.31 (2026-12-01)**
- §12.1: a test changed after the review is listed as `not reviewed` until a fresh agent reviews it,
  like a test added. Design approved by Edwin.
- SM-SCORE-003: `FraudScorerTests.ScoringUsesTheProfilesW_WhateverTheOptionsSay` also checks the
  window's log-likelihood and the whole result, so a scorer that divides by the options' window
  length fails it (SCORE-003-b, found by the independent review). SCORE-003-b recorded at
  `931fa89`; 115 breaks recorded in all.
- The changed test was reviewed by a fresh agent (group 7 in `review.md`), so SM-VER-002 is met
  again. Met: 87 of 91.

**v0.30 (2026-12-01)**
- §12.1: the independent review (Task 12), `docs/verification/review.md`, and five SM-VER-002 tests
  in `CoverageMatrixTests`. Design approved by Edwin. The matrix's kinds now come from the review,
  with a new kind, `inspection`, by Edwin's decision; 14 requirements' kinds changed.
- SM-VER-002 is met (#32): its five breaks, VER-002-a to -e, at `cbaad46`; 114 breaks recorded in
  all. Met: 87 of 91.
- The "Version" line, which still said 0.28 in v0.29, says 0.30.

**v0.29 (2026-11-30)**
- §11.1: the record of the second run on Edwin's PC, with the negative suite: 11 of 11 checks passed.
- §12.1 and the coverage matrix: SM-VER-004 is met, shown by #30 (CI run 46528419112). Met: 86 of 91.

**v0.28 (2026-11-30)**
- §11.1: the harness's negative suite (SM-PS-004): the tool's `negative` command, the new locked
  format `docs/formats/harness-negative-v1.md`, six more checks (11 in all), and the required
  `-OtherClientPfx`. Design approved by Edwin (Task 11, D6b). SM-PS-004 is met by the harness itself.
- The fresh break run: ten SM-PS-004 breaks and two more for SM-PS-005, at `e095cde`; 109 breaks
  recorded in all.

**v0.27 (2026-11-30)**
- §3.1: `ServerProcessTests` run the built server as its own process, as Edwin runs it. Design
  approved by Edwin (Task 11, D6a).
- The fresh break run: STOR-005-b and OPS-002-b added, and AUTH-005-a run again, at `9f3bee9`;
  97 breaks recorded in all.

**v0.26 (2026-11-30)**
- §4: the tokenizer moved from `SecretModel.Core` to the new client-only library
  `src/SecretModel.Client`, which the server doesn't reference; unchanged otherwise. SM-OPS-003 has
  its tests, `VaultSecretTests`. Design approved by Edwin (Task 11, D4).
- The repository layout lists `src/SecretModel.Client`.
- The fresh break run: three SM-OPS-003 breaks, and the seven tokenizer breaks again at the
  tokenizer's new path, all at `523c9ad`; 95 breaks recorded in all.

**v0.25 (2026-11-30)**
- §12.1: the fresh run of deliberate breaks, `docs/verification/breaks.json` and `break-run.json`,
  run by `tools/breaks/run_breaks.py`; `CoverageMatrixTests` checks it (SM-VER-003). The matrix has
  a "Fresh break" column. Design approved by Edwin.
- The repository layout lists `tools/breaks`.
- 91 breaks recorded: 82 at `73084b6` (every met requirement), and 9 for SM-VER-001, -003 and -005.
  Three breaks that nothing caught are listed in `docs/verification/README.md`, with why; one of
  them shows a gap in SM-HMM-010's test.

**v0.24 (2026-11-30)**
- Added §12.1 and the coverage matrix, `docs/verification/coverage-matrix.md`, checked by
  `CoverageMatrixTests` (SM-VER-001, SM-VER-005). Design approved by Edwin.
- §0.1: SM-VER-002 and SM-VER-004 are verified as §12.1 says.
- SM-PS-004 is marked not met in the matrix: the server's tests cover its answers, but the harness has
  no negative suite yet. Edwin's decision.
- The repository layout lists `docs/verification`.

**v0.23 (2026-11-29)**
- Resolved OPEN-6: the MIT license, in `LICENSE`, covering the whole repository, `reference/python`
  included. Edwin's decision. A license paragraph under the status line, and `LICENSE` in the
  repository layout.

**v0.22 (2026-11-29)**
- §11.1: the record of the harness run on Edwin's PC (documentation only).

**v0.21 (2026-11-29)**
- §11.1: the harness script, `Invoke-Harness.ps1`, and the tool's `score` command, with the locked
  format `docs/formats/harness-counts-v1.md` (SM-PS-002, -003, -005, and SM-PS-006 for Home mode).
  Design approved by Edwin.

**v0.20 (2026-11-29)**
- Added §11.1, the harness, and its .NET tool `tools/SecretModel.Harness`: the synthetic journal and
  the purchases to score (SM-PS-001). Design approved by Edwin.
- SM-PS-001 reworded, with Edwin's approval: anomalies go only into the purchases to score.
- §1: the harness runs on Windows PowerShell 5.1 or PowerShell 7.
- The version line under the specification's title now reads 0.20; v0.19 had left it at 0.18.

**v0.19 (2026-11-29)**
- Resolved OPEN-7: the client turns an amount in whole US cents into `amount_bin` by a fixed
  table, `Quantizer.AmountBin` (§5). Added SM-QNT-007, -008 and -009. Design approved by Edwin.
- Recorded two more measured prototype defects (§14): its fallback put an amount below the smallest
  in bin 7, and its KMeans bin numbers changed when it was refitted.

**v0.18 (2026-11-28)**
- Added §3.4, a record of the run on Edwin's PC on 2026-11-28: every answer as expected, and the
  scores identical to Linux byte for byte for the same journal. No behavior changed.

**v0.17 (2026-11-27)**
- Added §3.3: the server runs ingestion once it is listening and every 5 minutes, one run at a
  time, one log line per file, errors by type only. A server that can't take its address says so in
  one line and exits 1. The new `JournalFolder` setting must be separate from
  `ModelFolder`. Design approved by Edwin.

**v0.16 (2026-11-27)**
- Added §3.2, the scoring endpoint `POST /v1/score`, and its answer format
  `docs/formats/score-response-v1.md`, locked with a known answer. Design approved by Edwin.
- §3.1: the `ModelFolder` setting; any exception is 500 with no detail; the log guard; a refused
  certificate's log line names only the first 12 characters of its thumbprint. Approved by Edwin.
- SM-PS-004's negative cases are tested against the server (the PowerShell harness is still to
  come). SM-AUTH-006, SM-SCORE-010, SM-PRIV-004 and SM-PRIV-005 are now also tested through the
  server, over real TLS.

**v0.15 (2026-11-27)**
- Added §3.1, the Home-mode server: its settings, the test certificates
  (`tools/SecretModel.TestCerts`), the certificate checks and the answers. Design approved by Edwin.
- SM-AUTH-008 now says Kestrel asks for a client certificate and allows a connection without one, so
  `/health` works and other requests get 401. Approved by Edwin.
- SM-PS-004: a cross-tenant card token gets cold-start `REVIEW` (200), never the other client's
  model. Approved by Edwin.
- SM-AUTH-001, -002, -005, -008, -009, -010, SM-OPS-001 and -002 are tested.

**v0.14 (2026-11-27)**
- Added the Azure storage setup steps (`docs/azure/storage-setup.md`) and the check program
  `tools/SecretModel.AzureCheck`. Not run: Edwin paused the real-Azure check because of the cost,
  and the server is run on his PC in Home mode first.

**v0.13 (2026-11-27)**
- Added §8.3, the Azure-mode journal source: one `journal` container, a folder per client owned by
  that client's SFTP local user, versions by ETag, and moves as a copy written only if its name is
  free followed by a delete only if unchanged. Design approved by Edwin.

**v0.12 (2026-11-27)**
- §9.2: the Azure-mode history store and audit log, design approved by Edwin.

**v0.11 (2026-11-27)**
- Added §8.2, Home-mode journal ingestion: the client folders, the name rules, grouping and merging
  by `seq`, `SeqConflict`, training from 14 transactions, archive, quarantine and retry.
- Added the audit log, format `secretmodel-audit` version 1 (`docs/formats/audit-v1.md`).
- SM-PRIV-003 now allows what the audit log holds: file names that follow §8.2, file hashes, times,
  counts, line numbers and reasons. Approved by Edwin.
- A client id may not hold a run of 13 digits, symbolic links in a client folder are never read,
  and nothing is moved into an `archive/` or `quarantine/` that is a link. Approved by Edwin.
- SM-JRNL-003, -004, -006, -007 and -008 are tested.

**v0.10 (2026-11-26)**
- Added §9.3 and SM-STOR-008, each card's symbol history: format `secretmodel-history` version 1
  (`docs/formats/history-v1.md`) and the Home-mode history store.
- SM-PRIV-003 now allows sequence numbers (journal `seq`) to be stored, approved by Edwin, so a
  later journal file can be merged in order and a repeated transaction recognized.

**v0.9 (2026-11-26)**
- Added §8.1, the journal file: format `secretmodel-journal` version 1 (`docs/formats/journal-v1.md`)
  and its strict reader.
- SM-JRNL-001 now names the locked format. SM-JRNL-001, -002 and -005 are tested.

**v0.8 (2026-11-25)**
- Added §9.2, the Azure-mode store: blob names, ETag versions with conditional writes, no cache.
- SM-STOR-002 and SM-STOR-004 are now tested in Azure mode, against Azurite in CI.

**v0.7 (2026-11-25)**
- Added SM-STOR-007: the profile file, format `secretmodel-profile` version 1
  (`docs/formats/profile-v1.md`), with the model and its likelihood history in one file.
- Added §9.1, the Home-mode store: the path, content-hash versions, the lock file, and writing by
  rename.

**v0.6 (2026-11-25)**
- §7 scoring, settled by measurement (§7.1). OPEN-2 resolved (feature backoff), OPEN-3 resolved (W = 1).
- SM-SCORE-001: windows are conditioned on the history before them, not on π (the first design, scored
  from π, measured AUC 0.54–0.68 with smoothing). SM-SCORE-003: the profile fixes W.
- SM-SCORE-004 now averages 20 synthetic shoppers rather than one; the weakest scored 0.779.
- SM-SCORE-008 covers probability-zero windows; SM-SCORE-009 defines the expected range.
- Added SM-SCORE-011 (score from the baseline tail), -012 (held-out baseline), -013 (smoothing),
  -014 (confidence), -015 (read-only scoring) and SM-HMM-012 (conditional step likelihoods).

**v0.5 (2026-11-25)**
- SM-HMM-002 states its rounding tolerance; SM-HMM-004 names SplitMix64; SM-HMM-005 points to the
  locked format.
- Added SM-HMM-009 (exact Baum-Welch update), SM-HMM-010 (input validation, −∞ not NaN) and
  SM-HMM-011 (model file format v1, `docs/formats/hmm-model-v1.md`).
- Training is maximum-likelihood; smoothing stays with OPEN-2.

**v0.4 (2026-11-25)**
- SM-PRIV-001: the whole value must match; no trailing newline.
- SM-PRIV-002 rewritten. The v0.3 wording ("a token whose body, after removing spaces, hyphens and
  underscores, is 13–19 digits") never defined "body" and missed `tok_card_4111111111111111`,
  dotted, slashed, no-break-spaced, zero-width-spaced and full-width forms. The new rule flags
  everything the old one did, plus those.

**v0.3 (2026-11-25)**
- Added SM-TOK-008: lowercase exactly as Python 3.13's `str.lower()`, from data measured from
  Python. .NET's own lowercasing differs from Python for the final sigma and for `İ`, so two golden
  merchant tokens failed; Edwin chose an exact match over ASCII-only lowercasing.
- SM-QNT-003 now rejects hours outside 0–23.
- Noted in §4 that only card values are normalized and that there is no `txn` tokenizer yet.
- Added OPEN-7 (amount → `amount_bin`), with the measured fallback-binning defect.

**v0.2 (2026-11-25)**
- Spec moved into README.md, which is now the specification.
- OPEN-1 resolved (Blob SFTP endpoint); OPEN-4 resolved (`edwest19/SecretModel`).
- Added Home mode (§1) so the service runs on Edwin's network before Azure: Kestrel requires the
  client certificate at the handshake, with local folders for models and journal.
- Added SM-AUTH-008 to SM-AUTH-011. SM-AUTH-004 now applies to Azure mode only.
- Added OPEN-5: the forged-header case for an *allowlisted* certificate depends on App Service
  behavior that has not been verified.
- SM-PRIV-006 is now enforced by an identifier-splitting test instead of a build-time analyzer. An
  analyzer needs packages that are not on the approved list.
- SM-STOR-002 now covers both stores; SM-STOR-004 applies to Azure mode only.
- SM-OPS-002 and SM-PS-004 now cover both modes.
- Added OPEN-6 (license).

**v0.1 (2026-09-13)**: first draft, written outside the repository.
