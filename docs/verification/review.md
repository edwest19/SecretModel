<!-- Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-12-01, from the design approved by Edwin West the same day (Task 12). The table's entries and the findings under "What the reviewers found" are the words of the independent reviewers, fresh Claude agents (Claude Opus 5.5); Claude assembled them, made the changes listed under "Changes after the review", and wrote the rest. Group 7 added 2026-12-01 (SCORE-003-b); group 8 added 2026-12-02 (PRIV-006-b); group 9 added 2026-12-03 (PRIV-006-e); groups 10 and 11 added 2026-12-03 (assertions that couldn't fail); groups 12 and 13 added 2026-12-03 (the tags that didn't fit); group 14 added 2026-12-04 (Hosting tests that couldn't catch their own fault); group 15 added 2026-12-04 (Storage and Journal tests that couldn't catch their own fault); group 16 added 2026-12-04 (Scoring and HMM tests that couldn't catch their own fault); group 17 added 2026-12-04 (Harness tests that couldn't catch their own fault); groups 20 and 21 added 2026-12-06 (the Hosting gaps group 14 left for later); group 22 added 2026-12-07 (the Scoring and HMM gaps group 16 left for later); group 23 added 2026-12-07 (the Harness gaps group 17 left for later); "Names and limits that stay" added 2026-12-07. AI-generated. -->

# Independent review of the tests

Whether a test's only assertion is text in the source (README SM-VER-002) is a judgment, so an
independent review makes it (README §12.1). This file is that review's record. `CoverageMatrixTests`
checks it in every test run: it must list every test method, each requirement's kind in the coverage
matrix must be the kinds given here to its tests, and SM-VER-002 may be marked met only while every
test is reviewed and none checks only text in the source (`docs/verification/README.md`).

## How it was done

- **When and where:** at `f89902e` on 2026-12-01, in Claude's cloud Linux workspace (Task 12).
- **Who:** five Claude agents (Claude Opus 5.5), one per group of test folders. Each started with a
  fresh context and the same brief, and none saw the others' work. A sixth, started the same way,
  reviewed the five SM-VER-002 tests that this review's pull request added.
- **Later:** a test added or changed after this review is reviewed the same way, by a fresh agent
  with the same brief and a copy made the same way, before its pull request is merged. Group 7
  reviewed `FraudScorerTests.ScoringUsesTheProfilesW_WhateverTheOptionsSay` at `931fa89`, after it
  changed for SCORE-003-b (#33). Group 8 reviewed the five `ForbiddenIdentifierTests` methods at
  `537a9fa`, after the scanner they rest on changed for PRIV-006-b (#34), and group 9 reviewed them
  again at `c4c1b0d`, after it changed for PRIV-006-e (#36). Group 10 reviewed the eight methods
  changed for assertions that couldn't fail at `696e194`, and group 11 the one of them changed again
  after group 10's finding, at `49050d2` (#37). Group 12 reviewed the twelve methods whose
  requirement tags changed for the tags that didn't fit, at `95b78fd`, and group 13 the one of them
  widened after group 12's finding, at `0ae0072` (#38). Group 14 reviewed the twelve methods changed
  for the Hosting tests that couldn't catch their own fault, at `ec3929b` (#39). Group 15 reviewed
  the six methods changed for the Storage and Journal tests that couldn't catch their own fault, at
  `694ab19` (#40). Group 16 reviewed the eight methods changed for the Scoring and HMM tests that
  couldn't catch their own fault, at `f8bbe5d` (#41). Group 17 reviewed the seven methods changed for the
  Harness tests that couldn't catch their own fault, at `86feab1` (#42). Group 18 reviewed the eight
  methods changed for the Verification and Privacy tests that couldn't catch their own fault, at
  `62eb3bb`, and group 19 the one of them changed again after group 18's sixth finding, at `9fdc0b0` (#43).
  Group 20 reviewed the five methods changed for the Hosting gaps that group 14 left for later, at
  `5b7f208`, and group 21 the one of them changed again after group 20's second finding, at `b5b1a4d`
  (#45). Group 22 reviewed the two methods changed for the Scoring and HMM gaps that group 16 left for
  later, at `9933832` (#46). Group 23 reviewed the two methods changed for the Harness gaps that group
  17 left for later, at `68ab806`.
- **What they saw:** a copy of the repository without its git history and without
  `docs/verification` (this file, the coverage matrix and the break records), so each decided a
  test's kind without seeing the matrix's. They didn't see the pull requests or the session notes.
  Each reports that it only read files and stayed in the copy; that can't be checked from here.
  Groups 12 and 14 each report one attempt to list a folder with Bash, which the brief doesn't
  allow; it was refused. Group 17's first agent found no list (Claude hadn't written it yet), reported
  one attempt to open `group-16.txt`, which didn't exist in its folder, and wrote nothing; a second
  fresh agent did the review.
- **What they decided for each test method:**
  - **Kind**, one or more of:
    - `behavior`: the test runs the code under test and checks what it does;
    - `known answer`: it also compares with fixed expected values from a named source independent of
      the code under test;
    - `source rule`: it reads source code as text instead of running it;
    - `inspection`: added after the review (below).
  - **Source text only:** `yes` if the test's only assertions check source code for the presence or
    absence of a substring; otherwise `no`.
  - **What it checks:** one line, in the reviewer's words.
  - **Other findings:** anything else wrong with a test, under "What the reviewers found".

| Group | Test folders | Methods |
|---|---|---|
| 1 | Hosting, EndToEnd | 95 |
| 2 | Journal, Text, Tokenization | 97 |
| 3 | Storage, Privacy | 91 |
| 4 | Scoring, Hmm, Features | 81 |
| 5 | Harness, Verification | 51 |
| 6 | Verification (the five SM-VER-002 tests) | 5 |
| 7 | Scoring (one test changed in #33) | 1 |
| 8 | Privacy (the five SM-PRIV-006 tests, scanner changed in #34) | 5 |
| 9 | Privacy (the five SM-PRIV-006 tests, scanner changed in #36) | 5 |
| 10 | Eight methods changed for assertions that couldn't fail (#37) | 8 |
| 11 | One of them, changed again after group 10 (#37) | 1 |
| 12 | Twelve methods whose requirement tags changed (#38) | 12 |
| 13 | One of them, widened after group 12 (#38) | 1 |
| 14 | Twelve methods changed for the Hosting tests that couldn't catch their own fault (#39) | 12 |
| 15 | Six methods changed for the Storage and Journal tests that couldn't catch their own fault (#40) | 6 |
| 16 | Eight methods changed for the Scoring and HMM tests that couldn't catch their own fault (#41) | 8 |
| 17 | Seven methods changed for the Harness tests that couldn't catch their own fault (#42) | 7 |
| 18 | Eight methods changed for the Verification and Privacy tests that couldn't catch their own fault (#43) | 8 |
| 19 | One of them, changed again after group 18 (#43) | 1 |
| 20 | Five methods changed for the Hosting gaps that group 14 left for later | 5 |
| 21 | One of them, changed again after group 20 | 1 |
| 22 | Two methods changed for the Scoring and HMM gaps that group 16 left for later | 2 |
| 23 | Two methods changed for the Harness gaps that group 17 left for later | 2 |

## Changes after the review

Edwin West's decisions, 2026-12-01:

- **A new kind, `inspection`:** the test inspects records, build output or types instead of running
  the code. The brief had no such kind, so the reviewers put these tests under `source rule`, each
  as a close call, while noting that they read no source text. They are recorded here as
  `inspection`: 13 tests: the 10 `CoverageMatrixTests` that were there before this review, both `VaultSecretTests`, and `JournalFileTests.TheResult_HoldsNoTextFromAQuarantinedLine`. `source rule` stays SM-PRIV-006's alone. The sixth reviewer's brief
  had `inspection`.
- **A card number in words:** in one of group 3's findings, the published Visa test card number is
  written in words, as the break records do.

Edwin West's decision, 2026-12-03:

- **The four scanner tests stay `source rule`:** `ForbiddenIdentifierTests.ForbiddenIdentifiers_AreFound`,
  `Hits_ReportTheirLineNumber`, `OtherWords_CommentsAndStrings_AreNotHits` and
  `UnsupportedRawStringLiteral_Throws`. Group 9 called them `behavior`, a close call (its first
  finding); groups 3 and 8 called them `source rule`. The brief's `behavior` means running code in
  `src/` or `tools/`, and the scanner these tests run is test code in `tests/`.

Edwin West's decision, 2026-12-06:

- **The README's error strings stay `behavior`:** `ServerScoreTests.ADamagedProfile_Is500_WithNoDetail_AndLoggedByTypeOnly`,
  `ServerTests.NoCertificate_Is401_WithoutRepeatingTheRequest` and `ServerTests.UnknownPath_Is404_WithoutRepeatingIt`.
  Group 20 called them `behavior, known answer`, a close call (its first finding), for the error
  bodies README §3.1 writes out. Groups 1 and 14 called the same strings `behavior`, because they are
  the rule itself rather than a computed answer, and group 21 chose `behavior` for the same kind of
  check. One rule for every test that checks them.

Edwin West's decision, 2026-12-07:

- **The names and limits below stay as they are, recorded here:** the findings about names that claim
  more than their test checks, and about limits by design, that no later pull request changed or
  settled ("Names and limits that stay", at the end of this file). SM-SCORE-005 gains the cold
  start's fraud score, and SM-SCORE-003 is reworded to what the code does (README v0.44).

The reviewers' other close calls stand as they decided them; their findings say why.

## The review

**Reviewed: 420 of 420.** Source text only: 0. Not reviewed: 0.

| Test | Kind | Source text only | What it checks |
|---|---|---|---|
| `AuditFileTests.AnEntry_RefusesAFileNameOutsideTheRules_WithoutRepeatingIt` | behavior | no | The Archived, Retry and Rejected factories throw ArgumentException (parameter `file`) for names that break the §8.2 rules (card numbers, a space, the wrong extension, empty), and the message never repeats the name. |
| `AuditFileTests.AnEntry_RefusesASha256ThatIsNot64LowercaseHex` | behavior | no | All four factories throw ArgumentException (parameter `sha256`) for a hash of length 0, 63 or 65, in uppercase, or not hex. |
| `AuditFileTests.QuarantinedLines_AreWrittenInLineOrder` | behavior, known answer | no | Quarantined lines given out of order are written sorted by line number. The expected bytes are line 1 of the example in docs/formats/audit-v1.md. |
| `AuditFileTests.Time_IsWrittenInUtc_ToTheSecond` | behavior, known answer | no | A time at UTC-5 with milliseconds is written in UTC with the fraction dropped. The expected bytes are line 4 of the docs/formats/audit-v1.md example. |
| `AuditFileTests.Write_MatchesTheDocumentedBytes` | behavior, known answer | no | Entries with all four outcomes are written exactly as the docs/formats/audit-v1.md example, with its 824-byte length and its SHA-256 (computed with Python, as the document says). |
| `BlobAuditLogTests.AMissingContainer_IsAnError_ReportedByTheRead_BeforeAnyWrite` | behavior | no | An append to a log in a container that doesn't exist throws ContainerNotFound from the read, and no upload is tried. |
| `BlobAuditLogTests.AnAppendAfterTheLogWasRemoved_FailsLoudly_AndRecreatesNothing` | behavior | no | If the log blob is deleted between the append's read and its write, the append throws a conflict with the "changed or removed" message and no blob is recreated. |
| `BlobAuditLogTests.AnAppendThatLostARace_FailsLoudly_AndDropsNoOtherWritersLine` | behavior, known answer | no | If another writer appends between this append's read and write, this append throws a conflict and the blob holds exactly the first line and the other writer's line. The expected lines are the example in docs/formats/audit-v1.md (AuditFileTests.DocumentedLines). |
| `BlobAuditLogTests.AnAppendThatLostTheRaceToStartTheLog_FailsLoudly_AndLeavesTheWinnersLine` | behavior, known answer | no | If another writer creates the log between this first append's read and write, this append throws the "started at the same time" conflict and the blob holds only the winner's line, which is the docs/formats/audit-v1.md example line. |
| `BlobAuditLogTests.AnEmptyClientId_IsRejected_AndNothingIsWritten` | behavior | no | An empty or blank client id makes the append throw ArgumentException for clientId, and the container stays empty. |
| `BlobAuditLogTests.Append_AddsOneLinePerEntry_InOneBlobNamedFromTheClientHashOnly` | behavior, known answer | no | Four appends for "abc" make one blob, {SHA-256("abc")}/audit.jsonl, holding the four documented lines with content type application/x-ndjson. The hash is the FIPS 180-2 vector (cited) and the lines are the docs/formats/audit-v1.md example. |
| `BlobAuditLogTests.TheIngestor_StoresTheSameBytes_OnTheAzureStores_AsOnTheHomeStores` | behavior | no | Ingests one synthetic 17-line journal into the Home stores and into the Azure stores (Azurite), then checks that exactly three blobs exist and that the profile, history and audit-log bytes match the Home files byte for byte. A hand-written substring confirms the audit line says archived, 16 records, line 17 blank and 1 card trained. |
| `BlobAuditLogTests.TwoClients_HaveSeparateLogs` | behavior, known answer | no | Appends for two clients through two instances go to two different blobs, each holding only its own client's lines in order. The lines come from docs/formats/audit-v1.md. |
| `BlobHistoryStoreTests.ADamagedHistoryBlob_IsReported_NotTreatedAsMissing` | behavior | no | A history blob overwritten with truncated JSON makes GetAsync throw InvalidDataException instead of returning null. |
| `BlobHistoryStoreTests.AMissingContainer_IsAnError_NotAMissingHistory` | behavior | no | BlobHistoryStore.GetAsync and PutAsync on a container that does not exist both throw RequestFailedException with ContainerNotFound: the read does not return null and the write does not create the container. |
| `BlobHistoryStoreTests.ConcurrentInstances_FromTheSameVersion_ExactlyOneWins_EveryRound` | behavior | no | Over 10 rounds, 8 separate instances write from the same ETag at once. Each round exactly one wins, and the stored version and bytes are the winner's. |
| `BlobHistoryStoreTests.Get_ReadsTheDocumentedHistory_WithItsETag` | behavior, known answer | no | A blob holding the documented history JSON reads back as the documented seq and symbols, with the blob's ETag as the version. The values come from docs/formats/history-v1.md. |
| `BlobHistoryStoreTests.Get_WhenNothingIsStored_ReturnsNull` | behavior | no | Reading a card that has no history blob returns null. |
| `BlobHistoryStoreTests.NoInProcessState_EachInstanceSeesTheOthersWrites` | behavior | no | The second instance reads the first's version, and the first then reads the second's newer version and symbols. |
| `BlobHistoryStoreTests.Put_ToCreate_FailsWhenAHistoryIsAlreadyStored_AndLeavesItUnchanged` | behavior | no | A create (no version) over an existing history throws a conflict with the fixed message, and the stored version and first symbol don't change. |
| `BlobHistoryStoreTests.Put_WithAStaleVersion_Fails_AndLeavesTheNewerHistoryUnchanged` | behavior | no | A write that names an old ETag throws a conflict, and the newer version and symbols stay. |
| `BlobHistoryStoreTests.Put_WithAVersion_FailsWhenNothingIsStored` | behavior | no | After the blob is deleted, a write that names its old ETag throws a conflict and nothing is recreated. |
| `BlobHistoryStoreTests.Put_WritesOneBlob_NamedFromTheKeyOnly` | behavior, known answer | no | A put writes one blob, {SHA-256("abc")}/{customer}/{card}.history.json, holding the documented JSON with application/json, and returns the blob's ETag. The hash is FIPS 180-2 (cited) and the JSON is from docs/formats/history-v1.md. |
| `BlobHistoryStoreTests.TheHistory_SitsNextToTheProfile_AsASeparateBlobWithItsOwnVersion` | behavior | no | History and profile are two blobs in the same folder. Writing the history leaves the profile's version unchanged, and writing the profile leaves the history's content unchanged. |
| `BlobHistoryStoreTests.TwoClients_WithTheSameTokens_NeverSeeOrChangeEachOthersHistory` | behavior | no | With the same tokens, two clients get separate blobs. B can't see A's history, and B's write leaves A's version and symbols unchanged. |
| `BlobJournalSourceTests.Ingestor_ArchivesTheDocumentedJournal_WithTheDocumentedAuditLine` | behavior, known answer | no | Ingesting the documented journal through the Blob source archives it byte for byte, writes the documented audit line and stores the beef card's seqs 2 and 999999999999. The journal and line come from docs/formats/journal-v1.md and audit-v1.md. |
| `BlobJournalSourceTests.Ingestor_KeepsAFileForRetry_WhenACardCannotBeSaved_AndArchivesItOnTheNextRun` | behavior | no | When one card's history can't be saved, the file stays unchanged (same ETag) with a retry audit line. The next run archives it and counts only the failed card's 2 transactions as new. |
| `BlobJournalSourceTests.Ingestor_QuarantinesARejectedFileUnchanged_AndAFileWithABadNameAsItsSha256` | behavior | no | A file holding a spaced card number is quarantined unchanged as rejected at line 1. A file with a card number in its name is quarantined unread under its SHA-256. The two audit lines match exactly, and only the audit log is stored. |
| `BlobJournalSourceTests.Ingestor_TakesTheClientFromTheFolder_AndKeepsClientsApart` | behavior, known answer | no | The same journal in two client folders is archived and stored under each client's own hash, and a folder named like a card number is left alone. Each client's audit log equals the documented line from docs/formats/audit-v1.md. |
| `BlobJournalSourceTests.List_GivesOnlyJsonlBlobsDirectlyInEachClientFolder_InOrdinalOrder_WithTheirETags` | behavior | no | BlobJournalSource.ListAsync returns only `*.jsonl` blobs that sit directly in a client folder. It skips `.part`, `.JSONL`, archive/, quarantine/, deeper folders and root-level blobs, sorts in ordinal order (B before a) and carries each blob's upload ETag. It gives the same result when the listing comes back reversed. |
| `BlobJournalSourceTests.List_SkipsDirectoryEntries_ButNotEmptyFiles` | behavior | no | A zero-length blob marked hdi_isfolder ("true" or "True") isn't listed, but an empty .jsonl file is. |
| `BlobJournalSourceTests.List_SortsClientsAndFilesByName_WhateverOrderTheListingComesIn` | behavior | no | With a container whose listings come back reversed, clients and files are still returned in name order. |
| `BlobJournalSourceTests.Move_CopiesTheFileUnchanged_AndDeletesTheOriginal` | behavior | no | A move to archive or quarantine writes the same bytes under the new name, removes the original, and leaves nothing waiting. |
| `BlobJournalSourceTests.Move_OfAFileChangedSinceItWasListed_MovesNothing` | behavior | no | Moving a file that was replaced after it was listed throws IOException and leaves only the replacement, in place. |
| `BlobJournalSourceTests.Move_ToATakenName_UsesTheLowestFreeNumber_AndOverwritesNothing` | behavior | no | With day1 and day1.2 already taken, two moves get day1.1 and day1.3, and all four keep their contents. |
| `BlobJournalSourceTests.Move_WhenTheClientReplacesOrRemovesTheFileBeforeTheDelete_KeepsTheCopyAndAnyNewFile` | behavior | no | If the original is replaced or removed between the copy and the delete, the move still succeeds, the archive holds what was read, and any replacement stays in place. |
| `BlobJournalSourceTests.Read_GivesTheListedVersion` | behavior | no | ReadAsync returns the blob's exact bytes (CRLF kept) and sends exactly one GET, with If-Match set to the version that the listing gave. A pipeline policy records the If-Match header. |
| `BlobJournalSourceTests.Read_OfAFileChangedOrRemovedSinceItWasListed_FailsWithoutNamingIt` | behavior | no | Reading a listed file that was then replaced or deleted throws IOException with a fixed message that names no file and carries no inner exception. |
| `BlobModelStoreTests.ADamagedProfileBlob_IsReported_NotTreatedAsMissing` | behavior | no | After a stored profile blob is overwritten with truncated JSON, BlobModelStore.GetAsync throws InvalidDataException and does not return null. |
| `BlobModelStoreTests.AMissingContainer_IsAnError_NotAMissingProfile` | behavior | no | BlobModelStore.GetAsync and PutAsync on a container that does not exist both throw RequestFailedException with ContainerNotFound, not null and not an auto-created container. |
| `BlobModelStoreTests.ANewInstance_AsAfterARestart_ScoresEverySymbolIdentically` | behavior | no | A profile read back by a new instance scores all 512 symbols bit-identically to the original in-memory profile. |
| `BlobModelStoreTests.ConcurrentInstances_FromTheSameVersion_ExactlyOneWins_EveryRound` | behavior | no | 8 instances write from the same ETag for 10 rounds. Each round exactly one wins, and the stored version and bytes are the winner's. |
| `BlobModelStoreTests.Get_WhenNothingIsStored_ReturnsNull` | behavior | no | BlobModelStore.GetAsync returns null for a key with no blob in an existing container. |
| `BlobModelStoreTests.NoInProcessState_EachInstanceSeesTheOthersWrites` | behavior | no | Each of two instances reads the other's latest version and content. |
| `BlobModelStoreTests.Put_ToCreate_FailsWhenAProfileIsAlreadyStored_AndLeavesItUnchanged` | behavior | no | A create over an existing profile throws a conflict with the fixed message, and the stored version and baseline stay. |
| `BlobModelStoreTests.Put_WithAStaleVersion_Fails_AndLeavesTheNewerProfileUnchanged` | behavior | no | A write that names an old ETag throws a conflict, and the newer profile stays. |
| `BlobModelStoreTests.Put_WithAVersion_FailsWhenNothingIsStored` | behavior | no | After the blob is deleted, a write that names its old ETag throws a conflict and nothing is recreated. |
| `BlobModelStoreTests.Put_WritesOneBlob_NamedFromTheKeyOnly` | behavior | no | A put writes one blob, {SHA-256("abc")}/{customer}/{card}.profile.json, holding CardProfileFile.Write's bytes with application/json, and returns the ETag as the version. |
| `BlobModelStoreTests.Readers_DuringWrites_AlwaysSeeAWholeProfile` | behavior | no | While one instance alternates between two profiles at least 200 times, a reader in another instance always gets one of the two whole profiles, never null or a mix. |
| `BlobModelStoreTests.TheModelAndItsLikelihoodHistory_AreInTheOneBlob` | behavior | no | A stored real profile is a single blob, and its decoded model, baseline and state-before match the original exactly. |
| `BlobModelStoreTests.TwoClients_WithTheSameTokens_NeverSeeOrChangeEachOthersProfile` | behavior | no | With the same tokens, two clients get separate blobs. B can't see A's profile, and B's write leaves A's unchanged. |
| `CardHistoryFileTests.ANewHistory_KeepsItsOwnCopy` | behavior | no | CardHistory copies its input arrays: changing them afterwards leaves Seq and Symbols as they were. |
| `CardHistoryFileTests.ANewHistory_ThatBreaksARule_IsRefused` | behavior | no | The CardHistory constructor throws ArgumentException for an empty history, unequal lengths, seq out of order or repeated, seq outside 0 to 999,999,999,999, and symbols outside 0 to 511. |
| `CardHistoryFileTests.Read_AFileThatBreaksTheFormat_IsRejected` | behavior | no | CardHistoryFile.Read throws InvalidDataException for 36 malformed files (bad JSON, BOM, trailing text, missing, extra, reordered or repeated properties, wrong format or version, numbers that are not plain digits or out of range, empty or unequal arrays); only the exception type is checked. |
| `CardHistoryFileTests.Read_TheDocumentedBytes_GivesTheDocumentedHistory` | behavior, known answer | no | Reading the example in docs/formats/history-v1.md gives seq 0, 1, 5, 999999999999 and symbols 57, 0, 3, 511, the values that document gives. |
| `CardHistoryFileTests.WriteThenRead_GivesTheSameHistory_AndTheSameBytes` | behavior | no | Histories of 1, 2, 100 and 5000 random entries come back unchanged from Write then Read, and writing them again gives the same bytes. |
| `CardHistoryFileTests.Write_MatchesTheDocumentedBytes` | behavior, known answer | no | Writing the documented history gives the exact 94-byte JSON and the SHA-256 in docs/formats/history-v1.md (computed there with Python). |
| `CardProfileFileTests.File_HoldsOnlySymbolsCountsAndModelParameters` | behavior | no | Writes a real W = 4 profile with `CardProfileFile.Write` and checks that the JSON has exactly the nine profile properties and seven model properties, in order. It also checks that each property holds the profile's own value (window, history count, recent and seen symbols from 0 to 511, state_before, baseline, and the model as `HmmModelFile` writes it), and that the only strings are the two format names, with everything else a number (SM-PRIV-003). |
| `CardProfileFileTests.Read_RejectsAProfileThatBreaksARule` | behavior | no | 26 one-place edits of the documented example (format, version, property set or order, window, history, recent, state_before, seen, baseline, nested model) each throw InvalidDataException with the expected message text. |
| `CardProfileFileTests.Read_RejectsFilesThatAreNotAProfileObject` | behavior | no | Invalid JSON and a JSON array are refused with InvalidDataException and their exact messages. |
| `CardProfileFileTests.Read_TheDocumentedBytes_GivesTheDocumentedProfile` | behavior, known answer | no | Reading the docs/formats/profile-v1.md example gives that document's window, history, recent, state_before, seen, baseline and model, bit for bit. |
| `CardProfileFileTests.RoundTrip_OfARealProfile_IsBitExact_AndScoresEverySymbolIdentically` | behavior | no | Synthetic-shopper profiles with W = 1 and W = 4 come back bit-exact from Write then Read, write the same bytes again, and score all 512 symbols identically in every result field. |
| `CardProfileFileTests.Write_MatchesTheDocumentedBytes` | behavior, known answer | no | Writing the documented profile gives exactly the 295-byte JSON in docs/formats/profile-v1.md. |
| `CardProfileTests.Defaults_AreTheMeasuredSettings` | behavior | no | ScoringOptions defaults are W 1, feature backoff, lambda 0.3, mu 0.01, holdout 0.33, alpha 0.05 and thresholds 0.3 and 0.7, as README section 7 states. |
| `CardProfileTests.FeatureBackoff_IsADistribution_ForEveryState` | behavior, known answer | no | CardProfile.FeatureBackoff sums to 1 and is positive for every state of a real profile, the smoothed rows sum to 1, and a one-hot state gives the exact products of 0.99 + 0.01/size and 0.01/size. Expected values are worked out by hand from the README SM-SCORE-013 formula (mu = 0.01, feature sizes 8, 8, 4, 2). |
| `CardProfileTests.Model_IsTrainedOnTheOlderPartOnly` | behavior | no | CardProfile.Build's model is bit-identical to a model trained on only the oldest 101 of 150 symbols and then smoothed, and the baseline is exactly the sorted per-step log-likelihoods of the 49 held-out transactions. The expected model and baseline are computed with the same code (CreateRandom, Train, Smooth, StepLogLikelihoods). |
| `CardProfileTests.Options_RejectInvalidSmoothingAndHoldout` | behavior | no | Validate rejects lambda 0 with data held out, lambda 1, holdout 1, mu 0, feature backoff with 256 symbols, alpha 0 and W 0, and accepts lambda 0 with no holdout and uniform backoff with 256 symbols. |
| `CardProfileTests.SmoothedEmissions_AreTheDocumentedMixture` | behavior | no | Trains an HMM on the first 101 of 150 synthetic transactions, runs `CardProfile.Smooth`, and checks that every emission equals 0.7 x trained + 0.3 x the feature backoff (mu 0.01), within 1e-15. The test recomputes the backoff from the README text of SM-SCORE-013. It also checks that pi and every transition stay unchanged. |
| `CardProfileTests.TooShortAHistory_IsRejected_AtTheDocumentedMinimum` | behavior, known answer | no | The default minimum history is 14 (worked out in the test's comment from holdout 0.33 and the 10-transaction training minimum, and stated in README section 8.2); Build accepts 14 and refuses 13; the minimum is 10 with no holdout and 12 with W 12. |
| `CardProfileTests.UnseenCombinationOfHabitualFeatures_IsMorePlausibleThanUnusualFeatures` | behavior | no | After a habitual history, an unseen combination of habitual features gets a window log-likelihood more than 3 above a large night-time online ATM symbol. |
| `CardProfileTests.WithNothingHeldOut_EveryWindowOfTheHistoryIsInTheBaseline` | behavior | no | With no holdout and W 4, an 80-symbol history gives 77 baseline windows (the count only). |
| `CertificateSetTests.Problem_IsNoneForANewOrEmptyFolderOutsideARepository` | behavior | no | The TestCerts tool reports no problem for a new folder or an empty one outside any git repository. |
| `CertificateSetTests.Problem_NeedsAPassword` | behavior | no | A null or empty password gives the exact "Set SECRETMODEL_CERT_PASSWORD first" message. |
| `CertificateSetTests.Problem_RefusesABadClientId_WithoutRepeatingIt` | behavior | no | A client id that breaks the client-id rule (card number, space, path, empty) gives one fixed message that does not contain the id. |
| `CertificateSetTests.Problem_RefusesAFolderInsideAGitRepository` | behavior | no | A target folder at or below a folder holding a `.git` folder or `.git` file is refused with the fixed message. |
| `CertificateSetTests.Problem_RefusesAFolderThatIsNotEmpty` | behavior | no | A folder that already holds something is refused with the fixed message. |
| `CertificateSetTests.Write_MakesAnAuthorityAServerAndClientsTheValidatorAccepts` | behavior, known answer | no | Runs `CertificateSet.Write` and checks the six files, the authority's subject, the server certificate's CN, DNS and IP names, one-year validity and chain to `ca.cer`, and that each client certificate has a key, matches its `.cer`, is accepted by `ClientCertificateValidator` with its own CN as client id, and is printed with its thumbprint; the file names, `CN=SecretModel Test CA`, the server names and the validity come from README §3.1. |
| `ClientCertificateValidatorTests.Check_AcceptsAnAllowlistedCertificateFromTheAuthority_AsItsCommonName` | behavior | no | An allowlisted, authority-issued, currently valid certificate is accepted with its CN as the client id and no rejection. |
| `ClientCertificateValidatorTests.Check_AcceptsTheLongestClientId` | behavior | no | A 64-character CN is accepted as the client id and a 65-character one is refused as NotAClientId. |
| `ClientCertificateValidatorTests.Check_MatchesAThumbprintWrittenInLowercase` | behavior | no | An allowlist entry written in lowercase hex matches the certificate's uppercase SHA-256 thumbprint. |
| `ClientCertificateValidatorTests.Check_NeedsExactlyOneCommonNameOnItsOwn` | behavior | no | Subjects with no CN, two CNs, a CN inside a multi-valued RDN, or a multi-valued RDN beside the CN are refused as NotAClientId. |
| `ClientCertificateValidatorTests.Check_RefusesACertificateNotOnTheAllowlist` | behavior | no | A certificate whose thumbprint is not allowlisted is refused as NotOnAllowlist, with no client id. |
| `ClientCertificateValidatorTests.Check_RefusesACertificateOnceItsAuthorityHasExpired` | behavior | no | A certificate valid now but issued by an authority that has expired is refused as OutsideValidity, and is accepted at a time when both were valid. |
| `ClientCertificateValidatorTests.Check_RefusesACertificateTheAuthorityDidNotIssue` | behavior | no | Allowlisted certificates issued by another authority, or self-signed, are refused as NotIssuedByTheAuthority. |
| `ClientCertificateValidatorTests.Check_RefusesACommonNameThatIsNotAClientId` | behavior | no | CNs that break the client-id rule (16-digit card number, space, slash, leading hyphen, non-ASCII letter) are refused as NotAClientId. |
| `ClientCertificateValidatorTests.Check_RefusesTheAuthorityItself_EvenWhenItsNameIsAClientId` | behavior | no | The allowlisted authority certificate itself, named CN=client-z, is refused as NotIssuedByTheAuthority. |
| `ClientCertificateValidatorTests.Check_ValidityIncludesBothEnds_ToTheSecond` | behavior | no | A certificate is accepted exactly at NotBefore and at NotAfter and refused as OutsideValidity one second outside either end. |
| `ClientTokenizerTests.CardSpacesAndHyphens_AreRemovedBeforeHashing` | behavior | no | Card values grouped with spaces and hyphens give the same token as the plain 16 digits. |
| `ClientTokenizerTests.CustomerIds_AreNotNormalized` | behavior | no | Customer ids that differ only by a space or by case give different tokens. |
| `ClientTokenizerTests.DifferentSecret_GivesADifferentToken` | behavior | no | Two different secrets give different card, customer and merchant tokens for the same input. |
| `ClientTokenizerTests.SameInputInDifferentDomains_GivesDifferentHashes` | behavior | no | The 24-hex part differs between the card, cus and merch tokens of one input, so the domain must be part of the HMAC input. |
| `ClientTokenizerTests.SameSecretAndInput_GiveTheSameToken_AcrossInstances` | behavior | no | Two tokenizers built from copies of one secret give identical tokens in all three domains. |
| `ClientTokenizerTests.SecretOfExactly32Bytes_IsAccepted_AndNullIsRejected` | behavior | no | A 32-byte secret is accepted, and a null secret throws ArgumentNullException. |
| `ClientTokenizerTests.SecretShorterThan32Bytes_IsRejected` | behavior | no | Secrets of 0, 1 and 31 bytes throw ArgumentException at construction. |
| `ClientTokenizerTests.TextThatCannotBeEncoded_IsRejected_AsInTheReference` | behavior | no | An input with a lone surrogate throws EncoderFallbackException in all three domains. |
| `ClientTokenizerTests.Token_IsDomainPrefixPlusFirst24HexOfHmacSha256` | behavior | no | Each token equals `tok_{domain}_` plus the first 24 hex of HMAC-SHA256(secret, domain:value), recomputed in the test with .NET's HMACSHA256, and matches the token pattern. |
| `ClientTokenizerTests.Tokens_MatchThePythonReferenceGoldenVectors` | behavior, known answer | no | All 24 card, customer and merchant tokens equal GoldenVectors/tokenizer.json, which tools/golden/generate_golden_vectors.py made by running reference/python/client/tokenizer.py. |
| `ConditionalLikelihoodTests.ContinuingFromTheFilteredState_GivesTheSameStepsAsTheWholeSequence` | behavior | no | Steps scored from FilterState of a prefix equal the whole sequence's steps within 1e-12 at four split points. |
| `ConditionalLikelihoodTests.FilteredState_IsADistribution_AndRejectsImpossibleSequences` | behavior | no | FilterState gives a non-negative 5-state distribution summing to 1, throws InvalidOperationException after an impossible sequence, and steps from an impossible one onward are negative infinity. |
| `ConditionalLikelihoodTests.FirstStep_IsTheMarginalProbabilityOfTheFirstSymbol` | behavior, known answer | no | The first step's log-likelihood for symbol 0 is log 0.34375, worked out exactly in the test's comment from the golden fixture's pi and b in hmm.json. |
| `ConditionalLikelihoodTests.Steps_SumToTheLogLikelihood_AndMatchTheExactFixture` | behavior, known answer | no | StepLogLikelihoods on the 3-state fixture gives one step per observation, sums to the golden log-likelihood and to LogLikelihood, and each step equals the difference of logs of consecutive exact prefix probabilities. Expected values come from GoldenVectors/hmm.json, made by tools/golden/generate_hmm_vectors.py by enumerating every state path in exact fractions. |
| `ConditionalLikelihoodTests.ViterbiFromAFilteredState_StartsFromOneTransitionOnward` | behavior | no | With alternating certain transitions, Viterbi from a known prior state starts one transition later, and a prior that is not a distribution or has the wrong length throws ArgumentException. |
| `CoverageMatrixTests.AMetRequirement_HasTestsAKind_AndThePullRequestsThatAddedThem` | inspection | no | Every matrix row marked Met or Met (Home mode) has a kind, a non-empty well-formed "Added in" list, and tests (or only the CI record kind with a "CI run N" note). |
| `CoverageMatrixTests.EachRequirementsKind_IsTheKindsTheReviewGaveItsTests` | inspection | no | Reads coverage-matrix.md and review.md: only the SM-VER-002 row may have the kind "review", and for each row whose tests are all reviewed, the row's kinds (leaving out "CI record" and "review") must equal, in the fixed order, all the kinds the review gave that row's tests. |
| `CoverageMatrixTests.EachRowsFreshBreaks_AreItsRecordedBreaks_AndAMetRowsFailedOneOfItsTests` | inspection | no | Each row's "Fresh break" cell equals the break IDs break-run.json records for that requirement, and each met row (not CI record) has a recorded break whose failed tests include one of the row's tests. |
| `CoverageMatrixTests.EachRowsTests_AreExactlyTheTestMethodsCarryingItsId` | inspection | no | Each coverage-matrix row lists exactly, in ordinal order, the test methods that carry its requirement ID as a TestCategory (method, class or assembly), found by reflection over the test assembly. |
| `CoverageMatrixTests.EveryCell_HoldsOneOfItsAllowedValues` | inspection | no | Each matrix row's Status and Kind are from the allowed lists, only SM-PRIV-006 has kind source rule, Added in is empty or a PR list, and Not met or Met (Home mode) rows have a note. |
| `CoverageMatrixTests.EveryRecordedBreak_IsInTheBreakList_BuiltAndFailedATest` | inspection | no | breaks.json IDs are unique and name README requirements and were all run; every recorded run's baseline passed; every recorded break matches the list, has a run at its commit, is recorded as built and as failing at least one test. |
| `CoverageMatrixTests.EveryRequirementInTheReadme_HasOneRow_InTheReadmesOrder` | inspection | no | The README defines each SM- ID once, and the matrix has exactly one row per README ID, in the README's order. |
| `CoverageMatrixTests.EveryReviewEntry_HoldsAllowedValues_AndAReviewedOneSaysWhatItChecks` | inspection | no | Reads docs/verification/review.md (and test categories by reflection) and checks each entry: a "not reviewed" entry has empty other cells; a reviewed entry has one or more of the four test kinds, unrepeated and in the set order, "yes" or "no" for source text only, the kind "source rule" alone when source text only is "yes", a non-empty "What it checks", and "source rule" only on a test carrying SM-PRIV-006. |
| `CoverageMatrixTests.EveryTestCategory_IsARequirementInTheReadme` | inspection | no | Every TestCategory found by reflection on any test method is a requirement ID defined in a README table. |
| `CoverageMatrixTests.EveryTestNamedInTheRecord_StillExists` | inspection | no | Every test name in break-run.json's failed_tests is a test method that still exists in the assembly. |
| `CoverageMatrixTests.EveryTestWithoutARequirementId_IsListed_WithASectionOfTheReadme` | inspection | no | The matrix's untagged-test table lists exactly the test methods with no category, in ordinal order, each with a README section number that exists as a heading. |
| `CoverageMatrixTests.SmVer002_IsMetOnlyWhenEveryTestIsReviewed_AndNoneChecksOnlySourceText` | inspection | no | If the matrix marks SM-VER-002 as anything but "Not met", no review entry may be "not reviewed" or have source text only "yes", and the row's kind must include "review". |
| `CoverageMatrixTests.TheReview_ListsEveryTestMethod_OnceInOrdinalOrder` | inspection | no | The test names in review.md must be exactly the TestMethod methods that reflection finds in the test assembly (as Class.Method), each listed once, in ordinal order. |
| `CoverageMatrixTests.TheReviewsSummary_CountsItsEntries` | inspection | no | review.md must have exactly one line starting with "**Reviewed: ", and that line must give the reviewed, total, source-text-only "yes" and not-reviewed counts worked out from the review's own table. |
| `CoverageMatrixTests.TheSummary_CountsTheRows` | inspection | no | The matrix has exactly one "**Met: ...**" summary line and its Met, Home-mode-only and Not met counts match the rows. |
| `FileAuditLogTests.AnEmptyClientId_IsRejected` | behavior | no | An empty or blank client id makes the append throw ArgumentException for clientId, and nothing is created under the root. |
| `FileAuditLogTests.Append_AddsOneLinePerEntry_AtThePathFromTheClientHashOnly` | behavior, known answer | no | Four appends for "abc" make one file, {root}/{SHA-256("abc")}/audit.jsonl, holding the four documented lines, and nothing else under the root. The hash is FIPS 180-2 (cited) and the lines are from docs/formats/audit-v1.md. |
| `FileAuditLogTests.TwoClients_HaveSeparateLogs` | behavior, known answer | no | Two clients' entries go to two different files, each holding only its own lines in order. The lines come from docs/formats/audit-v1.md. |
| `FileHistoryStoreTests.ADamagedHistoryFile_IsReported_NotTreatedAsMissing` | behavior | no | A history file overwritten with truncated JSON makes GetAsync throw InvalidDataException. |
| `FileHistoryStoreTests.ConcurrentWriters_FromTheSameVersion_ExactlyOneWins_EveryRound` | behavior | no | 8 store objects write from the same version for 10 rounds. Each round exactly one wins and its bytes and version are stored, and at the end only the history and its lock file remain. |
| `FileHistoryStoreTests.Get_WhenNothingIsStored_ReturnsNull` | behavior | no | Reading a card that has no history file returns null. |
| `FileHistoryStoreTests.NoInProcessState_EachStoreSeesTheOthersWrites` | behavior | no | Each of two store objects reads the other's latest version and symbols. |
| `FileHistoryStoreTests.Put_ToCreate_FailsWhenAHistoryIsAlreadyStored_AndLeavesItUnchanged` | behavior | no | A create over an existing history throws a conflict with the fixed message, and the history doesn't change. |
| `FileHistoryStoreTests.Put_WithAStaleVersion_Fails_AndLeavesTheNewerHistoryUnchanged` | behavior | no | A write that names an old version throws a conflict, and the newer history stays. |
| `FileHistoryStoreTests.Put_WithAVersion_FailsWhenNothingIsStored` | behavior | no | A write that names a version when no file exists throws "No history is stored ..." and creates nothing. |
| `FileHistoryStoreTests.Put_WritesTheHistoryFile_AtThePathFromTheKeyOnly` | behavior, known answer | no | A put writes the documented JSON at {root}/{SHA-256("abc")}/{customer}/{card}.history.json and returns the file's SHA-256 as the version. Only that file and an empty lock exist afterwards. The hash is FIPS 180-2 (cited) and the JSON is from docs/formats/history-v1.md. |
| `FileHistoryStoreTests.TheHistory_SitsNextToTheProfile_AsASeparateFileWithItsOwnVersionAndLock` | behavior | no | History and profile are separate files with separate locks in one folder, and writing either one leaves the other unchanged. |
| `FileHistoryStoreTests.TwoClients_WithTheSameTokens_NeverSeeOrChangeEachOthersHistory` | behavior | no | With the same tokens, two clients get separate paths and folders, can't see each other's history and don't change it. |
| `FileModelStoreTests.ADamagedProfileFile_IsReported_NotTreatedAsMissing` | behavior | no | After a stored profile file is overwritten with truncated JSON, FileModelStore.GetAsync throws InvalidDataException and does not return null. |
| `FileModelStoreTests.ANewStore_AsAfterARestart_ScoresEverySymbolIdentically` | behavior | no | A profile read back by a new store object scores all 512 symbols bit-identically to the original. |
| `FileModelStoreTests.ConcurrentWriters_FromTheSameVersion_ExactlyOneWins_EveryRound` | behavior | no | 8 store objects write from the same version for 10 rounds. Each round exactly one wins with its bytes stored, and no temporary files are left. |
| `FileModelStoreTests.Get_WhenNothingIsStored_ReturnsNull` | behavior | no | FileModelStore.GetAsync returns null for a key that has no file under an empty root. |
| `FileModelStoreTests.NoInProcessState_EachStoreSeesTheOthersWrites` | behavior | no | Each of two store objects reads the other's latest version and baseline. |
| `FileModelStoreTests.Put_ToCreate_FailsWhenAProfileIsAlreadyStored_AndLeavesItUnchanged` | behavior | no | A create over an existing profile throws a conflict with the fixed message, and the stored version (the content hash) doesn't change. |
| `FileModelStoreTests.Put_WithAStaleVersion_Fails_AndLeavesTheNewerProfileUnchanged` | behavior | no | A write that names an old version throws a conflict, and the newer profile stays. |
| `FileModelStoreTests.Put_WithAVersion_FailsWhenNothingIsStored` | behavior | no | A write that names a version when no file exists throws "No profile is stored ..." and creates nothing. |
| `FileModelStoreTests.Put_WritesTheProfileFile_AtThePathFromTheKeyOnly` | behavior | no | A put writes CardProfileFile.Write's bytes at {root}/{SHA-256("abc")}/{customer}/{card}.profile.json and returns their SHA-256. Only the profile and an empty lock exist afterwards. |
| `FileModelStoreTests.Readers_DuringWrites_AlwaysSeeAWholeProfile` | behavior | no | While a writer alternates between two profiles, every read through a second store gives one of the two whole profiles (matched by SHA-256), never null or a mix. |
| `FileModelStoreTests.TheModelAndItsLikelihoodHistory_AreInTheOneFile` | behavior | no | The profile file alone decodes to the original model, baseline and state-before. |
| `FileModelStoreTests.TwoClients_WithTheSameTokens_NeverSeeOrChangeEachOthersProfile` | behavior | no | With the same tokens, two clients get separate paths and folders, can't see each other's profile and don't change it. |
| `FolderJournalSourceTests.List_GivesOnlyJsonlFilesDirectlyInEachClientFolder_InOrdinalOrder` | behavior | no | ListAsync gives only files ending exactly in .jsonl directly in a client folder (not in subfolders, archive, quarantine or the root, and not .part, .tmp or .JSONL), by folder and then ordinal name. |
| `FolderJournalSourceTests.List_NeverGivesALink_EvenOneToAnotherClientsFile` | behavior | no | Absolute and relative symlinks named .jsonl that point into another client's folder are not listed, while real files are. |
| `FolderJournalSourceTests.Move_CreatesTheFolder_AndMovesTheFileUnchanged` | behavior | no | ReadAsync gives the file's bytes. MoveAsync creates archive/, moves the bytes unchanged and returns the name used, and the file is no longer listed. |
| `FolderJournalSourceTests.Move_IntoAFolderThatIsALink_IsRefused_AndMovesNothing` | behavior | no | When archive/ or quarantine/ is a link to another client's folder, MoveAsync throws an IOException that names no file. The file stays and the other folder stays empty. |
| `FolderJournalSourceTests.Move_ToAQuarantine_UnderAnotherName` | behavior | no | A file moves into quarantine/ under the new name it is given, with its content. |
| `FolderJournalSourceTests.Move_ToATakenName_UsesTheLowestFreeNumber_AndOverwritesNothing` | behavior | no | With day1 and day1.2 already taken, the moves get day1.1 and then day1.3, and all four files keep their own content. |
| `ForbiddenIdentifierTests.ForbiddenIdentifiers_AreFound` | source rule | no | Runs the word-splitting scanner (`ForbiddenIdentifierScanner`) on 50 C# snippets (plain, camel, snake and capital forms, plurals, names declared in interpolation holes, names after numbers, `#define`/`#undef`/`#if`/`#elif` symbols, Unicode escapes, a zero-width joiner) and checks it reports exactly one hit, naming the expected identifier as written. |
| `ForbiddenIdentifierTests.Hits_ReportTheirLineNumber` | source rule | no | Scans a snippet where the forbidden name follows a comment and a two-line verbatim string and checks the single hit is reported on line 4, so blanking keeps line breaks. |
| `ForbiddenIdentifierTests.OtherWords_CommentsAndStrings_AreNotHits` | source rule | no | The test project's identifier scanner reports no hit for 17 C# snippets: look-alike words (Span, expand, Company, Pane, panel, and plurals such as spans), forbidden words inside comments, regular, verbatim and interpolated string text, a comment inside a hole, #region, #error, #warning and #endregion text, escapes inside a string, and a hex number. |
| `ForbiddenIdentifierTests.ServerSource_HasNoForbiddenIdentifiers` | source rule | no | Reads every `.cs` file under `src/` (bin and obj excluded, at least 5 files) as text and checks the scanner, which splits identifiers into words, finds no identifier or directive symbol naming pan, card number, cardholder, cvv or expiry, singular or plural. |
| `ForbiddenIdentifierTests.UnsupportedRawStringLiteral_Throws` | source rule | no | The scanner throws NotSupportedException on a plain, an interpolated and a $$ raw string literal, so it can't silently skip code it doesn't understand. |
| `FraudScorerTests.AWindowWithProbabilityZero_GetsTheHighestScoreTheProfileAllows` | behavior | no | With no smoothing or holdout, an unseen symbol gets window log-likelihood negative infinity, a score equal to FraudScorer.Confidence and tail 1/(n + 1). |
| `FraudScorerTests.BaselineTail_CountsTiesAsAtMostAsLikely` | behavior | no | BaselineTail on the baseline -5, -3, -3, -1 gives 1/5, 2/5, 4/5, 5/5 and 1/5 for -6, -5, -3, 0 and negative infinity, so ties count as at most as likely. |
| `FraudScorerTests.Baseline_IsEveryHeldOutWindowOfLengthW_ConditionedTheSameWay` | behavior | no | With W 3, the baseline equals the sorted means of three conditioned steps (from the model's own StepLogLikelihoods) for every window ending in the held-out part. |
| `FraudScorerTests.ColdStart_IsReview_WithZeroConfidence_AndItsFactor` | behavior | no | Scoring with no profile gives REVIEW, confidence 0, the single factor cold_start_no_history, score 0.5 and an empty path, and refuses symbol 512. |
| `FraudScorerTests.Confidence_IsTheHighestScoreTheProfileCanGive` | behavior | no | Confidence equals 1 - 1/((n + 1) x 0.05), no symbol's score exceeds it, and a score result carries it. |
| `FraudScorerTests.DefaultThresholds` | behavior | no | Classify with the defaults gives LEGIT for 0 and 0.2999, REVIEW for 0.3 and 0.6999, and FRAUD_SUSPECTED for 0.7 and 1. |
| `FraudScorerTests.Discrimination_MeanAucOver20Shoppers_IsAtLeast080` | behavior | no | Over synthetic shoppers 1 to 20 (300 history, 300 normal, 100 each of three anomaly kinds), the mean AUC of the fraud score is at least 0.80. |
| `FraudScorerTests.FraudScore_IsFiniteAndIn01_ForEverySymbol_UnderSeveralProfiles` | behavior | no | Under four option sets, one of them giving unseen symbols probability 0, all 512 symbols score a finite value from 0 to 1. |
| `FraudScorerTests.FraudScore_IsOneMinusTheBaselineTailOverAlpha` | behavior | no | For five symbols, the tail and score match the README formula recomputed in the test from the scorer's own window log-likelihood and baseline, and the unusual-tail factor appears exactly when p is at most 0.05. |
| `FraudScorerTests.HistoryLength_DecidesWhetherReviewAndFraudArePossible` | behavior | no | With the defaults, confidence reaches the REVIEW threshold at 85 but not 84 transactions, and the FRAUD threshold at 200 but not 199. |
| `FraudScorerTests.P95Latency_IsUnder200ms_ForAWarmProfile` | behavior | no | The 95th percentile of 1,000 timed scores on a warm profile is under 200 ms on the machine running the test. |
| `FraudScorerTests.Result_HasTheViterbiPath_AndThe5thTo95thPercentileRange` | behavior | no | For shopper 1 with W = 1, the score's Viterbi path has W states in range, equals Viterbi over [42] from the profile's state before the window, and differs from an all-zero path and from a path from pi. ExpectedLow and ExpectedHigh equal the nearest-rank 5th and 95th percentiles of the baseline, computed in the test, with low <= high. |
| `FraudScorerTests.SameInputAndProfile_GiveIdenticalResults_AndRebuildingGivesTheSameProfile` | behavior | no | Rebuilding a profile from the same history gives a bit-identical model and the same baseline, and four symbols score identically on both. |
| `FraudScorerTests.ScoringUsesTheProfilesW_WhateverTheOptionsSay` | behavior | no | Builds a profile with W = 3 from a synthetic shopper, then scores symbol 9 with options carrying W = 1, 3 and 5. It checks that the profile keeps W = 3, the Viterbi path has 3 states, and the window log-likelihood equals the mean of the last 3 forward steps from the model's own StepLogLikelihoods over history + 9. It also checks that every result field (score, verdict, confidence, factors, tail, percentiles, path) is bit-identical to scoring with W = 3. |
| `FraudScorerTests.Scoring_DoesNotChangeTheProfile` | behavior | no | After each of 74 scores, the profile's recent symbols, state before the window and baseline are unchanged, and its model still writes the same bytes. |
| `FraudScorerTests.SweepOfAll512Symbols_GivesMoreThanOneVerdict_ForEveryShopper` | behavior | no | For each synthetic shopper 1 to 20, scoring all 512 symbols gives more than one verdict. |
| `FraudScorerTests.SyntheticShoppers_AreReproducible` | behavior, known answer | no | The same seed gives the same 50-symbol history and seeds 9 and 10 differ, and the C# SyntheticShopper's first 50 symbols for seeds 9 and 10 equal GoldenVectors/synthetic.json, made by tools/golden/generate_synthetic_vectors.py, a Python port of SplitMix64 and the shopper that is checked against the published SplitMix64 outputs. |
| `FraudScorerTests.Thresholds_AreConfigurable_AndMustBeOrdered` | behavior | no | With thresholds 0.5 and 0.9, Classify gives LEGIT, REVIEW and FRAUD_SUSPECTED for 0.4, 0.8 and 0.9, and Validate refuses LegitBelow above FraudAtOrAbove. |
| `FraudScorerTests.ViterbiPath_IsConditionedOnTheHistory_NotOnPi` | behavior | no | For every third symbol, the scored path equals the model's Viterbi path started from the profile's state before the window, and at least one differs from the path started from pi. |
| `FraudScorerTests.WindowLikelihood_IsConditionedOnTheWholeHistory_AndDividedByW` | behavior | no | For W 1, 3 and 6, the window log-likelihood equals the mean of the last W steps of the model's own StepLogLikelihoods over the history plus the new symbol. |
| `FraudScorerTests.Window_IsTheLastWMinus1HistorySymbolsPlusTheNewOne` | behavior | no | With W = 4, the profile's recent symbols are the last 3 history symbols, and the score's window log-likelihood and Viterbi path equal those of [last 3 history symbols, 7] computed from the profile's state before the window and divided by 4. A guard checks that symbols 7 and 0 give different windows. Expected values come from the same model code. |
| `HarnessCommandTests.Journal_Defaults_Are20Cards_Seed1_300PurchasesEach` | behavior | no | `journal --out` alone exits 0 and writes harness-seed1-cards20.jsonl, which the server's journal reader reads as 6,000 records on 20 cards. |
| `HarnessCommandTests.Journal_RefusesAFolderInsideAGitRepository` | behavior | no | `journal` with an output folder under a folder holding .git exits 2, prints nothing, says to use a folder outside any git repository, and creates no folder. |
| `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing` | behavior | no | Runs the harness tool as its own `dotnet` process with 14 bad command lines (no command, unknown commands, missing or unknown options, non-numeric or out-of-range cards, history and seed, a test card number); each must exit 2 with nothing on stdout, write nothing in the test folder or the working folder, and not echo any typed value longer than one character on stderr. |
| `HarnessCommandTests.Journal_WritesTheFile_AndPrintsItsPath` | behavior | no | `journal` with 2 cards, seed 4, 15 purchases exits 0, prints the full path of harness-seed4-cards2.jsonl, and the file's bytes equal what HarnessData.WriteJournal writes for the same arguments. |
| `HarnessDataTests.FileName_IsTheApprovedName_AndFollowsTheJournalNameRule` | behavior | no | HarnessData.FileName gives harness-seed1-cards20.jsonl and harness-seed999999999999-cards1000.jsonl, and the server's journal name rule accepts those names. |
| `HarnessDataTests.Journal_FollowsEachSeedsSyntheticShopper` | behavior | no | For 3 cards from seed 10, each card's 50 journal lines quantize to the same symbols as SyntheticShopper(seed).History(50) for its own seed. |
| `HarnessDataTests.Journal_HoldsOneCardPerSeed_WithSeq1ToHistoryInOrder` | behavior | no | A 4-card, 30-purchase journal has 4 cards, each with seq 1 to 30 in order and one customer token, 4 customers in all, and 120 distinct transaction tokens. |
| `HarnessDataTests.Journal_ReadsBackWithEveryLineValid` | behavior | no | Journals of three sizes are read by the server's JournalFile.Read without rejection or quarantined lines, with cards times history records. |
| `HarnessDataTests.Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken` | behavior, known answer | no | Checks that HarnessData.WriteJournal gives the same bytes twice, and that for 2 cards, seed 9, history 50 its first line, byte count and SHA-256 match GoldenVectors/harness.json, made by tools/golden/generate_harness_vectors.py (an independent Python port). Also checks that seeds 1 and 2 each give 42 distinct tokens and share none. |
| `HarnessDataTests.Problem_AcceptsTheLimits` | behavior | no | HarnessData.Problem returns null at the smallest and largest allowed cards, seed and history. |
| `HarnessDataTests.Problem_RefusesArgumentsOutOfRange` | behavior | no | Just past each limit (cards 0 and 1,001, history 0 and 100,001, a 13-digit seed) Problem returns a reason and WriteJournal and ScoredPurchases throw ArgumentOutOfRangeException. |
| `HarnessDataTests.ScoredPurchases_Are100HabitualThen100TakeoverPerCard_ThenOneUnknownCard` | behavior | no | For 3 cards the list has 601 purchases: per card 100 labeled Habitual then 100 labeled Takeover, then one labeled UnknownCard. |
| `HarnessDataTests.ScoredPurchases_AreValidRequests_OnTheJournalsCards_WithNewTransactionTokens` | behavior | no | Every body passes the server's request reader, each card's 200 use that card's journal card and customer tokens, the unknown card's tokens are in no journal line, and no transaction token repeats across journal and purchases. |
| `HarnessDataTests.ScoredPurchases_HabitualContinueTheShopper_TakeoversAreTakeovers` | behavior | no | Each card's 100 habitual purchases quantize to the shopper's next 100 symbols after its history, and each takeover has amount bin 6 or 7 and category travel, online_market or atm. |
| `HarnessDataTests.ScoredPurchases_SameArguments_GiveTheSameList` | behavior, known answer | no | Checks that HarnessData.ScoredPurchases gives an equal list twice, and that for the harness.json arguments its count, first habitual body, first takeover body, unknown-card body and SHA-256 over the joined bodies match harness.json (from the independent Python port, tools/golden/generate_harness_vectors.py). |
| `HarnessNegativeTests.Negative_ACardNumberRepeatedInTheBodyOrAHeader_IsReportedAsEchoed` | behavior | no | Against a stand-in that answers 400 and repeats the request in its body or a header, `negative` exits 0, reports both card-number requests as echoed, and its own output and errors never hold the card number. |
| `HarnessNegativeTests.Negative_AServerThatAcceptsAnything_IsReportedAsItAnswered` | behavior | no | Against a stand-in that requires any certificate and calls everything LEGIT, `negative` exits 0 and reports no answer for the certificate-less requests, 200 for the rest, and the other client's LEGIT without cold start. |
| `HarnessNegativeTests.Negative_AServerThatIsntThere_Exit2_AndNothingIsReported` | behavior | no | `negative` against an address with no server exits 2, prints nothing, and says it couldn't reach the server. |
| `HarnessNegativeTests.Negative_AgainstTheRealServer_GetsEveryAnswerTheServerMustGive` | behavior, known answer | no | Against the real Home-mode server with client-a's card trained, `negative` exits 0 and prints exactly example A of docs/formats/harness-negative-v1.md (401, 403, 401, 400 not echoed twice, 200 REVIEW cold start). |
| `HarnessNegativeTests.Negative_RefusesBadSettings_Exit2_RepeatingNothing` | behavior | no | Runs the harness tool's `negative` command with 6 bad settings (missing or unopenable other-client .pfx, a .pfx with no private key, a missing client .pfx, an option it doesn't take, a card number as --url). Checks exit 2, empty output, the expected message, and that the error text holds no card digits, no password and no typed setting value. |
| `HarnessNegativeTests.Negative_TheDocumentedExamples_GiveTheDocumentedBytes` | behavior, known answer | no | NegativeResult.Write for the fields of examples A and B gives the exact text, byte count and SHA-256 documented in docs/formats/harness-negative-v1.md (computed by Python). |
| `HarnessScoreTests.Answer_NotInTheLockedFormat_IsNotRead` | behavior | no | Ten edits of score-response example C (another token, unknown verdict or factor, missing, extra or reordered property, number as text, short range, fractional path, not JSON) make ScoreAnswer.Read return null. |
| `HarnessScoreTests.Answer_TheLockedFormatsExamples_AreRead` | behavior, known answer | no | ScoreAnswer.Read on the three examples of docs/formats/score-response-v1.md returns each example's verdict and whether it holds cold_start_no_history. |
| `HarnessScoreTests.Counts_TheDocumentedExamples_GiveTheDocumentedBytes` | behavior, known answer | no | HarnessCounts.Write for the counts of examples A and B gives the exact text, byte count and SHA-256 documented in docs/formats/harness-counts-v1.md (computed by Python). |
| `HarnessScoreTests.Score_AClientTheServerRefuses_CountsEveryAnswerAsFailed` | behavior, known answer | no | `score` with an unlisted client certificate against the real trained server exits 0 and prints exactly example B of docs/formats/harness-counts-v1.md (200, 200 and 1 failed). |
| `HarnessScoreTests.Score_AServerCertificateThatIsntPinned_IsRefused_AndNothingIsCounted` | behavior | no | `score` pinning a thumbprint other than the real server's exits 2, prints nothing, and its error mentions the pinned certificate. |
| `HarnessScoreTests.Score_AServerThatIsntThere_Exit2_AndNothingIsCounted` | behavior | no | `score` against an address with no server exits 2 and prints nothing. |
| `HarnessScoreTests.Score_AgainstTheRealServer_CountsEveryAnswer_AsTheScorerGivesThem` | behavior | no | Starts the real Home-mode server trained on a 2-card harness journal, runs `score` against it, and checks exit 0 and that the printed counts equal counts computed in-process with CardProfile.Build and FraudScorer, sorted by position into habitual and takeover. The habitual and takeover expectations must differ. |
| `HarnessScoreTests.Score_RefusesBadSettings_Exit2_RepeatingNothing` | behavior | no | Runs `score` with 8 bad settings (no or wrong password, http or non-address URL, bad thumbprints, missing .pfx, an option it doesn't take). Checks exit 2, empty output, the expected message, and that the error text holds no card digits, no typed setting value and no password. |
| `HarnessScriptTests.AJournalNobodyIngests_FailsAtTheTimeLimit_Exit1_AndIsLeftForTheServer` | behavior | no | Invoke-Harness.ps1 with nothing ingesting exits 1, prints the not-ingested-within-2-s FAIL and the journal RESULT line, and leaves only the journal file in the folder. |
| `HarnessScriptTests.AJournalThatVanishes_IsNotTakenAsIngested_EvenWithAnEarlierArchivedCopy` | behavior | no | With an identical copy already in archive/ and the new journal deleted rather than archived, the script exits 1 with the not-ingested FAIL. |
| `HarnessScriptTests.AJournalTheServerQuarantines_Fails_Exit1` | behavior | no | When a stand-in moves the journal to quarantine/, the script exits 1 with the quarantined FAIL and the journal RESULT line. |
| `HarnessScriptTests.AServerThatFailsEveryRequest_FailsTheAnswersCheck_Exit1` | behavior | no | Against a stand-in answering 500, the script exits 1, fails the answers check (0 of 401) and the other-client check (500), and reports 10 of 11 checks failed. |
| `HarnessScriptTests.AServerThatIsntThere_Exit2_AfterTheJournalIsIngested` | behavior | no | With the journal archived by a stand-in and no server, the script exits 2, passes the journal check, says scoring stopped, and prints no RESULT. |
| `HarnessScriptTests.AServerThatRepeatsTheCardNumber_FailsBothCardNumberChecks_Exit1` | behavior | no | Against the echoing stand-in, the script exits 1, fails both card-number checks as "400, repeated", and its output and errors never hold the card number. |
| `HarnessScriptTests.AServerThatSaysLegitForEverything_FailsTheTakeoverAndUnknownCardChecks_Exit1` | behavior | no | Against an all-LEGIT stand-in, the script exits 1 with the answers and habitual checks passing, the takeover, unknown-card and all six negative checks failing with the reported values, and 8 of 11 failed. |
| `HarnessScriptTests.AServerThatSaysReviewForEverything_FailsTheHabitualTakeoverAndUnknownCardChecks_Exit1` | behavior | no | Against an all-REVIEW stand-in, the script exits 1 with the answers check passing, habitual, takeover, unknown-card and other-client checks failing, and 9 of 11 failed. |
| `HarnessScriptTests.ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing` | behavior | no | Runs the real Invoke-Harness.ps1 in each available PowerShell with 11 unusable settings (no password, missing or nonexistent parameters, bad -WaitSeconds, -Cards the tool refuses, an unknown argument); each must exit 2 with the expected "Can't run" message, leave the journal folder empty and the whole test folder unchanged (paths and SHA-256 hashes), and not repeat any typed value longer than one character. |
| `HarnessScriptTests.AgainstTheRealHomeModeServer_EveryCheckPasses_Exit0` | behavior | no | Against the real Home-mode server, each available PowerShell runs the script to exit 0 with all eleven PASS lines, "RESULT: PASS (11 of 11 checks)" and no FAIL, leaving one archived copy per run. |
| `HarnessScriptTests.AnEarlierQuarantinedCopy_DoesNotFailARunWhoseCopyIsArchived` | behavior | no | With an identical earlier copy in quarantine/ and the new journal archived by a stand-in, the script prints the journal-ingested PASS. |
| `HarnessScriptTests.AnOtherClientPfxTheToolCantOpen_Exit2_AfterScoring_WithNoResult` | behavior | no | With an -OtherClientPfx that is a file but not a .pfx, the script passes the journal check, exits 2 saying the negative suite stopped, and prints no RESULT. |
| `HiddenMarkovModelTests.BaumWelch_LogLikelihoodNeverDecreases` | behavior | no | Over 40 Baum-Welch iterations on sampled data, the log-likelihood never falls by more than 1e-9 of its size and rises by more than 100 overall. |
| `HiddenMarkovModelTests.Defaults_Are5StatesAnd512Symbols_AndBothAreConfigurable` | behavior | no | CreateRandom defaults to 5 states and 512 symbols, and a 3-state, 7-symbol model can be made with rows summing to 1. |
| `HiddenMarkovModelTests.DifferentSeeds_GiveDifferentModels` | behavior | no | Seeds 1 and 2 give different values for emission (0, 0). |
| `HiddenMarkovModelTests.Forward_MatchesExhaustiveExactEnumeration` | behavior, known answer | no | LogLikelihood of the 3-state fixture sequence matches hmm.json's exact value (all 729 paths summed in fractions by tools/golden) within 1e-9. |
| `HiddenMarkovModelTests.ImpossibleSequence_HasLogLikelihoodNegativeInfinity_NotNaN` | behavior | no | An impossible sequence scores negative infinity in LogLikelihood and Viterbi, also when the impossible step is not last; a certain one scores 0; training on it throws InvalidOperationException. |
| `HiddenMarkovModelTests.InvalidObservations_AreRejected` | behavior | no | Empty sequences, out-of-range symbols, an empty training set and maxIterations 0 are refused with the expected exception types. |
| `HiddenMarkovModelTests.InvalidParameters_AreRejected` | behavior | no | The constructor refuses pi summing to 0.9 or to 1 + 2e-9, negative or NaN values, an a row summing to 1.2, unequal state counts and zero states, and accepts a sum off by 5e-10. |
| `HiddenMarkovModelTests.OneBaumWelchUpdate_MatchesExhaustiveExactEnumeration` | behavior, known answer | no | One Baum-Welch update on three sequences, one a single symbol, matches hmm.json's exact log-likelihoods (1e-9) and new pi, a and b (1e-12), computed by path enumeration in tools/golden. |
| `HiddenMarkovModelTests.RowsSumToOne_AfterEveryIteration` | behavior | no | After 1 to 12 training iterations, pi and every row of a and b sum to 1 within 1e-9. |
| `HiddenMarkovModelTests.SameSeed_GivesBitIdenticalModels_AndTraining` | behavior | no | The same seed gives bit-identical starting models, and 15 training iterations give bit-identical models and log-likelihoods. |
| `HiddenMarkovModelTests.StateWithNoExpectedVisits_KeepsItsRows_InsteadOfDividingByZero` | behavior | no | An unreachable state keeps its transition and emission rows through training, every row still sums to 1, and the reachable state's emission of symbol 0 becomes 2/6. |
| `HiddenMarkovModelTests.TenThousandSymbols_ScoreWithoutUnderflowOrNaN` | behavior | no | A 10,000-symbol sequence gives a finite log-likelihood below -10,000, a finite Viterbi score no higher, a full-length path, finite training log-likelihoods and valid rows. |
| `HiddenMarkovModelTests.Viterbi_MatchesExhaustiveSearchOn729Paths` | behavior, known answer | no | Viterbi on the fixture returns the path and log-probability that exhaustive search over all 729 paths gives in hmm.json (tools/golden). |
| `HiddenMarkovModelTests.Viterbi_MatchesTheWikipediaWorkedExample` | behavior, known answer | no | Viterbi on Wikipedia's Healthy/Fever example gives Healthy, Healthy, Fever with probability 0.01512, the published answer stored in hmm.json. |
| `HmmModelFileTests.Read_RejectsFilesThatDontFollowTheFormat` | behavior | no | 15 malformed model files are refused with InvalidDataException and the expected message text. |
| `HmmModelFileTests.Read_TheDocumentedBytes_GivesTheDocumentedModel` | behavior, known answer | no | Reading the docs/formats/hmm-model-v1.md example gives that document's model, bit for bit. |
| `HmmModelFileTests.RoundTrip_IsBitExact_ForATrained5x512Model` | behavior | no | A trained 5-state, 512-symbol model comes back bit-exact from Write then Read and writes the same bytes again. |
| `HmmModelFileTests.RoundTrip_IsBitExact_ForAwkwardDoubles` | behavior | no | The smallest subnormal, the smallest normal, 1/3 and other awkward doubles come back bit-exact from Write then Read. |
| `HmmModelFileTests.Write_MatchesTheDocumentedBytes` | behavior, known answer | no | Writing the documented model gives exactly the 134-byte JSON in docs/formats/hmm-model-v1.md. |
| `IngestionLoopTests.ARunThatFails_IsLogged_AndTheNextRunTriesAgain` | behavior | no | After a stand-in run throws IOException, an Error entry with the fixed text and the exception type is logged, and a second run happens. |
| `IngestionLoopTests.ARun_StartsAsTheLoopStarts` | behavior | no | With the server already started, a stand-in run begins within 10 seconds of the loop starting. |
| `IngestionLoopTests.EachFileHandled_GetsOneLogLine_AndTheBadNameLineNamesOnlyTheClient` | behavior | no | Feeds the real `IngestionLoop` a stand-in run that returns archived, retry, rejected and bad-name audit entries, each with distinct numbers. Checks that the log holds exactly the four expected lines in order, with the right level, outcome and counts, and no part of the file hash. |
| `IngestionLoopTests.NoRun_StartsBeforeTheServerHasStarted` | behavior | no | No run happens in the 300 ms before ApplicationStarted fires, and a run happens once it fires. |
| `IngestionLoopTests.Runs_AreOneAtATime_WithTheIntervalBetweenTheEndOfOneAndTheStartOfTheNext` | behavior | no | With runs longer than the interval, never two run at once, and each starts at least the interval (less 15 ms) after the previous one ended. |
| `IngestionLoopTests.Stopping_BeforeTheServerHasStarted_EndsAtOnce_WithNoRun` | behavior | no | Stopping while the loop waits for the server to start finishes in under 5 seconds, with no run and no log entry. |
| `IngestionLoopTests.Stopping_EndsARunAtOnce_WithoutAnError` | behavior | no | Stopping during a run that waits on the stopping token finishes in under 5 seconds, the loop's task completes successfully, and nothing is logged. |
| `IngestionLoopTests.Stopping_EndsTheWaitAtOnce` | behavior | no | Stopping during the one-hour wait between runs finishes in under 5 seconds, successfully, with nothing logged. |
| `JournalFileTests.CategoryNames_AreTheDocumentsEightNames_InTheQuantizersGroupOrder` | behavior, known answer | no | Quantizer.CategoryNames is the eight names listed in docs/formats/journal-v1.md, in that order, and MccGroup maps each name to its position. |
| `JournalFileTests.Read_ABlankLine_IsQuarantined` | behavior | no | An empty middle line, or one of only spaces and tabs, is quarantined as BlankLine at line 2, and the two records around it are read. |
| `JournalFileTests.Read_ABrokenLineWhoseEscapesHoldNoLongRun_IsOnlyQuarantined` | behavior | no | Broken lines whose escapes (an escaped backslash, an invalid \q, a cut-off \u004) give no run of 13 digits are quarantined as NotJson, not rejected. |
| `JournalFileTests.Read_AByteOrderMark_MakesLine1NotJson` | behavior | no | A UTF-8 byte-order mark makes line 1 NotJson, and line 2 is still read as a record. |
| `JournalFileTests.Read_ALastLineWithoutANewline_IsRead` | behavior, known answer | no | The documented example without its final LF gives the documented records and quarantined lines from docs/formats/journal-v1.md. |
| `JournalFileTests.Read_ALineThatBreaksARule_IsQuarantinedWithItsLineNumberAndReason` | behavior | no | About 60 single-property breaks each quarantine line 2 with the expected reason (worked out by hand from the format rules), and lines 1 and 3 are still read. |
| `JournalFileTests.Read_ALineThatIsNotAnObject_IsQuarantined` | behavior | no | Arrays, strings (a token among them), a number, null and true give NotAnObject. |
| `JournalFileTests.Read_ALineThatIsNotJson_IsQuarantined` | behavior | no | Malformed text, a trailing comma, two values, a comment, unquoted names, NaN, a vertical tab, and a lone CR between values give NotJson. |
| `JournalFileTests.Read_AMissingProperty_IsQuarantined` | behavior | no | Removing any one of the eight properties gives MissingProperty. |
| `JournalFileTests.Read_APossibleCardNumberInAJsonLine_RejectsTheWholeFile` | behavior | no | A run of 13 or more digits anywhere in a valid JSON line (names, strings, numbers, arrays, objects, escapes, full-width digits, odd separators) rejects the file at line 3, with no records and no quarantined lines. |
| `JournalFileTests.Read_APossibleCardNumberInALineThatIsNotValidJson_RejectsTheWholeFile` | behavior | no | In broken lines, a run of 13 or more digits rejects the file at line 3, whether written out or hidden behind JSON escapes. This includes tokens with 13 digits, which are exempt only in valid lines. |
| `JournalFileTests.Read_APossibleCardNumberOnTheLastLine_StillLeavesNothing` | behavior | no | A card number on line 8, after the documented example, rejects the file and leaves nothing, with or without a final LF. |
| `JournalFileTests.Read_APossibleCardNumberSplitByInvalidUtf8_RejectsTheWholeFile` | behavior | no | An invalid byte between digits is skipped, so the 16 digits reject the file at line 2. |
| `JournalFileTests.Read_ARepeatedProperty_IsQuarantined` | behavior | no | A property given twice, also through an escaped name (seq), gives DuplicateProperty. |
| `JournalFileTests.Read_AValueAtTheEdgeOfItsRule_IsAccepted` | behavior | no | Boundary values (seq 0 and 999999999999, bins 0 and 7, hours 0 and 23, is_online true, all eight categories, escaped strings) are each accepted as one record. |
| `JournalFileTests.Read_AnUnknownProperty_IsQuarantined` | behavior | no | Extra names, and wrongly cased or padded names, give UnknownProperty. |
| `JournalFileTests.Read_CountsLinesAsDocumented` | behavior | no | For empty input, blank lines, CRLF, and a final newline present or missing, the counts of records and BlankLine lines are the expected ones. |
| `JournalFileTests.Read_CrlfLineEndings_ReadTheSameAsLf` | behavior, known answer | no | The documented example with CRLF endings gives the documented records and quarantined lines from docs/formats/journal-v1.md. |
| `JournalFileTests.Read_InvalidUtf8OutsideAString_IsQuarantinedAsInvalidText` | behavior | no | A stray 0xFF after the object gives InvalidText, not NotJson, and the next line is read. |
| `JournalFileTests.Read_InvalidUtf8_IsQuarantinedAsInvalidText` | behavior | no | Six kinds of invalid UTF-8 inside a string give InvalidText at line 2, and lines 1 and 3 are read. |
| `JournalFileTests.Read_SeveralPossibleCardNumbers_ReportTheFirstLine` | behavior | no | With card numbers on lines 2 and 3, the rejection reports line 2. |
| `JournalFileTests.Read_TheDocumentedExample_GivesTheDocumentedResult` | behavior, known answer | no | The documented 7-line example (1,479 bytes, SHA-256 from Python) gives exactly the three records and four quarantined lines listed in docs/formats/journal-v1.md. |
| `JournalFileTests.Read_TheFirstBrokenRule_IsTheReason` | behavior | no | Lines that each break two rules report the one that comes first in the documented order, with the right line numbers. |
| `JournalFileTests.Read_TheRecord_HoldsTheLinesValues` | behavior | no | The records hold each line's values, including the largest seq and an escaped category read as grocery. |
| `JournalFileTests.Read_TwelveDigitsInARow_DoNotRejectTheFile` | behavior | no | Runs of 12 digits, 7 plus 6 split between a name and its value, or a run broken by a letter, get their usual quarantine reason and don't reject the file. |
| `JournalFileTests.Read_ValidNonAsciiUtf8_IsNotInvalidText` | behavior | no | A category holding valid non-ASCII text (é and an emoji) gives InvalidMerchantCategory, not InvalidText. |
| `JournalFileTests.Read_WellFormedTokensInAJsonLine_AreExempt` | behavior | no | In valid JSON lines, well-formed tokens with 13 or more digits (as values, in an array, or as a property name) don't reject the file, and each line gets its usual record or reason. |
| `JournalFileTests.Read_WhitespaceBetweenJsonTokens_IsAllowed` | behavior | no | Spaces and tabs around the JSON tokens still give the record. |
| `JournalFileTests.TheResult_HoldsNoTextFromAQuarantinedLine` | behavior, inspection | no | Uses reflection to check that QuarantinedLine has only an int and a reason, and that JournalReadResult has only bool, int and two list properties. It then reads lines that carry a marker string, checks the expected quarantine reasons, and walks every field the result reaches (public or not) to show that no stored string or byte array holds the marker, while the valid record's token is found. |
| `JournalIngestorTests.ACard_IsTrainedOnlyOnceItHas14Transactions` | behavior | no | MinimumHistory is 14. With 1, 9, 10 or 13 transactions the history is kept and no profile is built; with 14 or 15 a profile of that length is built, and the audit counts agree. |
| `JournalIngestorTests.AColdCard_IsTrainedWhenALaterFileBringsItTo14` | behavior | no | A card left cold at 13 is trained on all 14 transactions when a second file adds one: the profile bytes equal CardProfile.Build's, and the audit lines agree. |
| `JournalIngestorTests.ADamagedStoredHistory_IsReported_AndTheFileStaysForRetry` | behavior | no | A truncated stored history gives a retry entry with cards_failed 1. The history is not overwritten, the file stays, and no profile is built. |
| `JournalIngestorTests.ADamagedStoredProfile_IsReported_AndTheFileStaysForRetry` | behavior | no | A truncated stored profile gives a retry entry with cards_failed 1. The profile is left untouched and the new file stays. |
| `JournalIngestorTests.AFileWithABadName_MovesToQuarantineAsItsSha256_AndTheAuditRecordsNoName` | behavior | no | For five bad file names (a card number, a dotted card number, a leading dot, a space, non-ASCII), ingestion moves the file unchanged to quarantine/ as its SHA-256 plus .jsonl. It writes exactly one bad_name audit line with file null and no part of the name, and none of the file's content is read. |
| `JournalIngestorTests.AFolderWhoseNameIsNotAClientId_IsLeftAlone` | behavior | no | Files in folders whose names are not client ids are not handled, moved or recorded, and nothing is written under the model root. |
| `JournalIngestorTests.ALaterFile_IsMergedInSeqOrder_AndTheCardIsRetrainedOnItsFullHistory` | behavior | no | Two files, handled in name order, merge into one history of 21 in seq order, and the profile is rebuilt on all 21 (compared with CardProfile.Build's bytes). |
| `JournalIngestorTests.ALinkToAnotherClientsFile_IsLeftAlone` | behavior | no | A symlink in client A to client B's archived file is not handled: A gets no history and no audit log, and both the link and B's file stay. |
| `JournalIngestorTests.ARejectedFile_MovesToQuarantineUnchanged_AndNothingFromItIsUsed` | behavior | no | A file with a card number on line 2 moves unchanged to quarantine/ and gets the exact rejected audit line. Only the audit log is written, and a later run doesn't read the file again. |
| `JournalIngestorTests.AnArchiveOrQuarantineThatIsALink_StopsTheRun_AndNothingReachesTheOtherClient` | behavior | no | When archive/ or quarantine/ links to client B's folder, RunAsync throws an IOException. B's folder stays empty and the file stays where it is. |
| `JournalIngestorTests.LinesThatDisagreeAboutASeq_AreAllSeqConflicts_AndARepeatCountsOnce` | behavior | no | All lines that give a new seq different symbols are SeqConflicts and none is used, an identical repeat is stored once, and the audit counts and reasons agree. |
| `JournalIngestorTests.Records_AreGroupedByCustomerAndCard_AndOrderedBySeq` | behavior | no | Interleaved lines in reverse order go into one seq-ordered history per (customer, card), and the trained profile equals one trained in seq order, not file order. |
| `JournalIngestorTests.ReprocessingAFile_ChangesNoModelState` | behavior | no | Sending the same file again, then a partial repeat, leaves the history and profile bytes unchanged. The audit shows new 0, and the second copy is archived as day1.1.jsonl. |
| `JournalIngestorTests.TheAuditLog_HoldsCountsAndReasons_AndNoTransactionContent` | behavior | no | An 18-line journal with a seq conflict, an unknown property and a bad category gives exactly the expected archived audit line: records 14, new 14, four quarantined lines with their reasons, 0 cards trained. The line holds none of the tokens, categories or other line content. |
| `JournalIngestorTests.TheDocumentedJournal_IsArchived_WithTheDocumentedAuditLine` | behavior, known answer | no | Ingesting the journal format's example writes exactly line 1 of the docs/formats/audit-v1.md example, archives the file unchanged, and stores its three records in two untrained histories. |
| `JournalIngestorTests.TheSameSeqWithAnotherSymbol_IsASeqConflict_AndWhatIsStoredStays` | behavior | no | A later line that gives a stored seq another symbol is a SeqConflict and the stored symbol stays. A repeat with the same symbol is not new, and a new seq is added. |
| `JournalIngestorTests.TwoClients_WithTheSameFile_KeepSeparateHistoriesProfilesAndAuditLogs` | behavior | no | The same file in two client folders gives each client its own history, profile, audit log and model folder. |
| `JournalIngestorTests.WhenACardCannotBeSaved_TheFileStaysForRetry_AndTheRetrySkipsWhatWasSaved` | behavior | no | When saving one card's history fails (I/O, access or a conflict), the entry is retry and the file stays. The next run archives it, adds only the failed card's records, and leaves the saved card's files unchanged. |
| `JournalIngestorTests.WhenOnlyTheProfileCannotBeSaved_TheNextRunBuildsIt` | behavior | no | A failed profile save gives retry, with the history already saved. The next run builds the profile (equal to CardProfile.Build's bytes) and archives the file. |
| `JournalNamesTests.ClientIds_Are1To64Characters` | behavior | no | JournalNames.IsValidClientId accepts lengths 1 and 64 and rejects lengths 0 and 65. |
| `JournalNamesTests.ClientIds_ThatBreakTheRule_AreInvalid` | behavior | no | Null, empty, dot names, leading punctuation, spaces, slashes, a colon, non-ASCII letters and NUL make a client id invalid. |
| `JournalNamesTests.ClientIds_ThatFollowTheRule_AreValid` | behavior | no | Short ASCII names of letters, digits, dot, underscore and hyphen are valid client ids. |
| `JournalNamesTests.ClientIds_With12DigitsInARow_AreValid` | behavior | no | A client id with 12 digits, together or split by a dot, is valid. |
| `JournalNamesTests.ClientIds_WithARunOf13Digits_AreInvalid` | behavior | no | A run of 13 or more digits, even split by dots or hyphens or after a prefix, makes a client id invalid. |
| `JournalNamesTests.FileNames_Are1To100CharactersBeforeTheExtension` | behavior | no | JournalNames.IsValidFileName accepts stems of 1 and 100 characters before `.jsonl` and rejects stems of 0 and 101 characters. |
| `JournalNamesTests.FileNames_ThatBreakTheCharacterRule_AreInvalid` | behavior | no | Null, empty, a wrong or missing extension, leading punctuation, spaces, slashes and non-ASCII letters make a file name invalid. |
| `JournalNamesTests.FileNames_ThatFollowTheRule_AreValid` | behavior | no | Plain names ending in .jsonl are valid, including names with runs of 12 digits. |
| `JournalNamesTests.FileNames_WithARunOf13Digits_AreInvalid` | behavior | no | A run of 13 or more digits, even split by dots, hyphens or underscores, makes a file name invalid. |
| `LogGuardTests.AnEntryHoldingAPossibleCardNumber_IsWithheld_AtEveryLevel` | behavior | no | At every level, entries holding a 16-digit number (plain, spaced, full-width) are written only as the text "log entry withheld". |
| `LogGuardTests.AnExceptionReachesTheLogAsItsTypeOnly_AtEveryLevel` | behavior | no | At every level, an entry with an exception is written as its message plus the exception's type name, never the exception's own message. |
| `LogGuardTests.AnExceptionWhoseEntryHoldsACardNumber_IsWithheldWhole` | behavior | no | An error entry with an exception and a card number in its text is replaced whole by the withheld text. |
| `LogGuardTests.AnOrdinaryEntry_PassesUnchanged_AtEveryLevel` | behavior | no | At every level, an entry holding only 12 digits in a row is written unchanged. |
| `LogGuardTests.IsEnabled_IsTheDestinations` | behavior | no | The guarded logger reports the destination's enabled levels (Information off, Warning on, at a Warning minimum). |
| `LogGuardTests.Scopes_AreDropped` | behavior | no | A scope holding a card number never reaches the destination, BeginScope returns null, and the entry inside it is written alone. |
| `ProfileKeyTests.BadCardToken_IsRejected_WithoutRepeatingIt` | behavior | no | Card tokens that are card numbers, path tricks, a token with a trailing newline, or a customer token are rejected with a fixed message that doesn't hold the value. |
| `ProfileKeyTests.BadCustomerToken_IsRejected_WithoutRepeatingIt` | behavior | no | Customer tokens that are card numbers, "..", path tricks, uppercase hex, a card token or empty are rejected with a fixed message that doesn't hold the value. |
| `ProfileKeyTests.DifferentClients_WithTheSameTokens_GetDifferentPaths` | behavior | no | Two client ids with the same tokens give different paths and unequal keys, and the same inputs give equal keys. |
| `ProfileKeyTests.EmptyClientId_IsRejected` | behavior | no | An empty or blank client id throws ArgumentException for clientId. |
| `ProfileKeyTests.RelativePath_IsTheClientHashThenTheCustomerThenTheCard` | behavior, known answer | no | The key for "abc" has client hash SHA-256("abc") and the path {hash}/{customer}/{card}.profile.json. The hash is the FIPS 180-2 Appendix B.1 vector (cited). |
| `ProfileKeyTests.RelativePath_NeverHoldsTheClientId` | behavior | no | The path for "CN=home-client-01" doesn't contain the id, and its client hash is 64 lowercase hex characters. |
| `QuantizerTests.AmountBinOutside0To7_IsRejectedNotClamped` | behavior | no | Amount bins -1, 8 and 100 throw ArgumentOutOfRangeException from Pack and from ToSymbol. |
| `QuantizerTests.AmountBin_FollowsTheReadmeTable` | behavior, known answer | no | AmountBin gives the right bin at each limit, one cent below it, and at long.MaxValue, values taken from the amount-bin table in README section 5. |
| `QuantizerTests.AmountBin_NeverGoesDown_AndReachesEveryBin_From0To600Dollars` | behavior | no | For every cent from $0 to $600, the bin never decreases and all eight bins occur. |
| `QuantizerTests.HourOutside0To23_IsRejected` | behavior | no | TimeBucket throws ArgumentOutOfRangeException for hours -1, 24 and 25. |
| `QuantizerTests.KnownCategory_MapsToItsGroup_IgnoringCase` | behavior | no | The eight category names map to groups 0 to 7, including GROCERY and Online_Market in other letter cases. |
| `QuantizerTests.LargeAmounts_DoNotWrapAroundToBin0` | behavior, known answer | no | $150 and $500 get bins 5 and 7, from the README section 5 table. |
| `QuantizerTests.NegativeAmount_IsRejectedNotClamped` | behavior | no | AmountBin throws ArgumentOutOfRangeException for -1 cent and long.MinValue. |
| `QuantizerTests.OtherFeaturesOutOfRange_AreRejected` | behavior | no | Pack throws ArgumentOutOfRangeException for merchant group 8 or -1 and time bucket 4 or -1. |
| `QuantizerTests.Pack_FollowsTheSpecFormula` | behavior, known answer | no | Pack gives 0, 1, 87, 234 and 511 for five feature sets, values worked out from the README SM-QNT-001 formula. |
| `QuantizerTests.Pack_IsABijectionOnto0To511` | behavior | no | All 512 feature combinations give distinct symbols covering exactly 0 to 511. |
| `QuantizerTests.SmallAmounts_DoNotWrapAroundToBin7` | behavior, known answer | no | $5.00 and $12.50 get bins 1 and 2, from the README section 5 table. |
| `QuantizerTests.Symbols_MatchThePythonReferenceGoldenVectors` | behavior, known answer | no | ToSymbol matches all 545 symbols (all 512 combinations plus hour and category sets) in quantizer.json, produced by reference/python/client/quantizer.py. |
| `QuantizerTests.TimeBucket_Boundaries` | behavior | no | TimeBucket maps hours 0, 5, 6, 11, 12, 17, 18 and 23 to buckets 0, 0, 1, 1, 2, 2, 3 and 3. |
| `QuantizerTests.UnknownCategory_MapsToGroup7` | behavior | no | "casino", "gas station", " grocery" and the empty string map to group 7 without throwing. |
| `ReadTransactionTests.ReadTransaction_ABodyThatIsNotATransaction_GivesTheJournalsReason` | behavior | no | Blank, broken, non-object, repeated-name and lone-surrogate bodies give the journal's reasons for them. |
| `ReadTransactionTests.ReadTransaction_AByteOrderMark_IsNotJson` | behavior | no | A byte-order mark before a valid body gives NotJson. |
| `ReadTransactionTests.ReadTransaction_AMissingProperty_IsMissing` | behavior | no | Removing any one of the seven properties gives MissingProperty. |
| `ReadTransactionTests.ReadTransaction_APossibleCardNumberInABodyThatIsNotJson_IsRefused` | behavior | no | Card numbers in broken bodies, including one split by an escape, set HasLongDigitRun. |
| `ReadTransactionTests.ReadTransaction_APossibleCardNumberInAProperty_IsRefusedBeforeAnyRule` | behavior | no | A run of 13 or more digits in any property's value gives HasLongDigitRun, with no transaction and no reason. |
| `ReadTransactionTests.ReadTransaction_APossibleCardNumberInAnExtraProperty_IsRefused` | behavior | no | A card number in an extra seq or pan property, or used as a property name, sets HasLongDigitRun. |
| `ReadTransactionTests.ReadTransaction_APropertyThatBreaksItsRule_GivesItsReason` | behavior | no | A token of the wrong kind, case or length, or a bad bin, category, hour or is_online, gives its reason and no transaction. |
| `ReadTransactionTests.ReadTransaction_AValidTransaction_GivesItsValues` | behavior | no | A valid seven-property body gives the expected TransactionRequest, with no reason and no long-digit flag. |
| `ReadTransactionTests.ReadTransaction_AnyOtherProperty_IsUnknown` | behavior | no | A seq, client_id or country_code in the body gives UnknownProperty. |
| `ReadTransactionTests.ReadTransaction_InvalidUtf8_IsInvalidText` | behavior | no | A 0xFF byte inside or outside a string gives InvalidText. |
| `ReadTransactionTests.ReadTransaction_PropertiesInAnyOrderOverSeveralLines_AreRead` | behavior | no | A body spread over several lines, with the properties in another order and a valid token full of digits, is read with its values. |
| `ReadTransactionTests.ReadTransaction_TheFirstBrokenRule_IsTheReason` | behavior | no | A body that breaks both the category and the hour reports InvalidMerchantCategory, the earlier rule. |
| `ReadTransactionTests.ReadTransaction_TwelveDigitsInARow_AreNotACardNumber` | behavior | no | A 12-digit hour gives InvalidHour, not the card-number refusal. |
| `ReferenceTextTests.EveryCodePoint_LowercasesAsPythonDoes` | behavior, known answer | no | A SHA-256 over every non-surrogate code point lowercased equals single_code_point_sha256 in GoldenVectors/lowercase.json, which tools/golden/generate_golden_vectors.py made with Python 3.13's str.lower(). |
| `ReferenceTextTests.FinalSigmaRule_MatchesPython_NextToEveryCodePoint` | behavior, known answer | no | A SHA-256 over capital sigma lowercased in four contexts next to every code point equals sigma_context_sha256 from the same Python-generated file. |
| `ReferenceTextTests.KnownCases` | behavior, known answer | no | ΟΔΟΣ, ΣΟΣ and İ lowercase as Python does (a final sigma, a non-final sigma, and i with a combining dot). The values are typed by hand and credited to Python's str.lower(). |
| `ReferenceTextTests.LoneSurrogates_AreLeftUnchanged_AsPythonLeavesThem` | behavior, known answer | no | Lone surrogates pass through unchanged while the letters around them are lowercased, matching the Python result quoted in the test's comment. |
| `ReferenceTextTests.RandomMixedStrings_LowercaseAsPythonDoes` | behavior, known answer | no | 400 mixed strings lowercase to the outputs in GoldenVectors/lowercase.json, which were generated with Python's str.lower(). |
| `ReferenceTextTests.TableUnicodeVersion_MatchesTheGoldenFile` | inspection | no | The Unicode version label compiled into PythonLowercaseData equals the golden file's (from the Python generator) and the 15.1.0 the README names for SM-TOK-008 (held as a constant copied into the test). |
| `ScoreResponseTests.VerdictName_IsTheDocumentedName` | behavior | no | Each Verdict value maps to LEGIT, REVIEW or FRAUD_SUSPECTED. |
| `ScoreResponseTests.Write_ANumberThatIsNotFinite_IsRefused` | behavior | no | For each of the answer's six double values (fraud_score, confidence, window_log_likelihood, baseline_tail, both ends of expected_range), each set in turn to +infinity, -infinity or NaN, `ScoreResponse.Write` throws exactly `ArgumentException`, while the same result with every number finite is written (README §3.2 rule that every number is finite). |
| `ScoreResponseTests.Write_TheDocumentedExamples_GiveTheDocumentedBytes` | behavior, known answer | no | ScoreResponse.Write for examples A, B and C gives byte-for-byte the texts in docs/formats/score-response-v1.md. The in-test texts are first checked against the document's byte counts and SHA-256 hashes, which Python computed. |
| `ServerIngestionTests.AFileThatArrivesLater_IsIngestedByALaterRun` | behavior | no | With a 200 ms interval, a journal renamed into client-a's folder after the first run is archived later, and its card then scores warm with the scorer's answer for the stored profile. |
| `ServerIngestionTests.AServerThatCantTakeItsAddress_NeverIngests` | behavior | no | Starts a second in-process server on a port the first server holds and checks that its start throws `IOException`. It then waits three times as long as the first server took to ingest the same journal (at least 500 ms) and checks that the second server's journal file was not moved, no `archive/` folder was made, and its model folder is still empty. |
| `ServerIngestionTests.FilesWaitingAtStart_AreIngested_ThenTheCardIsScoredWarm` | behavior | no | Files present at start are handled: the good one archived and trained to the same profile CardProfile.Build gives, the card-number and bad-name files quarantined, 3 audit lines, a history file, a warm score equal to the scorer's, the expected log lines, and no card number in the log. |
| `ServerIngestionTests.StoppingTheServer_DoesNotWaitForTheNextRun` | behavior | no | Stopping a server whose next ingestion run is 5 minutes away takes under 10 seconds. |
| `ServerIngestionTests.TheServersLoop_WaitsFiveMinutesBetweenRuns` | behavior | no | The server's single IngestionLoop is configured with a 5-minute interval. |
| `ServerProcessTests.ARestartOfTheServerProcess_ChangesNoAnswer_ByteForByte` | behavior | no | Runs the built server as its own process. It ingests the harness journal, then all 401 harness purchases are scored, and the test checks that every answer is warm except the unknown card's. The process is then killed and restarted on the same folders, and every answer must match the first run byte for byte. The password must never be shown. |
| `ServerProcessTests.ASettingsFileThatIsntThere_StopsTheServer_WithExitCode1_NamingTheVariable` | behavior | no | The server process exits with code 1 and a message naming SECRETMODEL_SETTINGS when the settings file is missing, without printing the password. |
| `ServerProcessTests.AnAddressAnotherProgramIsUsing_StopsTheServer_WithExitCode1` | behavior | no | With its port held by another listener, the server process prints "The server could not start:" and exits with code 1, without printing the password. |
| `ServerProcessTests.AsEdwinRunsIt_TheServerIngestsAJournalPlacedBeforeItStarts_AndScoresItsCards` | behavior | no | The built server process, with TestCerts-made certificates, archives a harness journal placed before start, and the harness's checks hold: no failed answers, at least 90 % of habitual purchases LEGIT and of takeovers FRAUD_SUSPECTED, the unknown card a cold-start REVIEW. |
| `ServerProcessTests.TheWrongPassword_StopsTheServer_WithExitCode1_AndNeverShowsAPassword` | behavior | no | With a wrong certificate password the process exits with code 1 and the "could not be read" message, and neither password appears in its output. |
| `ServerProcessTests.WithoutACertificate_TheServerProcessAnswers401_AndHealthAnswers200WithNothingElse` | behavior | no | The server process answers /health with 200 `{"status":"ok"}` and a score request without a certificate with 401 `{"error":"certificate_required"}`. |
| `ServerScoreTests.ABodyOver4096Bytes_Is413` | behavior | no | A 4,096-byte body is 200 and a 4,097-byte body is 413 with the request_too_large body. |
| `ServerScoreTests.ABodyOver4096Bytes_Is413_EvenWithoutALength` | behavior | no | Chunked bodies with no Content-Length: 4,096 bytes is 200; 4,097 and 100,000 bytes are 413 (status only). |
| `ServerScoreTests.ABrokenRequest_Is400_WithTheFirstBrokenRule` | behavior | no | Posts broken scoring bodies over real TLS, including rows that break two rules and are written in reverse order so that the rule checked first comes last in the text. Checks for 400, the documented content type and the exact body `{"error":"invalid_request","reason":...}` naming the first broken rule in the order of `docs/formats/journal-v1.md`. |
| `ServerScoreTests.ACardNumber_Is400_AndNeverRepeated` | behavior | no | A card number in a token property (plain, tok_-prefixed, spaced) gets 400 PossibleCardNumber, and "1111" is in neither the response headers nor the server's logs. |
| `ServerScoreTests.AContentTypeOtherThanJson_Is415` | behavior | no | No content type, or any type other than application/json with at most charset=utf-8, gets 415 with the unsupported_media_type body. |
| `ServerScoreTests.ADamagedProfile_Is500_WithNoDetail_AndLoggedByTypeOnly` | behavior | no | Puts an unreadable profile where the store looks for client-a's card, posts a score request over real TLS, and checks 500 with the JSON content type and body `{"error":"internal"}` (README §3.1), the log naming `System.IO.InvalidDataException` but holding neither the file's text nor the reader's exception message. |
| `ServerScoreTests.AnotherClientsProfile_IsNeverUsed_ForTheSameTokens` | behavior, known answer | no | client-b gets the documented cold start (example C of docs/formats/score-response-v1.md) for tokens only client-a trained; once both train, each gets the scorer's answer for its own profile, and the two differ. |
| `ServerScoreTests.AnyException_Is500_WithNoDetail_AndLoggedByTypeOnly` | behavior | no | An exception thrown by an endpoint gives 500 `{"error":"internal"}`, logged by exception type without its message. |
| `ServerScoreTests.ColdStart_GivesTheDocumentedAnswer_ByteForByte` | behavior, known answer | no | Scores a card with no profile over real TLS. Checks for 200, the documented content type and a body identical byte for byte to example C of `docs/formats/score-response-v1.md` (`ScoreResponseTests.ExampleC`, whose byte count and SHA-256 hash were computed by Python, as the document says). |
| `ServerScoreTests.EveryLogEntryOfTheServer_PassesTheGuard` | behavior | no | Entries written through the server's own logger factory at every level, with a card number in the text or the exception, reach the log only as withheld or as message plus exception type. |
| `ServerScoreTests.GetOnTheScorePath_Is405` | behavior | no | GET on /v1/score with an accepted certificate is 405 (status only). |
| `ServerScoreTests.JsonWithOrWithoutUtf8Charset_IsAccepted` | behavior | no | application/json with no parameter or with charset=utf-8, in any case, is accepted with 200. |
| `ServerScoreTests.Scoring_NeedsACertificate` | behavior | no | POST /v1/score with no client certificate is 401 (status only). |
| `ServerScoreTests.TheClient_ComesFromTheCertificate_NeverFromAHeaderOrTheQuery` | behavior, known answer | no | client-a naming client-b in two headers and the query still gets client-a's cold start, example C of docs/formats/score-response-v1.md byte for byte, not client-b's stored profile. |
| `ServerScoreTests.TheConsole_GetsOnlyGuardedEntries` | behavior | no | What the server writes to the console holds the withheld text and the exception type, never the card number that was logged. |
| `ServerScoreTests.WarmCard_GetsTheScorersAnswerForItsProfile_RepeatablyAndReadOnly` | behavior | no | For four synthetic purchases, two identical requests both get exactly ScoreResponse.Write of FraudScorer.Score on the stored profile, and the profile file is unchanged. |
| `ServerScoreTests.WarmCard_P95Latency_IsUnder200Milliseconds` | behavior | no | Of 200 timed requests after 20 warm-up ones, for a 300-transaction profile, every answer is 200 and the p95 time is under 200 ms. |
| `ServerSettingsTests.Load_AcceptsAThumbprintInLowercaseWithSpaces_AndTheServerMatchesIt` | behavior | no | A lowercase allowlist entry with spaces around it loads, and a validator built in the test from the loaded settings accepts client-a and refuses client-b. |
| `ServerSettingsTests.Load_AcceptsLocalhostOrAnIpAddress` | behavior | no | https addresses on localhost, IPv4 (including 0.0.0.0) and IPv6 load unchanged. |
| `ServerSettingsTests.Load_AcceptsSeparateFolders_EvenWhenOneNameStartsWithTheOther` | behavior | no | Folders named models and models2 are accepted as separate model and journal folders. |
| `ServerSettingsTests.Load_GivesTheModelFolderAsAFullPath` | behavior | no | A relative ModelFolder of "." comes back as its full path. |
| `ServerSettingsTests.Load_ReadsEverySetting` | behavior | no | Load returns the mode, address, server certificate with its key, authority without a key, the allowlist and both folders as set. |
| `ServerSettingsTests.Load_RefusesACertificateFileThatIsNotThere` | behavior | no | A missing server certificate or authority file is refused with a message naming the setting and ending with the path. |
| `ServerSettingsTests.Load_RefusesAJournalFolderThatIsNotThere` | behavior | no | A missing journal folder is refused with the exact message and is not created. |
| `ServerSettingsTests.Load_RefusesAMissingFileSetting` | behavior | no | Each of the four path settings, missing or empty, is refused with the exact "is not set" message. |
| `ServerSettingsTests.Load_RefusesAModelFolderThatIsNotThere` | behavior | no | A missing model folder is refused with the exact message and is not created. |
| `ServerSettingsTests.Load_RefusesAServerCertificateWithoutItsKey` | behavior | no | A server .pfx without a private key is refused with the exact message. |
| `ServerSettingsTests.Load_RefusesAnAllowlistEntryThatIsNotASha256Thumbprint` | behavior | no | Allowlist entries that are empty, too short, too long, not hex, or colon-separated are refused with the exact message. |
| `ServerSettingsTests.Load_RefusesAnAuthorityFileThatIsNotACertificate` | behavior | no | An authority file holding text or a PKCS#12 file is refused as not a certificate. |
| `ServerSettingsTests.Load_RefusesAnEmptyAllowlist` | behavior | no | An allowlist with no entries is refused with the exact message. |
| `ServerSettingsTests.Load_RefusesAnyOtherAddress` | behavior | no | A missing, http, scheme-less, path-bearing, query-bearing, user-info-bearing, non-localhost DNS or malformed address is refused with a "SecretModel:Url must" message. |
| `ServerSettingsTests.Load_RefusesFoldersThatDifferOnlyInCase` | behavior | no | A model folder "models" and a journal folder "MODELS" are refused as overlapping. |
| `ServerSettingsTests.Load_RefusesJournalAndModelFoldersThatOverlap` | behavior | no | Equal or nested journal and model folders, including trailing separators and "./", are refused with the exact message. |
| `ServerSettingsTests.Load_RefusesTheWrongPassword_WithoutShowingIt` | behavior | no | A wrong, empty or missing password gives the exact "could not be read" message, which holds no password. |
| `ServerSettingsTests.ParseMode_IsAzureOnlyForAzure` | behavior | no | ParseMode gives Azure only for "Azure" in any case and with surrounding whitespace, and Home for null, empty, Home and other words. |
| `ServerTests.AbsentOrUnrecognizedMode_StartsInHomeMode_WhichNeverReadsTheHeader` | behavior | no | With Mode absent, empty, Home or unrecognized, the server starts, a forged X-ARR-ClientCert alone gets 401, and client-a's certificate is accepted. |
| `ServerTests.AcceptedCertificate_IsTheClientNamedByItsCommonName` | behavior | no | Over TLS, client-a's and client-b's certificates are accepted and the client id the server derives is each one's CN. |
| `ServerTests.AzureMode_RefusesToStart` | behavior | no | Mode "Azure" in any case or with spaces makes ServerHost.Create throw with the exact "not built yet" message. |
| `ServerTests.CertificatesFromTheTool_WorkWithTheServer` | behavior | no | With the server certificate, authority and allowlist from CertificateSet.Write, the running server accepts the allowlisted client-a and refuses client-b with 403. |
| `ServerTests.ClientId_NeverComesFromAHeaderOrTheQuery` | behavior | no | client-a's request naming client-b in the query and two headers is still identified as client-a. |
| `ServerTests.DevelopmentEnvironment_IsNeverUsed_SoNoErrorShowsItsDetails` | behavior, known answer | no | With ASPNETCORE_ENVIRONMENT=Development, the real server over TLS still runs as Production. An exception in a test endpoint gives 500 with a body of exactly `{"error":"internal"}` (the bytes in README §3.1, which the test cites), without the exception's message or type. |
| `ServerTests.ForgedHeaderAlone_IsAnsweredExactlyAsNoCertificate` | behavior | no | A request whose only certificate is a forged X-ARR-ClientCert header gets 401 with the same status, content type and body as one without the header. |
| `ServerTests.ForgedHeader_DoesNotChangeTheClient` | behavior | no | client-b's handshake certificate with a forged header for client-a is still identified as client-b. |
| `ServerTests.ForgedHeader_DoesNotHelpARejectedHandshakeCertificate` | behavior | no | An unlisted handshake certificate with a forged header for client-a still gets 403 certificate_not_accepted. |
| `ServerTests.Health_AnswersWithAnyOrNoCertificate_AndSaysNothingElse` | behavior | no | `GET /health` with no certificate, an allowlisted certificate, an unlisted one and one whose CN is a card number. Each must give 200, the documented content type, the exact body `{"status":"ok"}` and no `Server` header. |
| `ServerTests.LocalhostAddress_IsServed` | behavior | no | A server set to https://localhost on a free port listens on that port and answers /health and the client-id endpoint. |
| `ServerTests.MicrosoftLogs_AreOnlyWarningsOrWorse` | behavior | no | Across start, a few requests and stop, no Microsoft.* entry below Warning reaches the log. |
| `ServerTests.NoCertificate_Is401_WithoutRepeatingTheRequest` | behavior | no | For seven method and path pairs sent with no client certificate (one path holding a test card number), checks 401 with the JSON content type and body `{"error":"certificate_required"}` (README §3.1), and that no response header holds `1111` or the path. |
| `ServerTests.RejectedCertificate_Is403_AndOnlyItsReasonAndThumbprintStartAreLogged` | behavior | no | Starts a real Home-mode server over TLS and presents six refused certificates (unlisted, other authority, self-signed, expired, not yet valid, CN holding a card number). Each gets 403 `{"error":"certificate_not_accepted"}` with the JSON content type. The server writes exactly one log entry, a Warning that matches the expected text in full and names only the rejection reason and the first 12 characters of the SHA-256 thumbprint. The logs never hold the full thumbprint, the CN, the subject, the issuer or the serial number. |
| `ServerTests.UnknownPath_Is404_WithoutRepeatingIt` | behavior | no | With an accepted certificate, `GET /v1/4111111111111111` gives 404 with the JSON content type and body `{"error":"not_found"}` (README §3.1), and no response header holds `1111` or `/v1/`. |
| `ServerTests.WrongMethodOnHealth_Is405` | behavior | no | `POST /health` with no certificate. It must give 405, the documented content type and the exact body `{"error":"method_not_allowed"}`. |
| `SplitMix64Tests.Outputs_MatchThePublishedReference` | behavior, known answer | no | 50 outputs from the published seed match splitmix64.json, copied from the rand_xoshiro crate's test of the reference splitmix64.c. |
| `SplitMix64Tests.UnitInterval_IsTopBitsPlusOneTimes2ToTheMinus53` | behavior | no | For 1,000 draws, NextUnitInterval equals ((NextUInt64 >> 11) + 1) / 2^53 from a twin generator and lies in (0, 1]. |
| `TokenValidatorTests.DigitsOutsideTheBasicPlane_CountToo` | behavior | no | 16 mathematical bold digits (surrogate pairs) are classed as a long digit run. |
| `TokenValidatorTests.MalformedValues_AreRejected` | behavior | no | Empty values and prefix-only values, 23 or 25 hex, uppercase or non-hex, an unknown domain, a wrong-case prefix, surrounding spaces, a trailing newline, a suffix, and a short tok_card_ value are all Malformed and not valid. |
| `TokenValidatorTests.Null_IsRejected` | behavior | no | Null is Malformed and not valid. |
| `TokenValidatorTests.ShorterDigitRuns_AreMalformedNotFlagged` | behavior | no | 12-digit runs, and digit runs broken by letters, are Malformed rather than LongDigitRun. |
| `TokenValidatorTests.TokensFromTheTokenizer_AreValid` | behavior | no | Card, customer and merchant tokens made by the client tokenizer pass the server's validator. |
| `TokenValidatorTests.ValuesThatMayCarryACardNumber_AreFlagged` | behavior | no | Card numbers that are raw, spaced, hyphenated, dotted, slashed, split by no-break or zero-width spaces, full-width, tok_-prefixed, or 13 to 20 digits long are LongDigitRun and not valid. |
| `TokenValidatorTests.WellFormedTokens_AreValid` | behavior | no | One well-formed token in each of the four domains, plus one made only of digits, is Valid. |
| `VaultSecretTests.NoSecretModelAssemblyTheServerLoads_UsesAKeyedHash` | inspection | no | Builds SecretModel.Api in Debug and Release and reads the metadata of the SecretModel assemblies it references: none refers to a System.Security.Cryptography type outside X.509 and a four-type allowlist; a control confirms the scan finds HMACSHA256 in the client library. |
| `VaultSecretTests.TheServer_NeitherReferencesNorShipsTheClientLibrary` | inspection | no | In the Debug and Release build output of SecretModel.Api, the assembly-reference walk reaches SecretModel.Core but not SecretModel.Client, no SecretModel.Client.dll is present, and deps.json lists Core but not Client. |

## What the reviewers found

### Group 1: Hosting, EndToEnd

- Close call, `known answer` for fixed README literals (applies to 15 tests): I marked `known answer` only where the expected value is a documented example of a computed output, here example C of docs/formats/score-response-v1.md and the format's examples A to C. Fixed literals that README §3.1 and §3.2 prescribe were not counted, because they are the rule itself, written into the code as constants, and checking them is an ordinary behavior check. Those literals are the error bodies such as `{"error":"not_found"}`, `{"status":"ok"}`, the PossibleCardNumber body, the text "log entry withheld" and the verdict names. If the brief's "bytes documented in the README" is meant to cover such literals, these tests would also be `known answer`:
  - `ServerTests`: `Health_AnswersWithAnyOrNoCertificate_AndSaysNothingElse`, `NoCertificate_Is401_WithoutRepeatingTheRequest`, `RejectedCertificate_Is403_AndOnlyItsReasonAndThumbprintStartAreLogged`, `ForgedHeader_DoesNotHelpARejectedHandshakeCertificate`, `UnknownPath_Is404_WithoutRepeatingIt`, `WrongMethodOnHealth_Is405`.
  - `ServerScoreTests`: `ABrokenRequest_Is400_WithTheFirstBrokenRule` (reason names from docs/formats/journal-v1.md), `ACardNumber_Is400_AndNeverRepeated`, `ABodyOver4096Bytes_Is413`, `AContentTypeOtherThanJson_Is415`, `ADamagedProfile_Is500_WithNoDetail_AndLoggedByTypeOnly`, `AnyException_Is500_WithNoDetail_AndLoggedByTypeOnly`.
  - Others: `ScoreResponseTests.VerdictName_IsTheDocumentedName`, `LogGuardTests.AnEntryHoldingAPossibleCardNumber_IsWithheld_AtEveryLevel`, `ServerProcessTests.WithoutACertificate_TheServerProcessAnswers401_AndHealthAnswers200WithNothingElse`.
- Close call, the other direction: `ServerScoreTests.AnotherClientsProfile_IsNeverUsed_ForTheSameTokens` (ServerScoreTests.cs:95) and `ServerScoreTests.TheClient_ComesFromTheCertificate_NeverFromAHeaderOrTheQuery` (ServerScoreTests.cs:126) are about isolation, but each compares a whole answer byte for byte with documented example C, so I marked them `known answer` as well.
  - The warm halves of `AnotherClientsProfile_IsNeverUsed_ForTheSameTokens` (ServerScoreTests.cs:101-102), `WarmCard_GetsTheScorersAnswerForItsProfile_RepeatablyAndReadOnly` (ServerScoreTests.cs:69), `ServerIngestionTests.FilesWaitingAtStart_AreIngested_ThenTheCardIsScoredWarm` (ServerIngestionTests.cs:58-59) and `AssertScoredWarmAsync` (ServerIngestionTests.cs:152) get their expected values from the code's own FraudScorer, ScoreResponse and CardProfile. That fits what their names claim (the server gives the scorer's answer), but they cannot catch an error in the scorer or the writer.
- Content type taken from the code under test: every content-type assertion in this group compares with `ServerHost.JsonType`, the server's own constant (ServerHost.cs:34), not with the `application/json; charset=utf-8` that README and docs/formats/score-response-v1.md document. If that constant changed, these assertions would still pass, and no test in this group checks the literal. They are at ServerTests.cs:39, 63, 120, 240 and 254 and ServerScoreTests.cs:49, 149 and 355.
- `IngestionLoopTests.EachFileHandled_GetsOneLogLine_AndABadNameIsNeverLogged` (IngestionLoopTests.cs:189, 213): the "bad name is never logged" half can't fail here. The stand-in bad-name entry is `AuditEntry.BadName(Time, Sha256)`, which has no file name at all (AuditEntry.cs:59 and 103-104), so the loop is never given a name it could log. The real check is end to end, in `ServerIngestionTests.FilesWaitingAtStart_AreIngested_ThenTheCardIsScoredWarm` (ServerIngestionTests.cs:48 and 75).
- `ServerScoreTests.ABrokenRequest_Is400_WithTheFirstBrokenRule` (ServerScoreTests.cs:132-140): every row breaks exactly one rule, so "the first broken rule" (the order) is never tested here, only that each rule gets its own name. The order of card number before other rules is covered by the `tok_`-prefixed row of `ACardNumber_Is400_AndNeverRepeated`.
- `ServerProcessTests.ARestartOfTheServerProcess_ChangesNoAnswer_ByteForByte` (ServerProcessTests.cs:58-82): the test never checks that the answers before the restart are warm. A server that ignored stored profiles and always cold-started would give identical bytes both times and pass. That warm scoring happens is shown only by the separate `AsEdwinRunsIt_...` test.
- `ServerTests.DevelopmentEnvironment_IsNeverUsed_SoNoErrorShowsItsDetails` (ServerTests.cs:284-288): only the `EnvironmentName == "Production"` assertion depends on the environment. As I read ASP.NET Core's pipeline, the developer exception page that Development adds sits outside the server's own `UseExceptionHandler` (ServerHost.cs:104-107), so the 500 body would hold no details even in Development. The "SoNoErrorShowsItsDetails" assertions would pass with the behavior the name targets removed.
- Names that say "the server" for validator-level checks:
  - `ServerSettingsTests.Load_AcceptsAThumbprintInLowercaseWithSpaces_AndTheServerMatchesIt` (ServerSettingsTests.cs:253) builds a `ClientCertificateValidator` in the test, mirroring ServerHost.cs:89, rather than going through the server. "WithSpaces" also means only spaces around the entry, which are trimmed; spaces inside an entry would be refused.
  - `CertificateSetTests.Write_MakesAnAuthorityAServerAndClientsTheServerAccepts` (CertificateSetTests.cs:54, 58) likewise uses the validator, not the server.
  - The real server path for the tool's certificates is covered by `ServerTests.CertificatesFromTheTool_WorkWithTheServer`.
- `ServerIngestionTests.TheServersLoop_WaitsFiveMinutesBetweenRuns` (ServerIngestionTests.cs:133-135) reads the configured `Interval` property and does not observe a wait. The wait itself (IngestionLoop.cs:64) is timed only with a 100 ms interval, in `IngestionLoopTests.Runs_AreOneAtATime_...`. Together they cover it, but the name claims more than this test checks.
- TestCategory tags that don't match what the test checks (these feed the coverage matrix):
  - `ServerIngestionTests.AServerThatCantTakeItsAddress_NeverIngests` is tagged SM-AUTH-006, tenant isolation (ServerIngestionTests.cs:104), but checks nothing about one client reaching another's model.
  - `ScoreResponseTests.Write_ANumberThatIsNotFinite_IsRefused` is tagged SM-SCORE-008 (ScoreResponseTests.cs:68), which is about `fraud_score`, but it feeds a non-finite `window_log_likelihood` with `fraud_score` 0.5 and checks only that the writer throws.
  - `ScoreResponseTests.Write_TheDocumentedExamples_GiveTheDocumentedBytes` and `ScoreResponseTests.VerdictName_IsTheDocumentedName` are tagged SM-SCORE-006 (ScoreResponseTests.cs:32, 60). Neither exercises the verdict thresholds that requirement sets: the verdicts are given as inputs, and only their names are checked.

### Group 2: Journal, Text, Tokenization

- `JournalFileTests.TheResult_HoldsNoTextFromAQuarantinedLine` (tests/SecretModel.Tests/Journal/JournalFileTests.cs:514-524): Close call on the kind. The test never runs the reader. It only uses reflection to list the public instance property types of `QuarantinedLine` and `JournalReadResult`. That is not reading source text, so "Source text only" is `no`. Still, it checks how the code is declared rather than what it does, so I marked it `source rule`, not `behavior`. Its name also claims more than it checks: it would pass if the reader copied a quarantined line's text into `Records` (`JournalRecord` holds strings) or into a non-public member. Other tests do compare record lists exactly, which would catch the first case.
- `ReferenceTextTests.TableUnicodeVersion_MatchesTheGoldenFile` (tests/SecretModel.Tests/Text/ReferenceTextTests.cs:66-72): Close call on the kind. It compares one constant (`src/SecretModel.Core/Text/PythonLowercaseData.g.cs:12`) with the golden file and runs no lowercasing. I marked it `behavior, known answer` because it compares a value the code gives against a Python-generated file. It would pass with wrong table data as long as the label says 15.1.0. The three hash and vector tests are the ones that check the data.
- `ReferenceTextTests.KnownCases` (ReferenceTextTests.cs:74-82) and `ReferenceTextTests.LoneSurrogates_AreLeftUnchanged_AsPythonLeavesThem` (ReferenceTextTests.cs:84-92): Close call on `known answer`. The expected strings are typed by hand, not taken from a Python run like `lowercase.json`. The only source given is Python's `str.lower()`: the file header (line 3) for KnownCases, and the comment at line 91 for the surrogates. I counted them as known answers because that reference is named and independent of the C#. The values are the standard Unicode final-sigma and İ results.
- `JournalFileTests.Read_CrlfLineEndings_ReadTheSameAsLf` (JournalFileTests.cs:141-149), `JournalFileTests.Read_ALastLineWithoutANewline_IsRead` (JournalFileTests.cs:151-159), `AuditFileTests.Time_IsWrittenInUtc_ToTheSecond` (tests/SecretModel.Tests/Journal/AuditFileTests.cs:60-70) and `AuditFileTests.QuarantinedLines_AreWrittenInLineOrder` (AuditFileTests.cs:72-82): Close call on `known answer`. Each input is a variant of a documented example (CRLF endings, no final LF, a UTC-5 time with milliseconds, a shuffled order). The expected values are that example's documented records, reasons or bytes from docs/formats/journal-v1.md or audit-v1.md, and the documents state the rules that make the variants equivalent. I marked them `known answer` for that reason.
- `JournalFileTests.CategoryNames_AreTheDocumentsEightNames_InTheQuantizersGroupOrder` (JournalFileTests.cs:499-510): The names and their order match the list in docs/formats/journal-v1.md, which I took as the known answer. The group numbers also match `MCC_GROUPS` in reference/python/client/quantizer.py, but the test doesn't cite that file. Despite its class, the test calls only `Quantizer`, not the journal reader. The reader uses `Quantizer.CategoryNames` (src/SecretModel.Core/Journal/JournalFile.cs:367), so the link is indirect.
- `ClientTokenizerTests.Token_IsDomainPrefixPlusFirst24HexOfHmacSha256` (tests/SecretModel.Tests/Tokenization/ClientTokenizerTests.cs:56-74, helper at 157-161): I marked this `behavior` only. The expected tokens are computed at run time in the test, with the same .NET calls the implementation makes (`HMACSHA256.HashData`, `Convert.ToHexStringLower`, the first 24 characters). They are not fixed values. The test would catch a departure from the README SM-TOK-001 formula, but not a misunderstanding the test and the code share. The independent check is `Tokens_MatchThePythonReferenceGoldenVectors`.
- `JournalNamesTests.ClientIds_Are1To64Characters` (tests/SecretModel.Tests/Journal/JournalNamesTests.cs:72-78) and `JournalNamesTests.FileNames_Are1To100CharactersBeforeTheExtension` (JournalNamesTests.cs:132-138): The names promise a range of "1 to N", but each test checks only the upper bound (N valid, N+1 invalid). The lower bound is checked elsewhere: by the `""` and `".jsonl"` rows and the `"a"` and `"a.jsonl"` rows of the ThatBreak and ThatFollow tests.
- `JournalIngestorTests.TheAuditLog_HoldsCountsAndReasons_AndNoTransactionContent` (tests/SecretModel.Tests/Journal/JournalIngestorTests.cs:249-255) and `JournalIngestorTests.AFileWithABadName_MovesToQuarantineAsItsSha256_AndTheAuditRecordsNoName` (JournalIngestorTests.cs:579-580): The `DoesNotContain` checks come right after an exact `AreEqual` on the whole audit text, and that expected text holds none of the forbidden strings. Once the first assertion passes, they cannot fail. They are redundant but harmless, because the exact match already carries the "no content" check.
- `JournalIngestorTests.Records_AreGroupedByCustomerAndCard_AndOrderedBySeq`, `ALaterFile_IsMergedInSeqOrder_AndTheCardIsRetrainedOnItsFullHistory`, `AColdCard_IsTrainedWhenALaterFileBringsItTo14` and `WhenOnlyTheProfileCannotBeSaved_TheNextRunBuildsIt` (JournalIngestorTests.cs:83, 283-286, 311, 430, 494): The expected profile bytes come from `CardProfile.Build` and `CardProfileFile.Write`, and the expected symbols from `Quantizer.ToSymbol`, all in `src/`. The file header (lines 12-13) says so. These tests can therefore show only which history, in which order, ingestion trained on, not that the profile itself is right. That is why I marked them `behavior` only. Records_AreGrouped guards this properly: it asserts that the seq-order and file-order profiles differ (line 285).

### Group 3: Storage, Privacy

- `FileModelStoreTests.ADamagedProfileFile_IsReported_NotTreatedAsMissing` (FileModelStoreTests.cs:281) and `BlobModelStoreTests.ADamagedProfileBlob_IsReported_NotTreatedAsMissing` (BlobModelStoreTests.cs:328) are tagged SM-STOR-005 ("a restart must not change any score"). What they actually check is that a damaged profile is reported, not treated as missing, which is the last sentence of SM-STOR-007. Neither is tagged SM-STOR-007. The two history counterparts are correctly tagged SM-STOR-008.
- `BlobAuditLogTests.TheIngestor_StoresTheSameBytes_OnTheAzureStores_AsOnTheHomeStores` (BlobAuditLogTests.cs:181) is tagged SM-STOR-004 ("two App Service instances scoring the same transaction return identical results"). It scores nothing and uses one Azure store object of each kind; it compares the bytes Home mode stores with the bytes Azure mode stores. Both runs also read the journal through FolderJournalSource, so BlobJournalSource isn't involved. The name says "stores", so the name itself is accurate.
- Some tests tagged SM-STOR-001 (path derived only from the client hash and tokens) have no assertion about a path or blob name and would pass with any naming scheme: `BlobModelStoreTests.Get_WhenNothingIsStored_ReturnsNull` (BlobModelStoreTests.cs:70), `FileModelStoreTests.Get_WhenNothingIsStored_ReturnsNull` (FileModelStoreTests.cs:37), `BlobModelStoreTests.AMissingContainer_IsAnError_NotAMissingProfile` (BlobModelStoreTests.cs:96) and `BlobHistoryStoreTests.AMissingContainer_IsAnError_NotAMissingHistory` (BlobHistoryStoreTests.cs:85).
- `BlobJournalSourceTests.Read_GivesTheListedVersion` (BlobJournalSourceTests.cs:210-219): the name says more than the test checks. The blob only ever has one version, so the test would still pass if ReadAsync ignored the listed ETag and read whatever is current. Only `Read_OfAFileChangedOrRemovedSinceItWasListed_FailsWithoutNamingIt` checks that the listed version is held to.
- `BlobJournalSourceTests.List_GivesOnlyJsonlBlobsDirectlyInEachClientFolder_InOrdinalOrder_WithTheirETags` (BlobJournalSourceTests.cs:154-178): the file's own comment (lines 100-101) says Azurite already lists in name order. So the "InOrdinalOrder" part would most likely still pass with the source's sorting removed. Only `List_SortsClientsAndFilesByName_WhateverOrderTheListingComesIn` can catch a missing sort.
- `ForbiddenIdentifierTests.ServerSource_HasNoForbiddenIdentifiers` (ForbiddenIdentifierTests.cs:13) and its scanner (ForbiddenIdentifierScanner.cs): I checked the word splitting. Identifiers really are split into words (WordPattern, line 25) and compared as whole words (lines 65-73), so this isn't a substring search and the answer is `no`. It has two gaps that no row in `ForbiddenIdentifiers_AreFound` covers. First, plurals and other inflected forms are not hits: `CardNumbers`, `cardholders` and `Pans` give the words `numbers`, `cardholders` and `pans`, and `PANs` splits into `pa` and `ns`. Second, a name declared inside an interpolation hole (a lambda parameter, `out var` or a pattern variable) is never scanned, because the whole interpolated string is blanked (line 121). The header (lines 8-9) assumes a hole only uses names declared elsewhere.
- Close call, marked known answer: `BlobAuditLogTests.TwoClients_HaveSeparateLogs` (BlobAuditLogTests.cs:97-98), `BlobAuditLogTests.AnAppendThatLostTheRaceToStartTheLog_FailsLoudly_AndLeavesTheWinnersLine` (144), `BlobAuditLogTests.AnAppendThatLostARace_FailsLoudly_AndDropsNoOtherWritersLine` (159), `FileAuditLogTests.TwoClients_HaveSeparateLogs` (FileAuditLogTests.cs:62-63) and `BlobJournalSourceTests.Ingestor_TakesTheClientFromTheFolder_AndKeepsClientsApart` (BlobJournalSourceTests.cs:404) are about isolation or races. They still compare the stored bytes with `AuditFileTests.DocumentedLines`, the fixed example from docs/formats/audit-v1.md (cited in AuditFileTests.cs:6-9), so they meet the definition. Their own files don't name that document.
- Close call, marked behavior only: `BlobModelStoreTests.Put_WritesOneBlob_NamedFromTheKeyOnly` (BlobModelStoreTests.cs:86) and `FileModelStoreTests.Put_WritesTheProfileFile_AtThePathFromTheKeyOnly` (FileModelStoreTests.cs:53) expect the literal SHA-256("abc"). Unlike the history and audit-log tests, they don't say where that value comes from, and their content expectation is CardProfileFile.Write, the same code the store calls. With a FIPS 180-2 citation they would count as known answer.
- Close call, marked source rule: `ForbiddenIdentifierTests.ForbiddenIdentifiers_AreFound`, `ForbiddenIdentifierTests.OtherWords_CommentsAndStrings_AreNotHits`, `ForbiddenIdentifierTests.Hits_ReportTheirLineNumber` and `ForbiddenIdentifierTests.UnsupportedRawStringLiteral_Throws` (ForbiddenIdentifierTests.cs:53, 73, 80, 90) run nothing in src/ or tools/. They test the test-project helper ForbiddenIdentifierScanner on C# snippets read as text, so they fit "source rule" (the machinery behind one) better than "behavior".
- Close call, marked source rule: `VaultSecretTests.TheServer_NeitherReferencesNorShipsTheClientLibrary` and `VaultSecretTests.NoSecretModelAssemblyTheServerLoads_UsesAKeyedHash` (VaultSecretTests.cs:26, 41) run no server code and read no source text. They read compiled assembly metadata and SecretModel.Api.deps.json, a static check of what the server is built from, which is closest to "source rule". Two coverage limits: SM-OPS-003 says "under any configuration", but neither test looks at configuration (settings files or environment). And the keyed-hash check recognizes an HMAC only by type and member names (lines 88, 97).
- Close call, marked behavior only: in `TokenValidatorTests.ValuesThatMayCarryACardNumber_AreFlagged` (TokenValidatorTests.cs:77-96), several inputs are README SM-PRIV-002's own examples, and the published Visa test card number is among them. But the expected value is the rule's verdict (LongDigitRun), not a fixed output from an independent computation.

### Group 4: Scoring, Hmm, Features

- `CardProfileTests.Model_IsTrainedOnTheOlderPartOnly` (tests/SecretModel.Tests/Scoring/CardProfileTests.cs:24, :32): `Assert.AreEqual(101, trainLength)` checks the test's own arithmetic from line 24. It never touches `src` and cannot fail. The model expectation (lines 28-30) is built with `CreateRandom`, `Train` and `Smooth` from the code under test. It shows that Build trains on the first 101 symbols, but it would not catch a fault shared with those methods.
- `CardProfileTests.SmoothedEmissions_AreTheDocumentedMixture` (tests/SecretModel.Tests/Scoring/CardProfileTests.cs:85-88): q comes from the code's own `CardProfile.FeatureBackoff`, so only the 0.7/0.3 weights are checked. No test in this group checks q against README SM-SCORE-013's definition (the product of four per-feature marginals, each floored with mu). `CardProfileTests.FeatureBackoff_IsADistribution_ForEveryState` (same file, :65-67) checks only that q sums to 1 and is positive, which a uniform q would also pass. Line 91 checks transition column 0 only.
- `FraudScorerTests.Window_IsTheLastWMinus1HistorySymbolsPlusTheNewOne` (tests/SecretModel.Tests/Scoring/FraudScorerTests.cs:33-34): it checks only `profile.RecentSymbols`, which `CardProfile.Build` sets (not the scorer), and the path length. Nothing shows that the new symbol 7 is in the scored window, so a scorer that scored the last W history symbols and ignored the new one would pass. `WindowLikelihood_IsConditionedOnTheWholeHistory_AndDividedByW` covers the new symbol for the likelihood only.
- `FraudScorerTests.ScoringUsesTheProfilesW_WhateverTheOptionsSay` (tests/SecretModel.Tests/Scoring/FraudScorerTests.cs:86-87): only the Viterbi path length shows which W was used. If `FraudScorer.Score` divided the window log-likelihood by `options.WindowLength` (src/SecretModel.Core/Scoring/FraudScorer.cs:87), this test would still pass. So would every other scoring test in this group, because all of them score with options whose W equals the profile's.
- `FraudScorerTests.Result_HasTheViterbiPath_AndThe5thTo95thPercentileRange` (tests/SecretModel.Tests/Scoring/FraudScorerTests.cs:236-237): the path is checked only for its length and state range, not for being the most likely path. With the default W = 1 it is a single state. `ViterbiPath_IsConditionedOnTheHistory_NotOnPi` checks the actual path.
- `ConditionalLikelihoodTests.Steps_SumToTheLogLikelihood_AndMatchTheExactFixture` (tests/SecretModel.Tests/Hmm/ConditionalLikelihoodTests.cs:23-24): only the sum of the steps is compared with the exact fixture. Apart from step 0 (in `FirstStep_...`), the individual steps are never checked against independent values, so steps split wrongly but with the right total would pass. Line 24 compares against `LogLikelihood`, which runs the same private `Forward` routine (src/SecretModel.Core/Hmm/HiddenMarkovModel.cs:118, :133), so it adds little.
- `FraudScorerTests.SyntheticShoppers_AreReproducible` (tests/SecretModel.Tests/Scoring/FraudScorerTests.cs:124-128): it is tagged SM-SCORE-004 but runs only tools/SecretModel.Synthetic, no scoring code. It supports the discrimination test's data rather than checking discrimination.
- `CardProfileFileTests.File_HoldsOnlySymbolsCountsAndModelParameters` (tests/SecretModel.Tests/Scoring/CardProfileFileTests.cs:100-108): the second item of each `allowed` pair ("observation symbols", "model parameter" and so on) is never asserted. The test checks property names, their order and that values are numbers, so it cannot tell a symbol from any other number. The claim in its name rests on the property names.
- `CardHistoryFileTests.Read_AFileThatBreaksTheFormat_IsRejected` (tests/SecretModel.Tests/Scoring/CardHistoryFileTests.cs:117): it checks only the exception type, not the reason, unlike the profile and model reader tests. A row can pass by being refused for a different rule than the one it targets. For example, row 103's 13-digit seq is refused by the 12-digit text check in src/SecretModel.Core/Scoring/CardHistoryFile.cs:139 before the range check in CardHistory runs.
- Kind, close calls marked `known answer`: `QuantizerTests.Pack_FollowsTheSpecFormula` (its name cites the README SM-QNT-001 formula, and each row is an exact value of it), `CardProfileTests.TooShortAHistory_IsRejected_AtTheDocumentedMinimum` (14 is worked out in the comment at CardProfileTests.cs:50 and stated in README section 8.2, though the README attributes it to `CardProfile.MinimumHistoryFor`), and `ConditionalLikelihoodTests.FirstStep_IsTheMarginalProbabilityOfTheFirstSymbol` (the exact sum is worked out in the comment at ConditionalLikelihoodTests.cs:34 from the golden fixture). My rule: `known answer` only where the main expected values come from a golden or published file, a docs/formats example, a README table or formula that the test names, or an exact computation shown in the test.
- Kind, close calls marked `behavior` only, because the test computes a spec rule's values at chosen inputs but names no table, example or worked computation: `QuantizerTests.TimeBucket_Boundaries` and `FraudScorerTests.DefaultThresholds` (their values follow README SM-QNT-003 and SM-SCORE-006), `FraudScorerTests.BaselineTail_CountsTiesAsAtMostAsLikely` (its fractions are exact values of the README SM-SCORE-011 formula, but the derivation is not shown), `QuantizerTests.UnknownCategory_MapsToGroup7` (README SM-QNT-004), and `QuantizerTests.KnownCategory_MapsToItsGroup_IgnoringCase`. The last one's groups match `MCC_GROUPS` in reference/python/client/quantizer.py, but the test cites no source and README section 5 has no group table. If README requirement text counts as a named source, these five become `known answer`.
- Kind, close calls marked `behavior` only, because they check spec constants or input values rather than computed known answers: `FraudScorerTests.ColdStart_IsReview_WithZeroConfidence_AndItsFactor`, `CardProfileTests.Defaults_AreTheMeasuredSettings`, `HiddenMarkovModelTests.Defaults_Are5StatesAnd512Symbols_AndBothAreConfigurable`, `HiddenMarkovModelTests.StateWithNoExpectedVisits_KeepsItsRows_InsteadOfDividingByZero` (the kept rows are its own inputs; only the 2/6 is counted in its message), and `FraudScorerTests.HistoryLength_DecidesWhetherReviewAndFraudArePossible`. For the last one, README section 7.1 gives 85 and 200 as measured by the study tool, which runs the code under test, though both also follow exactly from SM-SCORE-012 and SM-SCORE-014. One more point: `ColdStart_...` asserts a fraud score of 0.5 (FraudScorerTests.cs:140), which README SM-SCORE-005 does not specify. That value is the code's own choice of halfway between the thresholds (src/SecretModel.Core/Scoring/FraudScorer.cs:73-74).

### Group 5: Harness, Verification

- All ten `CoverageMatrixTests` methods (CoverageMatrixTests.cs:311-341, 412-431): close call on kind. None of them runs code in `src/` or `tools/`. They parse README.md, coverage-matrix.md, breaks.json and break-run.json, and they read the test assembly's `[TestCategory]` attributes by reflection. That is a static check of the repository, so I put them under `source rule`, because they inspect instead of running anything. They are not substring checks of source code, so "Source text only" is `no`. `EveryCell_HoldsOneOfItsAllowedValues` (lines 113-116) allows `source rule` only on SM-PRIV-006's row, so the matrix cannot record this classification for SM-VER-001, -003 and -005. The owner needs to decide which kind those rows should carry.
- `CoverageMatrixTests.EveryCell_HoldsOneOfItsAllowedValues` (CoverageMatrixTests.cs:98-130): the name says every cell, but the test checks only Status, Kind, "Added in" and whether a Not met row has a note. Load throws on Tests cells that are not in backticks, other tests check Fresh break, Requirement and the untagged table's README-section cells, and nothing checks the Note cell of a met row.
- `CoverageMatrixTests.AMetRequirement_HasTestsAKind_AndThePullRequestsThatAddedThem` (CoverageMatrixTests.cs:144-147): "the pull requests that added them" is checked only as a non-empty, well-formed `#N` list. The test can't tell whether those pull requests added the tests or recorded them failing (README §12.1 line 1022). The CI-record exception (line 150) accepts any note containing "CI run" plus digits.
- `CoverageMatrixTests.EveryRecordedBreak_IsInTheBreakList_BuiltAndFailedATest` (CoverageMatrixTests.cs:204-225), and likewise `EachRowsFreshBreaks_AreItsRecordedBreaks_AndAMetRowsFailedOneOfItsTests`: "built and failed a test" means that break-run.json says so (`build_exit`, `failed_cases`, `failed_tests`). Nothing re-runs a break, so a hand-edited record would pass. This test also doesn't require the failed tests to belong to the break's requirement. Only the second test does that, and only for met rows.
- `CoverageMatrixTests.EachRowsTests_AreExactlyTheTestMethodsCarryingItsId`, `EveryTestCategory_IsARequirementInTheReadme` and `EveryTestWithoutARequirementId_IsListed_WithASectionOfTheReadme` (CoverageMatrixTests.cs:420): categories are read only from method attributes. A requirement ID put on a test class as `[TestCategory]` would be missed, and its tests would count as untagged. No class in the current tests does this, so the gap is latent.
- `HarnessCommandTests.Journal_WritesTheFile_AndPrintsItsPath` (HarnessCommandTests.cs:38-40): the expected file bytes come from `HarnessData.WriteJournal`, the same code the command calls. The test checks that the command passes its arguments through and writes the file, not the journal's content. Content correctness rests on `HarnessDataTests`.
- `HarnessScoreTests.Score_AgainstTheRealServer_CountsEveryAnswer_AsTheScorerGivesThem` (HarnessScoreTests.cs:195-218): the expectation is built with code under test: `HarnessData.ScoredPurchases`, `HarnessCounts.For` (line 208) and `HarnessCounts.Write` (line 102). A Habitual/Takeover mix-up in `HarnessCounts.For` would produce the same wrong counts on both sides and pass. It would also pass `Score_AClientTheServerRefuses_CountsEveryAnswerAsFailed`, where both kinds have 200 failed. Only `HarnessScriptTests.AgainstTheRealHomeModeServer_EveryCheckPasses_Exit0` would catch it.
- `HarnessDataTests.Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken` (HarnessDataTests.cs:69) and `HarnessDataTests.ScoredPurchases_SameArguments_GiveTheSameList` (HarnessDataTests.cs:180-182): determinism is compared only within one process. Randomness fixed per process, such as .NET's per-process string hash seed, would pass. README §11.1 (line 970) promises the same file byte for byte across runs, and no test in this group pins a harness journal's bytes to a fixed value.
- `HarnessScoreTests.Score_RefusesBadSettings_Exit2_RepeatingNothing` (HarnessScoreTests.cs:171): for the "no password" row, the password assertion checks for the text "(no password)", which the tool never writes, so that assertion can't fail on that row. The other assertions on the row still can.
- `HarnessScriptTests.ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing` (HarnessScriptTests.cs:323) and `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing` (HarnessCommandTests.cs:94-95): "RepeatingNothing" is checked only for the card number, plus "bogus" in the command test. Other typed values, such as the missing paths, "-Bogus" in the script test, or "0", are never checked to be absent from the output, so the names claim more than the tests check.
- Close calls on `known answer`: I counted only tests whose expected text or values are the documented examples of `docs/formats`. That covers both `*_TheDocumentedExamples_*` tests, `Answer_TheLockedFormatsExamples_AreRead`, `Score_AClientTheServerRefuses_CountsEveryAnswerAsFailed` (example B, documented as this exact case) and `Negative_AgainstTheRealServer_GetsEveryAnswerTheServerMustGive` (example A). `HarnessDataTests.FileName_IsTheApprovedName_AndFollowsTheJournalNameRule` is `behavior` only: README §11.1 gives the pattern `harness-seed{seed}-cards{cards}.jsonl`, not these names as examples, so the expected strings are the test's own instances of that pattern.

### Group 6: Verification (the five SM-VER-002 tests)

- All five (tests/SecretModel.Tests/Verification/CoverageMatrixTests.cs:38, 451-490, 533-536, 549-552): every test gets its inputs from one shared `Lazy<Sources>`. It loads the README, coverage-matrix.md, breaks.json, break-run.json and review.md together, and it throws if any of them is missing or malformed: a table row with the wrong number of cells, or a test name without backticks. `Lazy` keeps that exception, so all 15 CoverageMatrixTests fail at once. A deliberate break for SM-VER-002 that deletes or garbles review.md would make these tests fail without showing that any of their own assertions can fail. A break that counts for one of these tests has to change a value that test checks and leave the files readable. breaks.json and break-run.json are left out of the copy, so I couldn't check whether the recorded breaks do this.
- `CoverageMatrixTests.EachRequirementsKind_IsTheKindsTheReviewGaveItsTests` (CoverageMatrixTests.cs:362-366): if any of a row's tests is missing from the review or marked "not reviewed", the test skips the whole row. It doesn't compare the row against the tests that were reviewed. So while the review is incomplete, the only check on that row is the "review"-kind rule (line 356), and the test passes when every entry is "not reviewed". The name says it checks every requirement's kind. That only becomes true together with SmVer002_IsMetOnlyWhenEveryTestIsReviewed_AndNoneChecksOnlySourceText, which keeps SM-VER-002 not met until every test is reviewed. This test can't ensure it on its own.
- `CoverageMatrixTests.EveryReviewEntry_HoldsAllowedValues_AndAReviewedOneSaysWhatItChecks` (CoverageMatrixTests.cs:312-320): "says what it checks" only means the cell isn't empty. Nothing links "Source text only" to the kind either. An entry marked "yes" whose only kind is "behavior" or "known answer" is a contradiction, and it passes.
- `CoverageMatrixTests.SmVer002_IsMetOnlyWhenEveryTestIsReviewed_AndNoneChecksOnlySourceText` (CoverageMatrixTests.cs:384-394): it only looks at entries that are in review.md. A test missing from review.md isn't caught here, only by TheReview_ListsEveryTestMethod_OnceInOrdinalOrder, so "every test is reviewed" holds only with both tests together. While the row is "Not met", its only check is that the SM-VER-002 row exists (line 384). Its conditional name says as much.
- The spec doesn't describe what these tests enforce (README.md:1017-1026, 1033-1035, 1078): README §12.1 lists what CoverageMatrixTests checks for SM-VER-001, -005 and -003, but nothing for SM-VER-002. It says the review records its finding "in the matrix", but these five tests need a separate file, docs/verification/review.md, with its own table and summary line. The newest revision entry is v0.29 (2026-11-30), but the test file says these checks were added on 2026-12-01 (CoverageMatrixTests.cs:13-16). The comment at line 34 cites docs/verification/README.md for the order of the kinds. That folder is left out of the copy, so I couldn't check whether it describes review.md.

### Group 7: Scoring (one test changed in #33)

1. `FraudScorerTests.ScoringUsesTheProfilesW_WhateverTheOptionsSay` (tests/SecretModel.Tests/Scoring/FraudScorerTests.cs:81): the name claims more than the test checks. The options' W is not ignored whatever it says. `FraudScorer.Score` calls `options.Validate()` (src/SecretModel.Core/Scoring/FraudScorer.cs:65), which throws for `WindowLength` below 1 (src/SecretModel.Core/Scoring/ScoringOptions.cs:82), even when the profile is valid. The test only tries 1, 3 and 5 (FraudScorerTests.cs:96).
2. Same test, measured against its tag SM-SCORE-003: the README (README.md:491) says unlike lengths must be impossible "by construction, not by convention", and that "scoring takes no window length". In fact `FraudScorer.Score(CardProfile?, int, ScoringOptions)` takes an options record with a `WindowLength` property (ScoringOptions.cs:28), and the test passes W = 1 and W = 5 into it (FraudScorerTests.cs:86, 98). The test shows that the scorer ignores that value at run time, which is a convention. It cannot show the by-construction clause, and the code's signature contradicts that wording.
3. Same test, line 93: the expected window log-likelihood comes from `profile.Model.StepLogLikelihoods`. That is the same `HiddenMarkovModel` method the scorer itself calls (FraudScorer.cs:87), here on the whole history instead of on the filtered state plus the window. The value is not independent: it relies on SM-HMM-012's equivalence, and a fault shared by both paths would cancel. So the test is `behavior` only, not `known answer`. This was not a close call: no independent source is named.
4. Same test, lines 95 to 109: in the w = 3 pass, `asBuilt` is compared with a second call that uses identical options. Those ten comparisons only show determinism, not how W is handled. The W handling is tested only by the w = 1 and w = 5 passes, plus lines 86 and 89. Line 88 (`profile.WindowLength == 3`) checks `CardProfile.Build`, not scoring. None of this makes the test vacuous: the guard on line 94 (expected < 0) makes sure that dividing by 1 or 5 instead of 3 would change the value.

### Group 8: Privacy (the five SM-PRIV-006 tests, scanner changed in #34)

1. **Kind, close call (ForbiddenIdentifiers_AreFound, Hits_ReportTheirLineNumber, OtherWords_CommentsAndStrings_AreNotHits, UnsupportedRawStringLiteral_Throws).** These four run code and check its results, but the code they run is `ForbiddenIdentifierScanner` in `tests/SecretModel.Tests/Privacy/ForbiddenIdentifierScanner.cs`, which is test infrastructure, not code in `src/` or `tools/`. No product code runs; their input is C# source text. I marked them `source rule` because they verify the text checker that SM-PRIV-006's source rule depends on, and calling them `behavior` would suggest a product behavior was tested. None is `known answer`: the expected identifiers and the line number are hand-written, with no independent source cited. All five answer `no` to "source text only" because the scanner really works on words, not substrings: it blanks comments, string and char literals and directives (`RemoveNonCode`, lines 95-160), splits each identifier with `WordPattern` (line 29; `Words`, lines 60-61), and compares whole words, singularized (`ForbiddenReason` and `Singular`, lines 63-89). So `Span` and `expand` are not hits, as the README requires.

2. **ServerSource_HasNoForbiddenIdentifiers checks less than its name says.** The scanner's number-literal branch (`ForbiddenIdentifierScanner.cs` lines 141-152) starts at a digit and blanks every letter, digit, `_` and `.` that follows. In a range that starts with a number literal, such as `a[1..pan]` or `items.Take(0..cvv)`, the identifier after `..` is blanked and never scanned. That is ordinary, valid C#, and it contradicts the header's claim (lines 13-14) that the scanner never skips code silently. None of the scanner tests puts a number literal next to an identifier; the only number row is the negative `int x = 0x3A3;` (`ForbiddenIdentifierTests.cs` line 86), so this gap would not be caught.

3. **Smaller gaps in the same scan, less likely in practice.** Whole preprocessor lines are blanked (`ForbiddenIdentifierScanner.cs` lines 103-107), so conditional-compilation symbols in `#define` and `#if` are never scanned. An identifier that uses a Unicode escape (for example `pan`, which is legal C# for `pan`) is cut at the backslash by `IdentifierPattern` (line 25) and is not matched. Neither case is covered by a test or mentioned in the scanner's header.

### Group 9: Privacy (the five SM-PRIV-006 tests, scanner changed in #36)

1. **Kind, close call (`ForbiddenIdentifiers_AreFound`, `Hits_ReportTheirLineNumber`, `OtherWords_CommentsAndStrings_AreNotHits`, `UnsupportedRawStringLiteral_Throws`).** These four tests run `ForbiddenIdentifierScanner`, which lives in the test project (`tests/SecretModel.Tests/Privacy/ForbiddenIdentifierScanner.cs`), not in `src/` or `tools/`. I chose `behavior` because the scanner is the check SM-PRIV-006 itself names ("Enforced by a test that splits identifiers into words") and these tests run it and check its results. None of the other kinds fits: they read no repository source and inspect no records or types. Even so, they test the checker, not the server. Whether the server source follows the rule depends only on `ServerSource_HasNoForbiddenIdentifiers`.
2. **Kind, close call (not `known answer`) for `ForbiddenIdentifiers_AreFound` and `OtherWords_CommentsAndStrings_AreNotHits`.** Some rows repeat the README's own SM-PRIV-006 examples (`CardNumbers`, `PANs`, `a[1..pan]`, `1.Pan()`, `pan`, a zero-width joiner; `Span` and `expand` as non-hits; `#region`/`#error` text not scanned). But the README only says whether each one is a hit. It gives no value for the reported identifier string that the test compares, and the test does not cite the README as the source of its expected values. Most rows are the author's own cases. So: `behavior` only.
3. **Source text only = `no` for `ServerSource_HasNoForbiddenIdentifiers`, checked as the brief asks.** The scanner does split identifiers into words. `RemoveNonCode` (ForbiddenIdentifierScanner.cs lines 121-192) first blanks comments, string and char text, numbers and the text of directives other than define/undef/if/elif. `IdentifierPattern` (line 40) then extracts whole identifiers. `NameAsCompiled` (lines 82-88) decodes escapes and drops formatting characters. `WordPattern` (line 47) splits each identifier on case and digit boundaries. `ForbiddenReason` (lines 90-108) compares whole words, plus `card` followed by `number`/`holder`. So `Span`, `expand` and `Company` are not hits. The test makes two assertions, both at ForbiddenIdentifierTests.cs lines 21 and 32: a file count of at least 5, and an empty hit list. Neither is a substring search.
4. **`OtherWords_CommentsAndStrings_AreNotHits` would pass if the scanner returned nothing** (ForbiddenIdentifierTests.cs lines 113-116). It can only catch false positives. The file header (lines 5-6) says a scanner that found nothing "would fail here". That holds for `ForbiddenIdentifiers_AreFound` and `Hits_ReportTheirLineNumber`, not for this test. Two of its rows, `"char c = 'p';"` (line 103) and `"int x = 0x3A3;"` (line 105), contain no forbidden word however they are read, so they can only fail if the scanner throws.
5. **`UnsupportedRawStringLiteral_Throws` tests only one form** (line 132): a plain `"""` literal. Interpolated raw strings (`$"""`, `$$"""`) reach the same throwing branch (ForbiddenIdentifierScanner.cs lines 292-299), but no test covers them. This is minor.
6. **`ServerSource_HasNoForbiddenIdentifiers` scans only `*.cs` files** (line 18). A conditional-compilation symbol defined in a project file (`<DefineConstants>` in a `.csproj` or `Directory.Build.props`) is never scanned. It would be caught only where a `#if`/`#elif` in a `.cs` file uses it. That matches the README's SM-PRIV-006 text, which names only directive lines. It is narrower than the repository's CLAUDE.md rule, which covers any "conditional-compilation symbol in `src/`". No such symbol exists today: I read the three `src` project files and `Directory.Build.props`.

### Group 10: eight methods changed for assertions that couldn't fail (#37)

1. `CardProfileTests.Model_IsTrainedOnTheOlderPartOnly` (tests/SecretModel.Tests/Scoring/CardProfileTests.cs:25-34): the expected model comes from the code under test. Lines 29-31 call HiddenMarkovModel.CreateRandom, Train and CardProfile.Smooth, the same calls Build makes (src/SecretModel.Core/Scoring/CardProfile.cs:151-154). That is enough for what the name claims, which data the model was trained on, but it is no independent check of training or smoothing. The split length on line 25 uses the code's own formula (CardProfile.cs:204-205); the literal 101 on line 33 anchors it. The baseline half of SM-SCORE-012, the category the test carries, is checked by count only (line 34). A baseline built from any 49 windows, for example the 49 oldest ones inside the training part, would still pass.

2. `ForbiddenIdentifierTests.OtherWords_CommentsAndStrings_AreNotHits` and `ForbiddenIdentifierTests.UnsupportedRawStringLiteral_Throws` (ForbiddenIdentifierTests.cs:97-139): the kind was a close call. The scanner lives in the test project (tests/SecretModel.Tests/Privacy/ForbiddenIdentifierScanner.cs), not in src/ or tools/. So neither test runs code under test in the brief's sense, which rules out `behavior`. Both hand C# text to a text scanner that never compiles or runs it, so I chose `source rule`. Source text only is `no` for both:
   - Their assertions check the scanner's hits, or its exception, on inline snippets. They don't check the repository's code files.
   - The scanner really splits identifiers into words (`Words` and `WordPattern`, lines 47 and 78-79). `ForbiddenReason` (lines 90-108) checks single words and the card+number and card+holder pairs, with plurals handled at lines 111-116. It is not a substring search.

   On its own, OtherWords would also pass with a scanner that never reports anything. Its complement is ForbiddenIdentifiers_AreFound, as the file header says (lines 6-9).

3. `HarnessScoreTests.Score_RefusesBadSettings_Exit2_RepeatingNothing` (tests/SecretModel.Tests/Harness/HarnessScoreTests.cs:146-176): the name claims more than the test checks. Each row checks only three things: the one setting it changes (line 172), the password (line 175) and 4111111111111111 (line 171).
   - In the "no password" and "a wrong password" rows (lines 146-147), the changed setting is `--url`, set to its own default. The value checked is therefore the URL, not the value at issue.
   - The client .pfx path and the server thumbprint are checked only in the rows that change them. A wrong-password message that repeated the .pfx path would pass.
   - Line 171 can fail only in the "not an address" row, where line 172 checks the same value.

   The kind is `behavior` only: exit code 2 is documented in README §11.1, but the expected messages are the tool's own strings and appear in no independent source.

4. `IngestionLoopTests.EachFileHandled_GetsOneLogLine_AndTheBadNameLineNamesOnlyTheClient` (tests/SecretModel.Tests/Hosting/IngestionLoopTests.cs:181-219): the test carries SM-PRIV-005, but no value that fails SM-PRIV-002 ever reaches the loop.
   - A bad-name entry carries no name (`AuditEntry.BadName`, line 192).
   - The logger is the test's CapturedLogs, attached directly (lines 236-239), without the server's GuardedLoggerProvider.

   So the test shows that the bad-name line names only the client and holds no hash. It does not show that a card-number-like value is kept out of the log. The comment at lines 185-186 says that end-to-end check is in ServerIngestionTests, which is not in this group. Line 219 can't fail once the exact comparison on line 218 has passed.

5. `JournalIngestorTests.AFileWithABadName_MovesToQuarantineAsItsSha256_AndTheAuditRecordsNoName` and `JournalIngestorTests.TheAuditLog_HoldsCountsAndReasons_AndNoTransactionContent` (tests/SecretModel.Tests/Journal/JournalIngestorTests.cs:229-256 and 571-584): the kind was a close call between `behavior` and `known answer`. Each test writes its exact expected audit line by hand, in the shape docs/formats/audit-v1.md specifies, with the hash from .NET's SHA256 rather than from the code under test. But neither line is one of the format's documented examples (audit-v1.md:58-63), and neither test names a source for it, so I chose `behavior` only. The DoesNotContain checks (lines 250-254 and 580) are covered by the exact comparisons that follow them (lines 256 and 581) and add no failure case of their own. Per the file header (lines 1-2), they come first only so that a failure names the leak.

6. `ServerTests.DevelopmentEnvironment_IsNeverUsed_SoNoErrorShowsItsDetails` (tests/SecretModel.Tests/Hosting/ServerTests.cs:262-291): I chose `known answer` because the expected body `{"error":"internal"}` is the exact text README §3.1 gives, and the assertion message cites that section (line 290). That was a close call: it is a one-line documented constant, not a computed golden value. Separately, the body assertions probably don't depend on the environment. ServerHost registers its own exception handler (src/SecretModel.Api/Hosting/ServerHost.cs:104-107), which runs inside the developer exception page that ASP.NET Core adds in Development. A server that ran as Development would therefore probably still answer `{"error":"internal"}`. The assertion that would catch such a regression is line 285 (EnvironmentName is "Production"), backed by ServerHost.cs:57-61. The test can still fail, but the "So" in its name overstates how much the body check depends on the environment. I judged this from the code only; nothing was run.

### Group 11: one method changed again after group 10 (#37)

1. Kind (close call): the expected log lines are fixed literals (tests/SecretModel.Tests/Hosting/IngestionLoopTests.cs lines 211-217), but no independent source gives their exact wording. README §3.3 says only what a line contains (file, client, outcome, counts, "delete it by hand", no bad name), and no file in `docs/formats` covers log lines. So this is `behavior` only, not `known answer`.

2. The `SM-PRIV-005` TestCategory (line 182) claims more than this test can show. SM-PRIV-005 is about fields that failed SM-PRIV-002, and no value in the test fails it: the SHA-256 constant (line 23), the file names and the client ids contain no run of 13 digits. The loop's logger is also built straight on CapturedLogs, not behind GuardedLoggerProvider (lines 236-239).
   - The bad-name entry carries no name at all. `AuditEntry.BadName` stores `File = null` (src/SecretModel.Core/Journal/AuditEntry.cs lines 103-104), so if the loop tried to log a bad name, this test could not see it.
   - The comment at lines 185-186 admits this and points to ServerIngestionTests (lines 74-75) for the end-to-end check. The renamed method no longer claims more than it checks.
   - What remains here for SM-PRIV-005 is indirect. The loop's lines carry only fields that follow the name rules (file name, client id, counts) and no hash prefix.

3. The retry entry uses the same value for records and new (40 and 40, line 190). So a loop that swapped `{Records}` and `{New}` in the retry message (src/SecretModel.Api/Hosting/IngestionLoop.cs lines 87-88) would still pass. The archived entry uses different values (300 and 290) and would catch that swap, but only in the archived line.

### Group 12: twelve methods whose requirement tags changed (#38)

1. `ServerIngestionTests.AServerThatCantTakeItsAddress_NeverIngests` (ServerIngestionTests.cs:117-121): README §3.3 says such a server "never touches the folders". The test checks only two things: that `day1.jsonl` is still in place and that no `archive/` folder exists. Both are checked once, after a fixed `Task.Delay(500)`. It never looks at the model folder (profile, history, audit log). Two kinds of regression would pass: an ungated ingestion run that has saved the profile, history or audit log but not yet archived the file at the 500 ms mark, and one that is still running at that point (for example, under a slow CI runner or a cold JIT). So the test catches the regression only if the ungated run finishes within 500 ms.
2. `ScoreResponseTests.Write_ANumberThatIsNotFinite_IsRefused` (ScoreResponseTests.cs:68-73): the name says "a number", but only `window_log_likelihood` is made non-finite, and only with -Infinity and NaN. Positive infinity is not tried, and neither are the other numeric fields: `fraud_score`, `confidence`, `baseline_tail` and the two `expected_range` values. Suppose one of those fields were written another way, for example as a raw value or as null when not finite. A body with a non-finite number would then get past this test.
3. `FraudScorerTests.SyntheticShoppers_AreReproducible` (FraudScorerTests.cs:150-154): it only compares two instances built in the same process, and it pins no expected history. A change to the generator would change every shopper and every test and study input built from one, yet this test would still pass. Reproducibility across runs, versions or machines is not checked. The test is also in `FraudScorerTests` but never calls FraudScorer. The file header says so, so this is a placement note only.
4. `BlobAuditLogTests.TheIngestor_StoresTheSameBytes_OnTheAzureStores_AsOnTheHomeStores` (BlobAuditLogTests.cs:218-219): the profile and history are compared as bytes, but the audit logs are compared as decoded strings. `File.ReadAllText` strips a UTF-8 byte-order mark from the Home file, so a Home log that gained a BOM would still match the blob. That falls short of the "same bytes" in the name. Small gap.
5. Close calls on kind:
   - `TheIngestor_StoresTheSameBytes...`: line 220 compares against a fixed audit fragment. The test works out its counts by hand from its own journal and names no source, and the main assertions compare one set of stores with the other. So it is `behavior`, not `known answer`.
   - `IngestionLoopTests.EachFileHandled...`: the four expected log lines are fixed text. README §3.3 describes the log only in general terms and documents no exact text. So it is `behavior` only.
   - `ScoreResponseTests.Write_TheDocumentedExamples...`: clearly `known answer`. The expected bytes are the examples in `docs/formats/score-response-v1.md`, and the test checks its copies against the document's Python-computed lengths and SHA-256 hashes before comparing.

### Group 13: one of them, widened after group 12 (#38)

None.

### Group 14: twelve methods changed for the Hosting tests that couldn't catch their own fault (#39)

- **Kind, a close call:** several of these tests compare answer bodies with literal strings the README documents. Examples are `{"error":"certificate_required"}`, the 400 reason names and their order in `docs/formats/journal-v1.md`, and `{"status":"ok"}`. I marked those `behavior` only, because they are fixed protocol constants and rule names, not results checked against an independently computed answer. Only `ColdStart_GivesTheDocumentedAnswer_ByteForByte` compares with a documented example whose bytes were checked independently (example C, with a Python-computed byte count and SHA-256), so only it is `known answer`.
- **`ServerScoreTests.ADamagedProfile_Is500_WithNoDetail_AndLoggedByTypeOnly`** (tests/SecretModel.Tests/Hosting/ServerScoreTests.cs:366): `Assert.DoesNotContain("not a profile", server.Logs.All)` can't fail. None of the reader's `InvalidDataException` messages (src/SecretModel.Core/Scoring/CardProfileFile.cs:58-105) ever includes the file's content. For this file the message would be "The profile file must have exactly these properties, in this order: ...". So the "by type only" part of the name is checked only by finding `(System.IO.InvalidDataException)` at line 365. Nothing checks that the exception's message is absent from the log.
- **`CertificateSetTests.Write_MakesAnAuthorityAServerAndClientsTheValidatorAccepts`** (tests/SecretModel.Tests/Hosting/CertificateSetTests.cs:46-49): two problems.
  - The expected authority subject is `TestCertificates.AuthorityName`, a constant from the tool under test, not an independent value.
  - The server certificate is checked only for a private key, `CN=localhost` and its printed thumbprint. README §3.1 says `server.pfx` is for `localhost`, `127.0.0.1`, `::1` and the computer's name and is valid for a year. Nothing checks its subject alternative names, its validity, or that it is issued by `ca.cer`. The name's "a server" claims more than that.
- **`ServerTests.RejectedCertificate_Is403_AndOnlyItsReasonAndThumbprintStartAreLogged`** (tests/SecretModel.Tests/Hosting/ServerTests.cs:124-128): "Only" claims more than the test checks. It checks that the reason and the 12-character thumbprint start are present, and that the full thumbprint and the CN are absent. It does not check that nothing else about the certificate is logged, such as its issuer, serial or full subject string.
- **`ServerTests.NoCertificate_Is401_WithoutRepeatingTheRequest`** (ServerTests.cs:64-66) and **`ServerTests.UnknownPath_Is404_WithoutRepeatingIt`** (ServerTests.cs:241-243): "without repeating" is checked only through the exact body. The response headers are never checked for the path that holds `4111111111111111`, unlike `ACardNumber_Is400_AndNeverRepeated` (ServerScoreTests.cs:191-192). A header that echoed the path would pass both tests.

### Group 15: six methods changed for the Storage and Journal tests that couldn't catch their own fault (#40)

- `JournalFileTests.TheResult_HoldsNoTextFromAQuarantinedLine`: the kind was a close call. The first half (JournalFileTests.cs lines 519-525) only inspects types by reflection, so it is `inspection`. The second half (lines 530-555) runs `JournalFile.Read` and checks its output, so it is `behavior`. I gave it both kinds. The expected quarantine reasons (lines 540-550) are worked out by hand from the format rules, and no cited example supplies them, so I did not count them as `known answer`.
- `JournalNamesTests.ClientIds_Are1To64Characters` (JournalNamesTests.cs line 78) and `JournalNamesTests.FileNames_Are1To100CharactersBeforeTheExtension` (line 140): the lower-bound assertions cannot catch a wrong `true` answer. If the `>= 1` length check were removed, `IsPlainName` (src/SecretModel.Core/Journal/JournalNames.cs line 48) would read `value[0]` on an empty string and throw `IndexOutOfRangeException`. The test would still fail, but because of the crash, not because the method gave the wrong answer. The empty case therefore checks "does not return true" only by accident of the implementation. This is a minor weakness, and the assertions can still fail.
- `BlobAuditLogTests.TheIngestor_StoresTheSameBytes_OnTheAzureStores_AsOnTheHomeStores` (BlobAuditLogTests.cs lines 217-221): the profile and history bytes are checked only against the Home-mode stores, which are the same codebase. A fault shared by both stores (for example in the serializer they both use) would pass. Only the audit line has an independent, hand-written expectation (line 222). This is a comparison test by design, and the name says so.

### Group 16: eight methods changed for the Scoring and HMM tests that couldn't catch their own fault (#41)

1. `CardProfileTests.FeatureBackoff_IsADistribution_ForEveryState` (CardProfileTests.cs:84-97). Choosing `known answer` was a close call. The fixed expected values are hand products from the README SM-SCORE-013 formula, cited in the comment at line 84. I counted that as an independent exact computation with a named source. The first half (lines 75-82) only checks properties. The name covers only that first half, so it claims less than the test checks, which is harmless.
2. `FraudScorerTests.SyntheticShoppers_AreReproducible` (FraudScorerTests.cs:168-177). Choosing `known answer` was a close call. The golden file is independent of the C# at run time, and its SplitMix64 core is checked against published outputs. But tools/golden/generate_synthetic_vectors.py says (lines 8-10) that the shopper part was ported "from their source", meaning the C# SyntheticShopper. So it shows the shopper is reproducible across processes and machines, which is what the name claims. It doesn't independently show the shopper matches a specification, because a mistake in the C# shopper logic would have been copied into the port.
3. `CardProfileTests.Model_IsTrainedOnTheOlderPartOnly` (CardProfileTests.cs:26, 34). `Assert.AreEqual(101, trainLength)` checks a value the test computed itself from `Defaults.HoldoutFraction`, so it only shows that the default h is 0.33. It doesn't check the split CardProfile.Build uses. The bit-identical model comparison at line 33 does check the split. The expected model and baseline (lines 30-32, 40) come from the code under test (Train, Smooth, StepLogLikelihoods), so the test is consistency only, with no fixed values.
4. `CardProfileTests.SmoothedEmissions_AreTheDocumentedMixture` (CardProfileTests.cs:105-118). The 101-symbol training length is hard-coded at line 106 instead of derived from the options. The test checks only 4 of 512 symbols per state, and only transition column 0 (line 118). Pi is not checked. A smoothing bug limited to other symbols, or to other transition columns, would pass.
5. `CardProfileFileTests.File_HoldsOnlySymbolsCountsAndModelParameters` (CardProfileFileTests.cs:102-110). The "Holds" label in each `allowed` tuple (the SM-PRIV-003 category) is never asserted; only the names are compared. The labels are documentation. The value checks at lines 116-125 show that each property equals the profile's corresponding part, but they don't show those parts fall within the SM-PRIV-003 categories. For example, the test never checks that recent and seen are in 0-511.
6. `ConditionalLikelihoodTests.Steps_SumToTheLogLikelihood_AndMatchTheExactFixture` (GoldenVectors.cs:4-6). The header of GoldenVectors.cs says the golden files come from running the Python prototype through tools/golden/generate_golden_vectors.py. hmm.json's own description (line 64) and README §6 say that file comes from tools/golden/generate_hmm_vectors.py by exhaustive exact enumeration instead. That header is out of date for hmm.json and synthetic.json. It is not an error in the test itself.

### Group 17: seven methods changed for the Harness tests that couldn't catch their own fault (#42)

1. Close call on kind, `HarnessDataTests.Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken` and `HarnessDataTests.ScoredPurchases_SameArguments_GiveTheSameList` (HarnessDataTests.cs lines 73-79 and 194-201). I chose `known answer` because the expected values come from GoldenVectors/harness.json, which the test cites. tools/golden/generate_harness_vectors.py (lines 9-14) generates that file and calls itself "an independent Python port of tools/SecretModel.Harness/HarnessData.cs", written from README §11.1 and docs/formats/journal-v1.md. It does not call into the C#. But because it ports the code under test, it is less independent than a published source, and the token rule and the order of random draws for a takeover (lines 38-63) can only have come from reading the C#. It would catch a change to the C#. It would not catch a bug that was faithfully ported into the Python.
2. `HarnessScoreTests.Score_AgainstTheRealServer_CountsEveryAnswer_AsTheScorerGivesThem` (HarnessScoreTests.cs lines 214-238): the expected counts come from the code under test (CardProfile.Build, FraudScorer.Score and Classify with default ScoringOptions, HarnessData.ScoredPurchases, and HarnessCounts.Write for the output text). The test name says this, and it does check that the tool counts each answer from the server under the right kind. But it can't catch a scorer that is wrong in the same way in both places. The unknown-card counts are hardcoded (lines 235-236). The Assert.AreNotEqual at lines 103-105 checks only the expected values, not the code's behavior.
3. `HarnessScriptTests.ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing` (HarnessScriptTests.cs line 323): "TouchingNothing" is checked only on clientFolder. For the rows "no -JournalFolder" and "a -JournalFolder that isn't there" (lines 284 and 288), the script could create or write to {root}/missing, or to another folder, and the test would still pass. The expected message is checked only on standard output (line 322).
4. `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing` (HarnessCommandTests.cs line 94): "WritingNothing" is checked only on the temp root. For the rows with no --out folder (`""`, `journal`, `journal --out`, lines 74 and 76-77), a write to the working directory or anywhere else would go unnoticed. The first argument (the command word) is skipped by the repetition check (line 100), so a wrong command word that was echoed back would not be caught. No row uses an unknown command word other than `score`.

### Group 18: eight methods changed for the Verification and Privacy tests that couldn't catch their own fault (#43)

1. Kind close calls. `ReferenceTextTests.TableUnicodeVersion_MatchesTheGoldenFile` reads a compile-time constant (`PythonLowercaseData.UnicodeVersion`, `src/SecretModel.Core/Text/PythonLowercaseData.g.cs:12`) and runs no lowercasing, so I called it inspection rather than behavior or known answer, even though it compares with a value the README names. Both `VaultSecretTests` methods run `dotnet build`, but what they check is build output (deps.json and assembly metadata), and they do not run the server, so they are inspection. The five `CoverageMatrixTests` methods read documents and reflect over the test assembly, so they are clearly inspection.
2. `ReferenceTextTests.TableUnicodeVersion_MatchesTheGoldenFile` (`tests/SecretModel.Tests/Text/ReferenceTextTests.cs:23`, `:79-80`): the README's version is a constant copied into the test, not read from README.md. If the README changes, the test still passes. The test also checks only the table's label, not that its data came from that version. Other tests cover the data: `EveryCodePoint_LowercasesAsPythonDoes` and the others.
3. `VaultSecretTests.NoSecretModelAssemblyTheServerLoads_UsesAKeyedHash` (`tests/SecretModel.Tests/Privacy/VaultSecretTests.cs:84-99`): the name claims more than the test checks. It scans only static type references in SecretModel's own assemblies, and only those reached through static assembly references ("Loads" is really "references"). It would miss three things: an HMAC built by hand from the allowlisted `SHA256` (the header admits this at line 18), a keyed hash created by name through reflection (for example `Type.GetType` on a string), and any assembly loaded dynamically. Third-party assemblies are excluded on purpose.
4. Both `VaultSecretTests`: SM-OPS-003 says "under any configuration", but only Debug and Release are built (`VaultSecretTests.cs:48`). The header admits this at lines 11-12.
5. `CoverageMatrixTests.EveryCell_HoldsOneOfItsAllowedValues` (`tests/SecretModel.Tests/Verification/CoverageMatrixTests.cs:112-149`): the name says every cell, but the test checks only Status, Kind, Added in and whether Note is present. It doesn't check the Tests or Fresh break cells here; other tests and the loader's backtick check cover them.
6. `CoverageMatrixTests.EveryReviewEntry_HoldsAllowedValues_AndAReviewedOneSaysWhatItChecks` (`CoverageMatrixTests.cs:327-333` and `:340-344`): it requires an entry marked source text only `yes` to have the kind `inspection` alone, and it allows `source rule` only for SM-PRIV-006 tests. The review brief's definitions say that any test that reads source code as text is `source rule` (and `inspection` only if it reads no source code), and they allow `yes` with any kind. So if a reviewer follows the brief on a non-SM-PRIV-006 test that reads source text, this test fails. The test's rules and the review instructions disagree.

### Group 19: one of them, changed again after group 18 (#43)

- Kind, close call: `inspection` alone, not `behavior`. The test runs nothing in `src/` or `tools/`. It parses a record (review.md) and uses reflection on the test assembly's `TestCategory` attributes (CoverageMatrixTests.cs lines 300-348 and 582-606). It reads no source code as text, so it is not `source rule`.
- `CoverageMatrixTests.EveryReviewEntry_HoldsAllowedValues_AndAReviewedOneSaysWhatItChecks` (CoverageMatrixTests.cs line 335): "says what it checks" is checked only as `WhatItChecks.Length == 0`. Any non-empty text, even one character, passes, so the name claims a little more than the assertion checks. The other checks the test makes (lines 316-344) can each fail.
- The same test passes trivially if review.md's table has no rows (the loop at line 304 then runs zero times). An empty review is caught only by the sibling test `TheReview_ListsEveryTestMethod_OnceInOrdinalOrder`, not by this one.

### Group 20: five methods changed for the Hosting gaps that group 14 left for later

- Close call on `known answer` for all five rows. None uses golden vectors; each compares exact output with text written out in README §3.1 (the error bodies `{"error":"certificate_required"}`, `{"error":"certificate_not_accepted"}`, `{"error":"not_found"}`, `{"error":"internal"}`, the content type, and for `CertificateSetTests` the file names, `CN=SecretModel Test CA`, the server's names and the one-year validity). The brief counts "bytes and examples documented in the README", so I counted them. Only `CertificateSetTests` names its source in the test (`ReadmeAuthorityName`, CertificateSetTests.cs line 78, and the comment at lines 54-55). The server tests write the strings as constants without citing the README (ServerTests.cs lines 24-25, 262; ServerScoreTests.cs line 369). If a README contract string does not count as an independent known answer, all five rows are `behavior` only.
- `ServerTests.RejectedCertificate_Is403_AndOnlyItsReasonAndThumbprintStartAreLogged` (ServerTests.cs lines 140-147): the "only one entry" check counts only entries that hold the thumbprint's first 12 characters. A second entry about the same certificate without the thumbprint, such as one holding only the reason, would not be caught. The absence checks cover the subject, CN, serial number, issuer and full thumbprint, but not other certificate fields. The exact log line it expects (line 143) is not given word for word in the README, which says only "one warning with the reason and the first 12 characters". So that part is behavior, not a known answer. The test also never checks the response headers for the CN or thumbprint.
- `ServerTests.NoCertificate_Is401_WithoutRepeatingTheRequest` (ServerTests.cs lines 69-74): "without repeating the request" is checked only in the response headers (`1111` and the path) and through the exact body. The logs are not checked, and none of the requests has a body or query to repeat. The name is right for the answer only.
- `ServerScoreTests.ADamagedProfile_Is500_WithNoDetail_AndLoggedByTypeOnly` (ServerScoreTests.cs line 358): the message it checks is missing from the log is taken from `CardProfileFile.Read`, the code under test. It is used only for an absence check, and line 372 makes sure the message is not trivially short, so this is acceptable. "Logged by type only" is checked as "the type appears and the message does not". It does not check that the entry holds nothing else.
- `CertificateSetTests.Write_MakesAnAuthorityAServerAndClientsTheValidatorAccepts` (CertificateSetTests.cs line 52): the server's thumbprint is checked only in `lines[1]`, which assumes the output order without saying so. The `IssuedBy` helper (lines 82-90) checks the chain with the test's own code, independent of the tool, which is good.

### Group 21: one of them, changed again after group 20

- Kind: `behavior` only, not `known answer`. The expected 403 body, the content type and the 12-character rule come from README §3.1. But README §3.1 gives no wording for the warning. The exact entry the test expects (ServerTests.cs lines 143-145) and the reason names (the `CertificateRejection` values in the DataRows, lines 115-120) come from the code's own message and enum. So a renamed or reworded reason would be accepted as long as the test changed with it. The test computes the expected thumbprint with `TestCertificates.Sha256Thumbprint` (tools/SecretModel.TestCerts/TestCertificates.cs line 76). That method calls .NET's `GetCertHashString(SHA256)`, the same .NET call the server uses (src/SecretModel.Api/Hosting/ServerHost.cs line 159). This is not the server's own logic, but it is not an independent source either.
- Weak assertion (ServerTests.cs line 136): for the `card number name` row, `DoesNotContain(CommonNameOf(certificate), logs)` would pass even if the server logged the CN. The log guard would hold the entry back as `log entry withheld`, so the CN would never reach the captured text. A logged subject would still be caught by the exact-match assertion at lines 143-145, so the test as a whole can still fail. Line 136 on its own adds nothing for that row.
- Name versus checks: "Only ... are logged" is checked for entries holding the thumbprint start and for the `ServerHost` category (lines 140-142). Entries from other categories are checked only for the absence of the full thumbprint, the CN, the serial number, the issuer and the subject (lines 135-136 and 146-148). That fits the name well enough. No other problems found.

### Group 22: two methods changed for the Scoring and HMM gaps that group 16 left for later

1. `CardProfileTests.SmoothedEmissions_AreTheDocumentedMixture` (tests/SecretModel.Tests/Scoring/CardProfileTests.cs, lines 104-176), close call between `behavior` and `known answer`: I chose `behavior` only. The expected values are not fixed. The test computes them at run time by applying the README formula (lines 134-176, its own code, not `CardProfile.FeatureBackoff`) to the model that the code under test trained. It also builds symbols with `Quantizer.Pack`, which is code under test. This makes it an independent-oracle property check, not a comparison with fixed values from a named source. It is still a strong test. One limit: if `Quantizer.Pack` used a wrong bit layout, the helper would follow the same layout and the test would not notice. Line 115 hard-codes 5 states and 512 symbols, so the test relies on the defaults.
2. `CardProfileFileTests.File_HoldsOnlySymbolsCountsAndModelParameters` (tests/SecretModel.Tests/Scoring/CardProfileFileTests.cs, lines 96-170), close call: I chose `behavior` only. The fixed property-name lists on lines 103-114 match the locked format, but they are structural checks. Every value check compares the file with the profile's own fields or with `HmmModelFile.Write`, which is code under test (line 132). Two smaller points:
   - The second item of each `allowed` tuple ("format name", "model parameter" and so on, lines 103-110) is never asserted. It is documentation only, so it adds nothing a broken writer could fail.
   - The final count check, `IsGreaterThan(2000, numbers)` (line 169), is a weak lower bound. The real checks are the property list, the per-value equalities and the check that the only strings are the format names.

   The name fits what the test checks.

### Group 23: two methods changed for the Harness gaps that group 17 left for later

1. `HarnessScriptTests.ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing` (tests/SecretModel.Tests/Harness/HarnessScriptTests.cs, lines 320-329): "TouchingNothing" claims more than the test checks. The snapshot covers only the test's own folder (`root`). For the two `-Cards` rows the script reaches step 1 and passes a work folder under the system temp folder to the tool (`$work`, Invoke-Harness.ps1 lines 103 and 127). The script removes that folder in `finally` (line 248). The test does not look at the system temp folder, so a leftover work folder there would go unnoticed.
2. Same test, line 284: the "no password" row passes `-ServerUrl` as `parameter`, but the test ignores it when `value` is null (lines 309-312). It has no effect, but it reads as if it does. The password check comes after the file and folder checks in the script (Invoke-Harness.ps1 line 71). So the row checks the message only when every other setting is valid, which is the case here. I could not find the `HarnessScript.RunAsync` helper with the tools allowed, so I have not checked that passing a null password also removes a `SECRETMODEL_CERT_PASSWORD` the test process inherited. If it does not, the row would fail on a machine with that variable set; it would not pass falsely.
3. `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing` (tests/SecretModel.Tests/HarnessCommandTests.cs, lines 103-104): "WritingNothing" is checked only in the test folder and the tool's working folder. A write to any other absolute location, such as a default folder in the system temp folder, would not be caught. The repetition check (line 111) leaves out the tool's own command words and option names (`score`, `journal`, `--cards` and so on) and one-character values. That is reasonable because they appear in the fixed usage text, but the row `score --out {out}` therefore checks no repetition of the command word. The row `--cards -1` is refused by the number parse (HarnessCommand.cs line 59) and never reaches the range check; the row `--cards 0` covers the range check.

No kind was a close call. Both tests run the real tool or script as a separate process and check exit codes, output and the file system. Neither compares against values from an independent source, so neither is `known answer`.

## How Claude checked the findings

Every finding was read against the code at `f89902e` and found as the reviewer describes it. Six
findings say that a real fault would go unnoticed; each was measured as a deliberate break with
`tools/breaks/run_breaks.py`, in a copy of the repository at `f89902e` (Claude's cloud Linux
workspace, 2026-12-01, .NET SDK 10.0.404, PowerShell 7.6.10). The whole suite, 1,086 test cases,
passed first; each break was a build and the whole suite.

| Break | What was broken | What it made fail |
|---|---|---|
| X1 | the scorer divides the window's log-likelihood by the options' window length, not the profile's | nothing |
| X2 | the feature backoff is uniform | 5 tests, among them SM-SCORE-013's `CardProfileTests.UnseenCombinationOfHabitualFeatures_IsMorePlausibleThanUnusualFeatures`; the finding is narrower than it reads |
| X3 | the harness tool counts habitual answers as takeover and takeover as habitual | 2 tests, both end to end: `HarnessScriptTests.AgainstTheRealHomeModeServer_EveryCheckPasses_Exit0` and `ServerProcessTests.AsEdwinRunsIt_TheServerIngestsAJournalPlacedBeforeItStarts_AndScoresItsCards` |
| X4 | the server always scores as a cold start | 7 tests, but not `ServerProcessTests.ARestartOfTheServerProcess_ChangesNoAnswer_ByteForByte` |
| X5 | the server runs in Development; for this measurement only, the test's environment assertion was removed | nothing: the error-body checks don't depend on the environment |
| X6 | an identifier `CardNumbers` in `src/` | nothing |

X1 and X6 are listed in `docs/verification/README.md` under "Breaks nothing caught". By Edwin West's
decision, the fixes come after this review, each in its own pull request.

Group 6's findings were read against this pull request's code:
- Findings 1 to 4 are as described. The second and fourth describe how the five tests work together,
  as designed: a row with an unreviewed test can't be compared, and "every test is reviewed" needs
  `TheReview_ListsEveryTestMethod_OnceInOrdinalOrder` as well. SM-VER-002's deliberate breaks change a
  value and leave every file readable, so they show the tests' own assertions failing (the first
  finding's point).
- The fifth no longer holds: the sixth reviewer's copy was made before this pull request changed the
  README, and README v0.30 §12.1 describes `review.md` and what these tests check.

Group 7's findings were read against the code at `931fa89`, and each is as the reviewer describes it:
- The first: `Score` validates the whole options record, so options with a window length below 1 are
  refused; a valid window length other than the profile's changes nothing, which is what the test tries.
- The second is the point Edwin West left for later on 2026-12-01: SM-SCORE-003 says scoring takes no
  window length, but `Score` takes a `ScoringOptions` that carries one. The test shows the value is
  never used; it can't show the clause about construction.
- The third and fourth are as designed: the expected value is the existing method's, so the kind is
  `behavior` only, and the pass with options saying W = 3 is the reference the other two are compared
  with. Break SCORE-003-b (the scorer divides by the options' window length) failed this test at
  `931fa89` and nothing else.

Group 8's findings were read against the code at `537a9fa`. Findings 2 and 3 were measured with a
throwaway test in a scratch copy, which ran the scanner on snippets and was never committed:
- The first is as the reviewer describes: the four scanner tests keep `source rule`, the kind the
  review gave them at `f89902e`, and the scan splits identifiers into words, so none is source text
  only.
- The second is a real gap, older than #34 (the number-literal branch didn't change):
  `var r = a[1..pan];` and `var r = items.Take(0..cvv);` gave 0 hits; `var r = a[pan..1];` gave 1. A name
  declared in `src/` is still caught where it's declared, so what slips through is a use, after
  a number and `..`, of a name declared elsewhere. A search of `src/` found `0..t-1` once, in a
  comment, and no such range in code.
- The third is also real and older than #34: `#define pan`, `#if pan` and `int \u0070an;` each gave
  0 hits. (The reviewer's example lost its backslash: it means `\u0070an`, a Unicode escape for
  `pan`.) Unlike the second gap, an escaped name is missed where it's declared too. A search of
  `src/` found no `#define`, `#if`, `#elif` or `#undef` lines, and `\u` escapes only in comments
  and strings.
- Fixing the second and third is for Edwin West to decide: each fix comes in its own pull request.
  Edwin chose one pull request for both, together with a further gap Claude found while measuring
  for the fix (an invisible formatting character inside a name): fixed by #36, breaks PRIV-006-e
  to -i.

Group 9's findings were read against the code at `c4c1b0d`:
- The first is the close call on kind: groups 3 and 8 called the same four tests `source rule`, and
  Edwin West kept that ("Changes after the review").
- The second and third are as the reviewer describes: the expected identifiers are hand-written, so
  none is `known answer`, and the scan splits identifiers into words, so none is source text only.
- The fourth is real: `OtherWords_CommentsAndStrings_AreNotHits` passes against a scanner that finds
  nothing, so the test file's header claimed too much; #36 corrects the header (a comment; no test
  method changed). Its rows `char c = 'p';` and `int x = 0x3A3;` hold no forbidden word, so they can
  fail only if the scanner throws. They are left for the pull request on assertions that can't fail.
  #37 replaces `char c = 'p';` with a row that can fail and says why `int x = 0x3A3;` can fail only by
  throwing: no forbidden word is spelled with a number's letters.
- The fifth is real: `$"""` and `$$"""` reach the same throwing branch (`StringPrefixLength`), but
  no test uses them. Left for a later pull request. #37 adds both to the test.
- The sixth is real, and came from #36's own `CLAUDE.md` wording, which covered any
  conditional-compilation symbol in `src/`. The scan reads only `.cs` files, so a `<DefineConstants>`
  symbol in a project file isn't scanned; no project file in the repository has one (measured).
  Edwin West chose to narrow `CLAUDE.md` to what the README says and the scan does.

Group 10's findings were read against the code at `696e194`. #37 changed the five assertions the first
review found couldn't fail (groups 1, 3, 4 and 5 above) and two rows group 9 found; each changed
assertion was seen failing under breaks PS-003-b, SCORE-012-b, PRIV-004-b, JRNL-008-b and PRIV-002-b,
recorded at `696e194`, and the two scanner rows against deliberately wrong scanners in a scratch copy.
- The first is real and older than #37: the expected model comes from the same training code, and the
  baseline is checked by count only. Left for the pull requests on tests that can't catch their own
  fault (Scoring and HMM).
- The second is the close call on kind: `source rule`, as Edwin West decided for these tests in #36.
- The third is real: each row checks only the setting it changed, the password and the card number, so
  a message repeating another typed value (the `.pfx` path on the wrong-password row) would pass.
  Checking every typed value needs care, since `--cards 1` is too short to search for. Left for later.
- The fourth is real and was fixed in #37 at Edwin West's word: the hash check ran after an exact match
  whose lines hold no hash. It now runs first (`49050d2`); break PRIV-005-b (the bad-name line logs the
  SHA-256) failed it, recorded at `49050d2`. The point about the SM-PRIV-005 tag is left for the pull
  request on tags that don't fit. #38 removes the tag.
- The fifth is as designed: each `DoesNotContain` overlaps with the exact match after it, and both can
  fail (JRNL-008-b and PRIV-002-b fail the `DoesNotContain` first). On the `café.jsonl` row the name
  check can't see a recorded name, because the audit writer escapes the `é`; the exact match catches it.
- The sixth is as designed: the body check doesn't depend on the environment. It fails when the
  server's own error handler is gone (PRIV-004-b); the environment assertion catches Development.
  Comparing with the README's documented body makes the test `known answer` too, so SM-PRIV-004's kind
  is `behavior, known answer`.

Group 11's findings were read against the code at `49050d2`:
- The first is the close call on kind: `behavior` only, as before.
- The second repeats group 10's point about the SM-PRIV-005 tag, left for the pull request on tags that
  don't fit. The reviewer notes that the renamed method no longer claims more than it checks. #38
  removes the tag.
- The third is real and older than #37: the retry entry has 40 records and 40 new, so a swap of the two
  in the retry line would pass. Left for the pull requests on tests that can't catch their own fault
  (Hosting).

Group 12's findings were read against the code at `95b78fd`. #38 moved or removed the requirement tags
that the first review found didn't fit (group 1's last finding, group 3's first three and group 4's
seventh) and the SM-PRIV-005 tag of groups 10 and 11; no test was removed. Breaks SCORE-006-b,
STOR-007-b, STOR-007-c and STOR-007-d, recorded at `95b78fd`, failed the tests that keep or take
SM-SCORE-006 and SM-STOR-007.
- The first is real: the test looks once, after 500 ms, and not at the model folder. Measured in a
  scratch copy at `95b78fd` with the ingestion loop's wait for the server to start removed: the test
  failed 5 of 5 runs, so it catches that fault here, but only because the early run finishes within
  the 500 ms. Left for the pull requests on tests that can't catch their own fault (Hosting).
- The second is real, and #38 had just written the §3.2 sentence that the test is listed under. Fixed
  in #38 at Edwin West's word (`0ae0072`): the test now tries each of the answer's six numbers with
  positive infinity, negative infinity and NaN, after checking that the same answer with every number
  finite is written. Seen failing in scratch copies: a writer that wrote every non-finite number
  another way failed all 18 rows, and break S3.2-a (`fraud_score` written as null when it isn't finite)
  failed the 3 `fraud_score` rows while the test as it was passed. S3.2-a was recorded at `0ae0072`; it
  is listed in `docs/verification/README.md` under "Breaks of behavior with no requirement ID".
- The third is real and older than #38: the shoppers are compared within one process, and no history
  is pinned. Left for later (Scoring and HMM), with group 5's like point about the harness journal.
- The fourth is real and older than #38: the audit logs are compared as text, so a byte-order mark
  would go unseen. Left for later (Storage and Journal).
- The fifth is the close calls on kind: as the first review decided them for these tests.

Group 13 reviewed the widened test at `0ae0072` and found nothing else; its kind, `behavior`, is the one
the first review gave the test.

Group 14's findings were read against the code at `ec3929b`. #39 changed the Hosting tests that the
first review (group 1) and groups 11 and 12 found couldn't catch their own fault; breaks S3.2-b,
S3.3-a, S3.3-b, S3.2-c and S3.1-a, recorded at `ec3929b`, failed the changed tests, and at `a391dd4`
four of them failed none of those tests (`docs/verification/README.md`, "Breaks of behavior with no
requirement ID"). The kinds are the ones the first review gave these tests.
- The first is the close call on kind: `behavior` only for documented constants, as group 1 decided.
- The second is real and older than #39: `DoesNotContain("not a profile")` can't fail, because no
  message of the profile reader holds the file's text. Left for later (Hosting).
- The third is real and older than #39: the authority's subject is the tool's own constant, and the
  server certificate's other names, validity and issuer aren't checked. Left for later (Hosting).
- The fourth and fifth are real and older than #39: "only" and "without repeating" are checked on what
  the tests name, not on everything logged or on the answer's headers. Left for later (Hosting).

Group 15's findings were read against the code at `694ab19`. #40 changed the Storage and Journal
tests that groups 2, 3 and 12 found couldn't catch their own fault; breaks JRNL-008-c, JRNL-006-b,
JRNL-006-c, JRNL-002-b, AUTH-003-b and JRNL-008-d, recorded at `694ab19`, each failed the test #40
changed, and at `563454f`, before #40, none of them failed that test (`docs/verification/README.md`,
"Storage and Journal tests that couldn't catch their own fault"). The kinds are the ones the first
review gave these tests, except `JournalFileTests.TheResult_HoldsNoTextFromAQuarantinedLine`, which
now also runs the reader: `behavior, inspection`, and it stays one of the 13 `inspection` tests.
- The first is that close call on kind, decided as the reviewer did.
- The second is not a fault: `IsFalse` on the empty name fails on a wrong `true` as well as on the
  crash the reviewer describes, so the assertion can fail either way, and break AUTH-003-b (or
  JRNL-008-d) failed it. No change.
- The third is by design, as the test's name says: the Azure stores are compared with the Home
  stores, whose profile and history bytes are checked against documented examples by their own
  known-answer tests (`CardProfileFileTests`, `CardHistoryFileTests`). No change.

Group 16's findings were read against the code at `f8bbe5d`. #41 changed the Scoring and HMM tests
that groups 4, 10 and 12 found couldn't catch their own fault; breaks SCORE-012-c, SCORE-001-b,
HMM-012-b, SCORE-013-b, SCORE-009-b, SCORE-009-c, PRIV-003-b and S7.1-a, recorded at `f8bbe5d`, each
failed the test #41 changed, and at `9fcacb5`, before #41, none of them failed that test
(`docs/verification/README.md`, "Scoring and HMM tests that couldn't catch their own fault"). Two
kinds change: `CardProfileTests.FeatureBackoff_IsADistribution_ForEveryState` and
`FraudScorerTests.SyntheticShoppers_AreReproducible` are now `behavior, known answer`, so
SM-SCORE-013's kind in the coverage matrix is `behavior, known answer`.
- The first and second are the close calls on kind, decided as the reviewer did. On the second: the
  port was written from the C# source, so it shows that the shoppers are the same in every process and
  on every machine, which is what the test's name and README §7.1 claim, not that the shopper follows
  a separate specification; there is none beyond the C#. Its SplitMix64 core is checked against the
  published outputs.
- The third is as designed (point 1 of the design Edwin West approved): the model half checks which
  data the model was trained on, and the literal 101 anchors the split; training itself has its own
  known-answer test (`HiddenMarkovModelTests.OneBaumWelchUpdate_MatchesExhaustiveExactEnumeration`).
  The baseline is now checked exactly; its expected values come from `StepLogLikelihoods`, which
  `ConditionalLikelihoodTests.Steps_SumToTheLogLikelihood_AndMatchTheExactFixture` now checks step by
  step against exact values. No change.
- The fourth is real and older than #41: the mixture is checked at 4 symbols per state, transitions at
  column 0, and pi not at all. Left for later (Scoring and HMM).
- The fifth is real in part: the labels are now what each value check shows (the profile's own part),
  but that recent and seen are 0 to 511 is left to the profile reader, which rejects anything else
  (`CardProfileFileTests.Read_RejectsAProfileThatBreaksARule`). Left for later.
- The sixth is real and was fixed in the records commit at no test's expense: `GoldenVectors.cs`'s
  header now names every generator in `tools/golden`.

Group 17's findings were read against the code at `86feab1`. #42 changed the Harness tests that
groups 5 and 10 found couldn't catch their own fault; breaks PS-001-a, PS-001-c to PS-001-h,
PS-003-c to PS-003-f and PS-005-d to PS-005-f, recorded at `86feab1`, each failed the test #42
changed, and at `a2ef732`, before #42, none of them failed that test (`docs/verification/README.md`,
"Harness tests that couldn't catch their own fault"). Two kinds change:
`HarnessDataTests.Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken` and
`ScoredPurchases_SameArguments_GiveTheSameList` are now `behavior, known answer`, so SM-PS-001's kind
in the coverage matrix is `behavior, known answer`.
- The first is the close call on kind, decided as the reviewer did and as for group 16's second: the
  port was written from README §11.1 and the C# source, so it shows the same bytes in every process
  and on every machine, which is what §11.1 promises, not that the harness follows a separate
  specification beyond §11.1.
- The second is as designed (point 1 of the design Edwin West approved, and H8 for the server's
  tests): the test shows the tool counts each answer under the right kind; the scorer has its own
  known-answer tests. The guard checks that the expectation can show a swap, as designed. No change.
- The third is real and older than #42: "touching nothing" is checked on the client's journal folder
  only. Left for later (Harness).
- The fourth is real and older than #42: "writing nothing" is checked on the test's own folder only,
  and the command word isn't checked for repetition. Left for later (Harness).

Group 18's findings were read against the code at `62eb3bb`, and group 19's at `9fdc0b0`. #43 changed
the Verification and Privacy tests that groups 2, 3, 5 and 6 found couldn't catch their own fault;
breaks VER-001-b, VER-001-c, VER-002-f, VER-005-b, OPS-003-d to OPS-003-h and TOK-008-b, recorded at
`9fdc0b0`, each failed the test #43 changed, and at `6d0c9b4`, before #43, none of them failed anything
(`docs/verification/README.md`, "Verification and Privacy tests that couldn't catch their own fault").
One kind changes: `ReferenceTextTests.TableUnicodeVersion_MatchesTheGoldenFile` is now `inspection`
(it reads a constant and runs no lowercasing), so SM-TOK-008's kind in the coverage matrix is
`behavior, known answer, inspection`.
- Group 18's first is the close call on kind, decided as the reviewer did.
- The second and fourth are as designed and said in the test file's header (the design Edwin West
  approved, point 5): no scan of metadata sees an HMAC written by hand from SHA-256, a type created by
  name or an assembly loaded at run time, and only the two configurations the .NET SDK defines are
  built. Left as they are.
- The third is as designed (point 6): the README's 15.1.0 is a constant in the test that cites
  SM-TOK-008; the table's data is checked by the three hash and vector tests.
- The fifth is older than #43 (group 5's second finding): the Tests and Fresh break cells are checked
  by other tests. No change.
- The sixth was real, and Claude's mistake in the design: the brief calls a test that reads source
  code `source rule`, and `inspection` one that reads none, so a test whose only assertions are text in
  the source is `source rule`. `9fdc0b0` changed the rule to `source rule` alone, and group 19 reviewed
  the method again. Break VER-002-f (`behavior` with `yes`) fails it at `9fdc0b0`.
- Group 19's first is the close call on kind, decided as the reviewer did. Its second and third are
  older than #43 (group 6's findings 1 to 3 describe how the five SM-VER-002 tests work together): a
  non-empty "What it checks" is all a test can check, and an empty review fails
  `TheReview_ListsEveryTestMethod_OnceInOrdinalOrder`. No change.

Group 20's findings were read against the code at `5b7f208`, and group 21's at `b5b1a4d`. These
changes closed the Hosting gaps that group 14 left for later; breaks PRIV-005-c to PRIV-005-f,
PRIV-004-c, PRIV-004-d and AUTH-002-b to AUTH-002-e, recorded at `b5b1a4d`, each failed the test
changed, and at `9351a87`, before the change, only PRIV-005-d failed it, in one row
(`docs/verification/README.md`, "Hosting gaps that review group 14 left for later"). One kind changes:
`CertificateSetTests.Write_MakesAnAuthorityAServerAndClientsTheValidatorAccepts` is now `behavior,
known answer` (README §3.1 now names the authority, as Edwin West chose), so SM-AUTH-002's kind in the
coverage matrix is `behavior, known answer`.
- Group 20's first is the close call on kind: decided as the reviewer did for the `CertificateSetTests`
  test, and by Edwin West as `behavior` for the other three ("Changes after the review").
- The second was real and new: the "one entry" check counted only entries holding the thumbprint's
  start. `b5b1a4d` also checks that the server's own log has that one entry, group 21 reviewed the
  method again, and break PRIV-005-f (a second entry with the reason alone) fails it there.
- The third is as the name says: "without repeating the request" is about the answer; the requests
  have no body or query, and that the logs hold no card number is checked by
  `ServerScoreTests.ACardNumber_Is400_AndNeverRepeated`. No change.
- The fourth is as designed: the reader's message is used only to show that it is absent, and the
  test checks it is long enough to find. No change.
- The fifth is as designed: the tool prints the authority first and the server second
  (`tools/SecretModel.TestCerts/Program.cs`), and a change to that order fails the test. No change.
- Group 21's first is the close call on kind, decided as the reviewer did. Its second is real but
  harmless, as it says: the guard withholds an entry holding the card-number CN, and the whole-entry
  check catches a logged subject. Its third needs no change.

Group 22's findings were read against the code at `9933832`. That change closed the Scoring and HMM
gaps that group 16 left for later; breaks SCORE-013-c to SCORE-013-e, PRIV-003-c and PRIV-003-d,
recorded at `9933832`, each failed the test changed, and at `9351a87`, before the change, none of them
failed it (`docs/verification/README.md`, "Scoring and HMM gaps that review group 16 left for later").
No kind changes.
- The first and second are the close calls on kind, decided as the reviewer did; both tests were
  `behavior` before. On the first's limit: `Quantizer.Pack`'s layout has its own known-answer
  tests (SM-QNT-001 and SM-QNT-006, against the Python reference), and five states and 512 symbols
  are the model's documented sizes (README §6.1).
- The second's smaller points are older and were read before: the labels name what each value check
  shows (group 16's fifth), and the count is a floor under the checks that matter. No change.

Group 23's findings were read against the code at `68ab806`. That change closed the Harness gaps that
group 17 left for later; breaks PS-005-g, PS-005-h, PS-001-i and PS-001-j, recorded at `68ab806`, each
failed the test changed, and at `9351a87`, before the change, none of them failed anything
(`docs/verification/README.md`, "Harness gaps that review group 17 left for later"). No kind changes.
- The first is real in part: the script's own work folder, under the system temp folder, is removed
  in its `finally` (`Invoke-Harness.ps1`). The test doesn't look there, because other tests running at
  the same time use the system temp folder too, so a check there could fail for another test's
  folder. No change.
- The second is not a fault: `HarnessScript.RunAsync` (`HarnessScriptKit.cs`) removes an inherited
  `SECRETMODEL_CERT_PASSWORD` before it sets one, so the "no password" row has none. No change.
- The third is as designed: the tool writes only to `--out`, and a write relative to where it runs is
  now caught; command words and option names are in the usage text, so they can't be searched for,
  and `score --out {out}` still checks the typed folder. The `--cards -1` row is older. No change.

## Names and limits that stay

Read at `c6d80fd` on 2026-12-07, by Claude, against every finding above about a name that claims more
than its test checks, or about a limit by design. Most were changed or settled by a later pull request
and are recorded with it above. These were not, and Edwin West chose to record them and change no
test:

- `CoverageMatrixTests.EveryCell_HoldsOneOfItsAllowedValues` (groups 5 and 18): the test checks
  Status, Kind, "Added in" and that a row that isn't met has a note. The Tests and Fresh break cells
  are checked by other tests, and a met row's Note cell is free text that nothing checks. The name
  stays because `break-run.json` names the test.
- `JournalFileTests.CategoryNames_AreTheDocumentsEightNames_InTheQuantizersGroupOrder` (group 2): it
  sits with the journal reader's tests but calls only `Quantizer`. The reader takes its names from
  `Quantizer.CategoryNames`, so the test covers the names the reader uses, as its name says.
- `FraudScorerTests.ScoringUsesTheProfilesW_WhateverTheOptionsSay` (group 7): "whatever" means any
  valid window length. Settings with a window length below 1 are refused, as all invalid settings are.
  SM-SCORE-003 now says what the test checks: scoring builds its window from the profile alone
  (group 7's second finding).
- `CoverageMatrixTests.AMetRequirement_HasTestsAKind_AndThePullRequestsThatAddedThem` (group 5): the
  pull requests are checked for their form only. A test can't see GitHub; the pull requests and the
  break records are the evidence.
- `CoverageMatrixTests.EveryRecordedBreak_IsInTheBreakList_BuiltAndFailedATest` and
  `EachRowsFreshBreaks_AreItsRecordedBreaks_AndAMetRowsFailedOneOfItsTests` (group 5): "built and
  failed" is what `break-run.json` records. No test re-runs a break, because a break is a build and the
  whole suite; `tools/breaks/run_breaks.py` re-runs them.
- Expectations taken from other code that is checked on its own (groups 1, 2 and 5): the warm halves
  of four server tests take their answers from the scorer and the answer writer; the ingestor tests
  take their profile bytes from `CardProfile.Build`; `HarnessCommandTests.Journal_WritesTheFile_AndPrintsItsPath`
  takes its bytes from the harness's journal writer; and
  `ClientTokenizerTests.Token_IsDomainPrefixPlusFirst24HexOfHmacSha256` computes its tokens with the
  same .NET calls as the tokenizer. Each shows how the code it runs uses the other code. The other code
  has its own known-answer tests: the scorer's and the formats' examples, the harness journal's golden
  file (`HarnessDataTests`) and the Python reference tokens
  (`ClientTokenizerTests.Tokens_MatchThePythonReferenceGoldenVectors`).
