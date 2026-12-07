<!-- Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by Edwin West the same day (Task 11, decision D2); review.md and two uncaught breaks added 2026-12-01 (Task 12); changed tests reviewed again, 2026-12-01 (SCORE-003-b) and 2026-12-02 (PRIV-006-b); breaks of behavior with no requirement ID, 2026-12-03 (the tags that didn't fit); five more, 2026-12-04 (Hosting tests that couldn't catch their own fault); the Storage and Journal tests' breaks, 2026-12-04; the Scoring and HMM tests' breaks, 2026-12-04; the Harness tests' breaks, 2026-12-04; the Verification and Privacy tests' breaks and the rule on source text only, 2026-12-04; the breaks for the Hosting gaps group 14 left for later, 2026-12-06; for the Scoring and HMM gaps group 16 left for later, 2026-12-07; for the Harness gaps group 17 left for later, 2026-12-07; review-brief.md listed and SCORE-005-b recorded, 2026-12-07. AI-generated. -->

# Verification records

How the README's requirements are verified (README §12 and §12.1). `CoverageMatrixTests` checks all
four files below in every test run.

| File | What it holds |
|---|---|
| [`coverage-matrix.md`](coverage-matrix.md) | Each requirement: its status, kind, tests, the pull requests that added them, and its fresh breaks. |
| [`review.md`](review.md) | The independent review (SM-VER-002): each test method's kind, whether its only assertion is text in the source, and what it checks. |
| `breaks.json` | The deliberate breaks: for each, the requirement it breaks and the exact text it changes. |
| `break-run.json` | What happened when the breaks were run: for each, whether it built and which tests failed. |

Beside them, [`review-brief.md`](review-brief.md) is the brief the reviewers follow, and how a review
is run. No test reads it.

## Why there is a fresh run

Every pull request that added tests recorded in its description that each test was seen failing
with the behavior deliberately broken (SM-VER-003). Those records are spread over many pull
requests and were made against code that has changed since. The fresh run breaks each met
requirement again, all at one commit, and keeps the result in the repository.

It doesn't replace the pull requests' records. A fresh break shows that a requirement's tests still
catch one break of its behavior. That each individual test was seen failing rests on the pull request
that added it ("Added in" in the matrix).

## `review.md`

Added 2026-12-01 (Task 12), from the design approved by Edwin West the same day.

- **The summary line:** `**Reviewed: R of N.** Source text only: Y. Not reviewed: U.`, where N is the
  number of entries, U those not reviewed, R the rest, and Y those whose only assertion is text in the
  source.
- **The table:** `| Test | Kind | Source text only | What it checks |`, one row per test method in the
  test assembly, as `Class.Method` in backticks, in ordinal order.
  - **Kind:** one or more of `behavior`, `known answer`, `inspection` and `source rule`, in that
    order; or `not reviewed`, with the other two cells empty. `source rule` only on tests that carry
    SM-PRIV-006.
  - **Source text only:** `yes` or `no`. A test whose only assertions are text in the source reads
    source code and checks neither what the code does nor its output, so an entry that says `yes` has
    the kind `source rule` alone (added 2026-12-04, PR F).
  - **What it checks:** one line, never empty for a reviewed test.
- **A test added or changed later** gets a row with `not reviewed`. That puts SM-VER-002 back to
  `Not met` until a fresh agent reviews it and fills the row in. `CoverageMatrixTests` finds a test
  added without a row, but it can't see that a reviewed test changed, so the pull request that
  changes a test marks its row.

## `breaks.json`

A JSON array, one object per break:

```json
{"id": "PRIV-001-a", "requirement": "SM-PRIV-001", "what": "the token pattern ends with $ …",
 "edits": [{"file": "src/SecretModel.Core/Privacy/TokenValidator.cs", "old": "…", "new": "…"}]}
```

- `id`: unique. By convention the requirement's ID without `SM-`, then a letter.
- `requirement`: a requirement in the README.
- `what`: the break in words.
- `edits`: each replaces `old`, which must occur exactly once in `file`, with `new`. Paths are
  relative to the repository and use `/`.

## `break-run.json`

```json
{"runs": [{"commit": "…", "date": "2026-11-30", "where": "Claude's cloud Linux workspace", "os": "…",
           "sdk": "10.0.404", "powershell": "7.6.10", "baseline": {"total_cases": 1059, "failed_cases": 0}}],
 "breaks": [{"id": "PRIV-001-a", "requirement": "SM-PRIV-001", "commit": "…", "build_exit": 0,
             "total_cases": 1059, "failed_cases": 3, "failed_tests": ["TokenValidatorTests.MalformedValues_AreRejected"],
             "seconds": 64}]}
```

- `runs`: one entry per commit the breaks were run at. Its baseline is the whole suite, unbroken,
  and must have passed.
- `breaks`: one entry per break, naming the commit it was run at.
  - `failed_cases` counts test cases (a method with data rows has one case per row).
  - `failed_tests` names each failed method once, as `Class.Method`. A data row's arguments are left
    out, so the published test card numbers some rows use never appear here.
  - A break that didn't build has `build_exit` other than 0 and `errors` instead of the counts.

The breaks for SM-VER-001, SM-VER-003 and SM-VER-005 break the matrix and these records themselves.
Their run is at a commit on the pull request's branch where those three were not yet marked met
(SM-VER-005); GitHub keeps a pull request's commits after it is merged.

## Running the breaks

`tools/breaks/run_breaks.py` needs Python 3 (standard library only), the .NET SDK on `PATH`,
Azurite running for the Blob tests, and PowerShell 7 for the harness tests (README §11.1). From a
clean clone, with no uncommitted changes and no untracked files:

```
python3 tools/breaks/run_breaks.py --repo . --work <a new folder outside the repository> --breaks docs/verification/breaks.json --record <a file outside the repository> --where "<where it ran>"
```

`--ids` runs only the breaks named. The runner copies the repository into `--work` and breaks only
the copy. Each break is a build plus the whole suite. In Claude's cloud Linux workspace on 2026-11-30,
most took 42 to 60 seconds, four HMM and scoring breaks took 136 to 652 seconds (SCORE-010-a slows
every scoring on purpose), and the 82 breaks at `73084b6` took 80 minutes in all.

## Breaks nothing caught

A break that no test catches shows a missing test, or code that can't matter. It isn't kept in
`breaks.json` while nothing catches it, since it shows nothing about its requirement; it is listed
here instead. The first three were run at `73084b6` on 2026-11-30, and the next two at `f89902e` on
2026-12-01 for the independent review (`review.md`, breaks X1 and X6 there); VER-005-c's runs are in
its row. The whole suite passed with each one in place.

| Break | What was broken | Why nothing caught it |
|---|---|---|
| HMM-010-a | parameter rows may be 1e-3 away from summing to 1 (the tolerance is 1e-9) | A gap in SM-HMM-010's test: it accepted a row 5e-10 off and rejected rows 0.1 and 0.2 off, but had no row just outside 1e-9. **Fixed by PR #26:** the test now rejects a row 2e-9 off, HMM-010-a failed it at `5b8a7d8`, and HMM-010-a is now in `breaks.json` and the record. |
| PS-001-a | the journal's hours shifted by one within each time bucket | Code that can't change SM-PS-001's behavior: the symbol depends only on the bucket. The exact hour rule isn't tested. PS-001-b (anomalies in the journal) is caught. **Fixed by PR #42:** the harness's journal is now pinned byte for byte (`GoldenVectors/harness.json`), PS-001-a failed `HarnessDataTests.Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken` and `ScoredPurchases_SameArguments_GiveTheSameList` at `86feab1`, and PS-001-a is now in `breaks.json` and the record. |
| PS-006-a | the harness tool's `ClientCertificates` emptied | Code that can't matter: the tool's certificate selection callback always gives the client certificate, so `ClientCertificates` has no effect. PS-006-b (the callback gives none) is caught. |
| SCORE-003-b | the scorer divides the window's log-likelihood by the options' window length, not the profile's | A missing test: every scoring test uses options whose window length equals the profile's, and `ScoringUsesTheProfilesW_WhateverTheOptionsSay` checks only the Viterbi path's length. Found by the independent review. **Fixed by PR #33:** the test now checks the window's log-likelihood and the whole result for options saying W = 1, 3 and 5, SCORE-003-b failed it at `931fa89`, and SCORE-003-b is now in `breaks.json` and the record. |
| PRIV-006-b | an identifier `CardNumbers` in `src/` | A gap in SM-PRIV-006's scan: it compares whole words, so plurals (`CardNumbers`, `cardholders`, `Pans`) are not hits, and `PANs` splits into `pa` and `ns`. Names declared inside an interpolated string's holes aren't scanned either. Found by the independent review. **Fixed by PR #34:** the scan counts plurals, keeps `PANs` whole and scans the code in holes; PRIV-006-b, -c (`PANs`) and -d (a name declared in a hole) each failed `ServerSource_HasNoForbiddenIdentifiers` at `537a9fa` and are now in `breaks.json` and the record. |
| VER-005-c | SM-OPS-003's "Added in" names `#999`, a pull request that doesn't exist (`docs/verification/coverage-matrix.md`), run at `6d0c9b4` and again at `9fdc0b0` on 2026-12-04 | As designed, not a missing test: whether a pull request added the tests is in `main`'s history, which no test has (CI checks out one commit, and `run_breaks.py` copies the repository without `.git`). `CoverageMatrixTests` checks only that "Added in" is empty or `#N` numbers. Edwin West decided on 2026-12-04 (PR F, Verification and Privacy) to leave it so. |

One recorded break failed only another requirement's test: QNT-008-a (amounts of $10,000 or more
get bin 0) failed SM-QNT-007's table test, but none of SM-QNT-008's own tests, which check amounts
up to $600. QNT-008-b (the prototype's wrap-around at $500) fails SM-QNT-008's own tests.

## Breaks of behavior with no requirement ID

`breaks.json` holds only breaks of a requirement in the README. A break of behavior that the README
describes without a requirement ID, checked by a test in the coverage matrix's table of tests with no
requirement ID, is listed here instead, with what it made fail.

| Break | What was broken | Run | What it made fail |
|---|---|---|---|
| PRIV-005-b | the ingestion loop's line for a file with a bad name logs the file's SHA-256 (`src/SecretModel.Api/Hosting/IngestionLoop.cs`) | at `49050d2` on 2026-12-03, in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10); the baseline, 1,131 test cases, passed; 69 seconds | 1 of 1,131 test cases: `IngestionLoopTests.EachFileHandled_GetsOneLogLine_AndTheBadNameLineNamesOnlyTheClient` |
| S3.2-a | the answer writes `fraud_score` as null when it isn't finite, instead of refusing it (`src/SecretModel.Api/Scoring/ScoreResponse.cs`: `writer.WriteNumber("fraud_score", result.FraudScore);` became `WriteNumberOrNull(writer, "fraud_score", double.IsFinite(result.FraudScore) ? result.FraudScore : null);`) | at `0ae0072` on 2026-12-04 UTC (the evening of 2026-12-03 Eastern), in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10); the baseline, 1,147 test cases, passed; 65 seconds | 3 of 1,147 test cases, the `fraud_score` rows of `ScoreResponseTests.Write_ANumberThatIsNotFinite_IsRefused` |
| S3.1-a | the server's answers have the content type `application/json`, without the charset (`src/SecretModel.Api/Hosting/ServerHost.cs`: `JsonType`) | at `ec3929b` on 2026-12-04, in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10); the baseline, 1,151 test cases, passed; 38 seconds | 34 of 1,151 test cases: `ServerScoreTests.ABrokenRequest_Is400_WithTheFirstBrokenRule`, `ServerScoreTests.ADamagedProfile_Is500_WithNoDetail_AndLoggedByTypeOnly`, `ServerScoreTests.ColdStart_GivesTheDocumentedAnswer_ByteForByte`, `ServerTests.Health_AnswersWithAnyOrNoCertificate_AndSaysNothingElse`, `ServerTests.NoCertificate_Is401_WithoutRepeatingTheRequest`, `ServerTests.RejectedCertificate_Is403_AndOnlyItsReasonAndThumbprintStartAreLogged`, `ServerTests.UnknownPath_Is404_WithoutRepeatingIt`, `ServerTests.WrongMethodOnHealth_Is405` |
| S3.2-b | the server scores every request as a cold start (`src/SecretModel.Api/Hosting/ServerHost.cs`: `FraudScorer.Score(stored?.Profile, symbol, Options)` became `FraudScorer.Score(null, symbol, Options)`) | at `ec3929b` on 2026-12-04, in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10); the baseline, 1,151 test cases, passed; 38 seconds | 11 of 1,151 test cases: `HarnessScoreTests.Score_AgainstTheRealServer_CountsEveryAnswer_AsTheScorerGivesThem`, `HarnessScriptTests.AgainstTheRealHomeModeServer_EveryCheckPasses_Exit0`, `ServerIngestionTests.AFileThatArrivesLater_IsIngestedByALaterRun`, `ServerIngestionTests.FilesWaitingAtStart_AreIngested_ThenTheCardIsScoredWarm`, `ServerProcessTests.ARestartOfTheServerProcess_ChangesNoAnswer_ByteForByte`, `ServerProcessTests.AsEdwinRunsIt_TheServerIngestsAJournalPlacedBeforeItStarts_AndScoresItsCards`, `ServerScoreTests.AnotherClientsProfile_IsNeverUsed_ForTheSameTokens`, `ServerScoreTests.WarmCard_GetsTheScorersAnswerForItsProfile_RepeatablyAndReadOnly` |
| S3.2-c | the journal reader checks the hour before the other properties (`src/SecretModel.Core/Journal/JournalFile.cs`: the hour check also put before the transaction token's) | at `ec3929b` on 2026-12-04, in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10); the baseline, 1,151 test cases, passed; 39 seconds | 5 of 1,151 test cases: `JournalFileTests.Read_TheFirstBrokenRule_IsTheReason`, `ReadTransactionTests.ReadTransaction_TheFirstBrokenRule_IsTheReason`, `ServerScoreTests.ABrokenRequest_Is400_WithTheFirstBrokenRule` |
| S3.3-a | the ingestion loop's retry line swaps records and new (`src/SecretModel.Api/Hosting/IngestionLoop.cs`) | at `ec3929b` on 2026-12-04, in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10); the baseline, 1,151 test cases, passed; 37 seconds | 1 of 1,151 test cases: `IngestionLoopTests.EachFileHandled_GetsOneLogLine_AndTheBadNameLineNamesOnlyTheClient` |
| S3.3-b | the ingestion loop doesn't wait for the server to start (`src/SecretModel.Api/Hosting/IngestionLoop.cs`: `await started.Task;` removed) | at `ec3929b` on 2026-12-04, in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10); the baseline, 1,151 test cases, passed; 39 seconds | 3 of 1,151 test cases: `IngestionLoopTests.NoRun_StartsBeforeTheServerHasStarted`, `IngestionLoopTests.Stopping_BeforeTheServerHasStarted_EndsAtOnce_WithNoRun`, `ServerIngestionTests.AServerThatCantTakeItsAddress_NeverIngests` |
| S7.1-a | each synthetic shopper's seed is mixed with the process id (`tools/SecretModel.Synthetic/SyntheticShopper.cs`: `rng = new SplitMix64(seed);` became `rng = new SplitMix64(seed ^ (ulong)Environment.ProcessId);`) | at `f8bbe5d` on 2026-12-04, in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10); the baseline, 1,151 test cases, passed; 37 seconds | 3 of 1,151 test cases: `FraudScorerTests.Result_HasTheViterbiPath_AndThe5thTo95thPercentileRange`, `FraudScorerTests.SyntheticShoppers_AreReproducible`, `HarnessScriptTests.AgainstTheRealHomeModeServer_EveryCheckPasses_Exit0` |

PRIV-005-b was recorded under SM-PRIV-005 in #37, while that test carried SM-PRIV-005. The independent
review (groups 10 and 11 in `review.md`) found that no value that fails SM-PRIV-002 can reach the
ingestion loop, so the test can't show SM-PRIV-005, and a logged SHA-256 doesn't break it. The pull
request on the tags that didn't fit (#38) removed the test's SM-PRIV-005 tag and moved this break here from
`breaks.json` and `break-run.json`; its exact edit and its record are in those files at `da57d52`. The
behavior it breaks is README §3.3's log line for a file with a bad name, which names only the client
and the outcome. That a bad name is never logged is checked end to end, under SM-PRIV-005, by
`ServerIngestionTests.FilesWaitingAtStart_AreIngested_ThenTheCardIsScoredWarm`.

S3.2-a is named for README §3.2, whose answer format says every number is finite; it has no
requirement ID. Review group 12 found that the test tried only `window_log_likelihood`, with two of
the three values that aren't finite. #38 widened the test to all six numbers and all three values,
and recorded this break at the commit that did (`review.md`, "How Claude checked the findings"). The
test as it was passed against this break.

S3.1-a, S3.2-b, S3.2-c, S3.3-a and S3.3-b were recorded for the Hosting tests that couldn't catch
their own fault (#39; `review.md`, groups 1, 11 and 12). Each failed the test #39 changed. Run the
same way at `a391dd4`, before #39, S3.1-a and S3.3-a failed nothing, S3.2-b failed 10 cases but not
`ARestartOfTheServerProcess_ChangesNoAnswer_ByteForByte`, S3.2-c failed only the two journal reader
tests, and S3.3-b failed the same three tests (`AServerThatCantTakeItsAddress_NeverIngests` caught it
then because the early run finished within its 500 ms wait).

S7.1-a is named for README §7.1, whose synthetic shoppers are made from their seed; it has no
requirement ID. It was recorded for the Scoring and HMM tests that couldn't catch their own fault
(#41; `review.md`, group 12). It failed the test #41 changed, which now compares shoppers 9 and 10 with
`GoldenVectors/synthetic.json`. Run the same way at `9fcacb5`, before #41, it failed the harness's
end-to-end test and `FraudScorerTests.ViterbiPath_IsConditionedOnTheHistory_NotOnPi`, but not
`SyntheticShoppers_AreReproducible`. The other tests it fails do so only because the shoppers' data
changes, and which ones depends on the process id: at `f8bbe5d` it was
`Result_HasTheViterbiPath_AndThe5thTo95thPercentileRange`'s guards.

## Storage and Journal tests that couldn't catch their own fault

Six breaks in `breaks.json` were added for the Storage and Journal tests that couldn't catch their
own fault (#40; `review.md`, groups 2, 3 and 12), and recorded in `break-run.json` at `694ab19`.
Each failed the test #40 changed. Run the same way at `563454f`, before #40, with the tests as they
were, none of them failed that test:

| Break | What was broken | Failed at `563454f` | The test #40 changed |
|---|---|---|---|
| JRNL-008-c | the Home-mode audit log starts with a UTF-8 byte-order mark | 1 case: `FileAuditLogTests.Append_AddsOneLinePerEntry_AtThePathFromTheClientHashOnly` | `BlobAuditLogTests.TheIngestor_StoresTheSameBytes_OnTheAzureStores_AsOnTheHomeStores` |
| JRNL-006-b | the Blob journal source reads whatever version is current, ignoring the listed ETag | 2 cases: `BlobJournalSourceTests.Move_OfAFileChangedSinceItWasListed_MovesNothing`, `BlobJournalSourceTests.Read_OfAFileChangedOrRemovedSinceItWasListed_FailsWithoutNamingIt` | `BlobJournalSourceTests.Read_GivesTheListedVersion` |
| JRNL-006-c | the Blob journal source doesn't sort clients or files | 1 case: `BlobJournalSourceTests.List_SortsClientsAndFilesByName_WhateverOrderTheListingComesIn` | `BlobJournalSourceTests.List_GivesOnlyJsonlBlobsDirectlyInEachClientFolder_InOrdinalOrder_WithTheirETags` |
| JRNL-002-b | the journal reader keeps each quarantined line's text in a non-public member of the result | nothing | `JournalFileTests.TheResult_HoldsNoTextFromAQuarantinedLine` |
| AUTH-003-b | a client id must be 2 to 64 characters | 2 cases of `JournalNamesTests.ClientIds_ThatFollowTheRule_AreValid` | `JournalNamesTests.ClientIds_Are1To64Characters` |
| JRNL-008-d | a journal file name's stem must be 2 to 100 characters | 2 cases of `JournalNamesTests.FileNames_ThatFollowTheRule_AreValid` | `JournalNamesTests.FileNames_Are1To100CharactersBeforeTheExtension` |

Both runs were in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10, Azurite
3.38.0); each baseline, 1,151 test cases, passed.

## Scoring and HMM tests that couldn't catch their own fault

Seven breaks in `breaks.json` were added for the Scoring and HMM tests that couldn't catch their own
fault (#41; `review.md`, groups 4, 10 and 12), and recorded in `break-run.json` at `f8bbe5d`. Each
failed the test #41 changed. Run the same way at `9fcacb5`, before #41, with the tests as they were,
none of them failed that test:

| Break | What was broken | Failed at `9fcacb5` | The test #41 changed |
|---|---|---|---|
| SCORE-012-c | the baseline is built from the oldest windows, inside the training part, not the held-out ones | 3 tests: `FraudScorerTests.Baseline_IsEveryHeldOutWindowOfLengthW_ConditionedTheSameWay` and two end-to-end tests | `CardProfileTests.Model_IsTrainedOnTheOlderPartOnly` |
| SCORE-001-b | the scorer scores symbol 0 in place of the new symbol | 9 tests, among them `FraudScorerTests.WindowLikelihood_IsConditionedOnTheWholeHistory_AndDividedByW` | `FraudScorerTests.Window_IsTheLastWMinus1HistorySymbolsPlusTheNewOne` |
| HMM-012-b | the per-step log-likelihoods come out in reverse order, with the same total | 6 tests, among them `ConditionalLikelihoodTests.ContinuingFromTheFilteredState_GivesTheSameStepsAsTheWholeSequence` | `ConditionalLikelihoodTests.Steps_SumToTheLogLikelihood_AndMatchTheExactFixture` |
| SCORE-013-b | the feature backoff is uniform (X2 in `review.md`) | 5 tests, among them `CardProfileTests.UnseenCombinationOfHabitualFeatures_IsMorePlausibleThanUnusualFeatures` | `CardProfileTests.FeatureBackoff_IsADistribution_ForEveryState`, `CardProfileTests.SmoothedEmissions_AreTheDocumentedMixture` |
| SCORE-009-b | the Viterbi path is all state 0 | 1 test: `FraudScorerTests.ViterbiPath_IsConditionedOnTheHistory_NotOnPi` | `FraudScorerTests.Result_HasTheViterbiPath_AndThe5thTo95thPercentileRange` |
| SCORE-009-c | the Viterbi path starts from pi, not from the state before the window | 1 test: the same | the same |
| PRIV-003-b | the profile file's `window` holds W + 1, and the reader takes 1 away | 3 tests, the profile file's known-answer and rule tests | `CardProfileFileTests.File_HoldsOnlySymbolsCountsAndModelParameters` |

The review's finding on `CardHistoryFileTests.Read_AFileThatBreaksTheFormat_IsRejected` (each row
checks only the exception type) was measured too, and the test was left as it is, as Edwin West
chose. Of three reader faults run at `9fcacb5`, the two that let a broken file through (a leading
minus sign read, a repeated property allowed) each failed that test. The third read numbers of up to
18 digits, so a 13-digit `seq` was refused by the range check instead of the digit check: it failed
nothing, and it isn't a fault, because the file is still rejected and `docs/formats/history-v1.md`
doesn't say which rule refuses it.

Both runs were in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10, Azurite
3.38.0); each baseline, 1,151 test cases, passed.

## Harness tests that couldn't catch their own fault

Fourteen breaks in `breaks.json` were added for the Harness tests that couldn't catch their own fault
(#42; `review.md`, groups 5 and 10), and recorded in `break-run.json` at `86feab1`. Each failed the
test #42 changed. Run the same way at `a2ef732`, before #42, with the tests as they were, none of them
failed that test:

| Break | What was broken | Failed at `a2ef732` | The test #42 changed |
|---|---|---|---|
| PS-003-c | `HarnessCounts.For` swaps habitual and takeover (X3 in `review.md`) | 2 tests, both end to end: `HarnessScriptTests.AgainstTheRealHomeModeServer_EveryCheckPasses_Exit0`, `ServerProcessTests.AsEdwinRunsIt_TheServerIngestsAJournalPlacedBeforeItStarts_AndScoresItsCards` | `HarnessScoreTests.Score_AgainstTheRealServer_CountsEveryAnswer_AsTheScorerGivesThem` |
| PS-001-a | the journal's hours shifted by one within each time bucket | nothing | `HarnessDataTests.Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken`, `HarnessDataTests.ScoredPurchases_SameArguments_GiveTheSameList` |
| PS-001-c | the token label has `/` in place of `:` after `secretmodel-harness` | nothing | the same |
| PS-001-d | the tokens take the last 24 hex digits, not the first | nothing | the same |
| PS-001-e | a space after `seq`'s comma in each journal line | nothing | `HarnessDataTests.Journal_SameArguments_GiveTheSameBytes_AnotherSeed_SharesNoToken` |
| PS-001-f | the unknown card's card token uses another label | nothing | `HarnessDataTests.ScoredPurchases_SameArguments_GiveTheSameList` |
| PS-001-g | the `--history` and `--seed` limit messages repeat the value typed | nothing | `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing` |
| PS-001-h | after the usage, a line repeats each value read that isn't a whole number | 1 test: `HarnessScoreTests.Score_RefusesBadSettings_Exit2_RepeatingNothing`, only because the folder repeated holds that test's own folder | `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing`; it now also fails the score and negative bad-settings tests |
| PS-003-d | after the thumbprint message, a second line repeats `--url` | nothing | `HarnessScoreTests.Score_RefusesBadSettings_Exit2_RepeatingNothing` |
| PS-003-e | after the password message, a second line repeats `--client-pfx` | nothing | the same |
| PS-003-f | after the https message, a second line repeats `--server-thumbprint` | nothing | the same, and `HarnessNegativeTests.Negative_RefusesBadSettings_Exit2_RepeatingNothing` |
| PS-005-d | the script repeats `-ClientPfx` or `-OtherClientPfx` on a second line when it isn't a file | nothing | `HarnessScriptTests.ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing` |
| PS-005-e | the script repeats an unknown argument on a second line | nothing | the same |
| PS-005-f | the script repeats `-JournalFolder` on a second line when it isn't a folder | nothing | the same |

A first try at four of these (PS-003-f and PS-005-d to -f) changed the message text itself, so the
tests caught them only because the expected message no longer matched; they were rewritten to add a
second line, as above, before either run. Both runs were in Claude's cloud Linux workspace (.NET SDK
10.0.404, PowerShell 7.6.10, Azurite 3.38.0); each baseline, 1,151 test cases, passed. The script's
breaks ran under PowerShell 7 only, not under Windows PowerShell 5.1.

## Verification and Privacy tests that couldn't catch their own fault

Ten breaks in `breaks.json` were added for the Verification and Privacy tests that couldn't catch
their own fault (#43; `review.md`, groups 2, 3, 5 and 6), and recorded in `break-run.json` at
`9fdc0b0`. Each failed the test #43 changed. Run the same way at `6d0c9b4`, before #43, with the tests
as they were, none of them failed anything:

| Break | What was broken | Failed at `9fdc0b0` |
|---|---|---|
| VER-005-b | SM-PS-006, met for Home mode only, loses its note | `CoverageMatrixTests.EveryCell_HoldsOneOfItsAllowedValues` |
| VER-001-b | SM-TOK-008 put on the `VaultSecretTests` class | `CoverageMatrixTests.EachRowsTests_AreExactlyTheTestMethodsCarryingItsId` |
| VER-001-c | SM-TOK-008 put on the test assembly | the same, and `EveryTestWithoutARequirementId_IsListed_WithASectionOfTheReadme` |
| VER-002-f | a review entry of kind `behavior` says `yes` (source text only) while SM-VER-002 is not met | `CoverageMatrixTests.EveryReviewEntry_HoldsAllowedValues_AndAReviewedOneSaysWhatItChecks` |
| OPS-003-d | the server references the client library in Debug only (`_ = typeof(ClientTokenizer)` under `#if DEBUG`, which the compiler drops, so only the build output and its dependency list show it) | `VaultSecretTests.TheServer_NeitherReferencesNorShipsTheClientLibrary` |
| OPS-003-h | the same, with `GC.KeepAlive(typeof(ClientTokenizer))`, which the compiler keeps | both `VaultSecretTests` |
| OPS-003-e | Core refers to `HKDF.Extract`, on a branch never taken | `VaultSecretTests.NoSecretModelAssemblyTheServerLoads_UsesAKeyedHash` |
| OPS-003-f | Core refers to `Kmac256.HashData`, on a branch never taken | the same |
| OPS-003-g | Core refers to `Rfc2898DeriveBytes.Pbkdf2`, on a branch never taken | the same |
| TOK-008-b | the table and the golden file both labelled Python 3.12 / Unicode 15.0 | `ReferenceTextTests.TableUnicodeVersion_MatchesTheGoldenFile` |

The first change commit, `62eb3bb`, required the kind `inspection` for an entry that says `yes`;
review group 18 found that the review brief calls such a test `source rule`, and `9fdc0b0` changed the
rule. At `62eb3bb` the nine breaks then written each failed the same test as above. OPS-003-h was
added after OPS-003-d showed that `_ = typeof(...)` leaves no reference in the assembly. VER-005-c is
under "Breaks nothing caught". Python 3.12 gives the same lowercase hashes as 3.13 (measured
2026-12-04), so TOK-008-b stands for a table and golden file both regenerated with it. All runs were
in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10, Azurite 3.38.0); each
baseline, 1,151 test cases, passed.

## Hosting gaps that review group 14 left for later

Ten breaks in `breaks.json` were added for the Hosting gaps that review group 14 left for later
(`review.md`, groups 14, 20 and 21), and recorded in `break-run.json` at `b5b1a4d`. Each failed the
test this change made catch it. Run the same way at `9351a87`, before the change, with the tests as
they were, only PRIV-005-d failed that test, and only in the self-signed row, whose issuer is its
subject:

| Break | What was broken | Failed at `9351a87` | The test changed |
|---|---|---|---|
| PRIV-005-c | the log guard adds each exception's message after its type name | 8 cases, but not the test changed | `ServerScoreTests.ADamagedProfile_Is500_WithNoDetail_AndLoggedByTypeOnly` |
| PRIV-005-d | a rejected certificate's log entry also names its issuer | 1 case: the self-signed row of the test changed | `ServerTests.RejectedCertificate_Is403_AndOnlyItsReasonAndThumbprintStartAreLogged` (all 6 rows) |
| PRIV-005-e | a rejected certificate's log entry also gives its serial number | nothing | the same |
| PRIV-005-f | a rejected certificate also gets a second log entry, with its reason alone | nothing | the same |
| PRIV-004-c | every error answer written by `WriteErrorAsync` has a header that repeats the request's path | nothing | `ServerTests.NoCertificate_Is401_WithoutRepeatingTheRequest` |
| PRIV-004-d | a 404 or 405 answer has a header that repeats the request's path | nothing | `ServerTests.UnknownPath_Is404_WithoutRepeatingIt` |
| AUTH-002-b | the test authority's name is `CN=Some Other CA` | nothing | `CertificateSetTests.Write_MakesAnAuthorityAServerAndClientsTheValidatorAccepts` |
| AUTH-002-c | `server.pfx` leaves out the computer's name | nothing | the same |
| AUTH-002-d | `server.pfx` is issued by another authority, not `ca.cer` | nothing | the same |
| AUTH-002-e | `server.pfx` is valid for six months, not a year | nothing | the same |

A server certificate valid for two years was tried first, at `9351a87`: the tool then fails, because
.NET won't issue a certificate that outlives its authority, so it was replaced by AUTH-002-e. All runs
were in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10, Azurite 3.38.0); each
baseline, 1,151 test cases, passed.

## Scoring and HMM gaps that review group 16 left for later

Five breaks in `breaks.json` were added for the Scoring and HMM gaps that review group 16 left for
later (`review.md`, groups 16 and 22), and recorded in `break-run.json` at `9933832`. Each failed the
test this change made catch it. Run the same way at `9351a87`, before the change, with the tests as
they were, none of them failed that test:

| Break | What was broken | Failed at `9351a87` | The test changed |
|---|---|---|---|
| SCORE-013-c | smoothing swaps the backoff of symbols 2 and 3 | nothing | `CardProfileTests.SmoothedEmissions_AreTheDocumentedMixture` |
| SCORE-013-d | smoothing swaps transition columns 1 and 2 | nothing | the same |
| SCORE-013-e | smoothing reverses pi | 1 case: `FraudScorerTests.Result_HasTheViterbiPath_AndThe5thTo95thPercentileRange` | the same |
| PRIV-003-c | the profile's recent symbols are each given plus 512 | 23 cases, but not the test changed (the profile reader rejects them) | `CardProfileFileTests.File_HoldsOnlySymbolsCountsAndModelParameters` |
| PRIV-003-d | the profile's seen symbols are each given plus 512 | 44 cases, but not the test changed | the same |

All runs were in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10, Azurite
3.38.0); each baseline, 1,151 test cases, passed.

## Harness gaps that review group 17 left for later

Four breaks in `breaks.json` were added for the Harness gaps that review group 17 left for later
(`review.md`, groups 17 and 23), and recorded in `break-run.json` at `68ab806`. Each failed the test
this change made catch it. Run the same way at `9351a87`, before the change, with the tests as they
were, none of them failed anything:

| Break | What was broken | The test changed |
|---|---|---|
| PS-005-g | the script creates a `-JournalFolder` that isn't there while refusing it | `HarnessScriptTests.ASettingThatCantBeUsed_Exit2_TouchingNothing_RepeatingNothing` |
| PS-005-h | the script writes a file beside `-ClientPfx` when a setting is missing | the same |
| PS-001-i | the harness tool repeats an unknown command word | `HarnessCommandTests.Journal_RefusesBadArguments_WritingNothing_AndRepeatingNothing` |
| PS-001-j | `journal` with no `--out` creates a folder where the tool runs | the same |

All runs were in Claude's cloud Linux workspace (.NET SDK 10.0.404, PowerShell 7.6.10, Azurite
3.38.0); the baseline was 1,151 test cases at `9351a87` and 1,153 at `68ab806`, and each passed.

## The cold start's fraud score

README v0.44 added the cold start's fraud score to SM-SCORE-005: halfway between the two verdict
thresholds, 0.5 with the defaults. The tests already asserted it, so no test changed. Break
SCORE-005-b (the score is the lower threshold, so the verdict is still `REVIEW`) was recorded in
`break-run.json` at `cbfe7a1`. It failed both of SM-SCORE-005's tests,
`FraudScorerTests.ColdStart_IsReview_WithZeroConfidence_AndItsFactor` and
`ServerScoreTests.ColdStart_GivesTheDocumentedAnswer_ByteForByte`, and two other server tests that
expect a cold start's answer. The run was in Claude's cloud Linux workspace (.NET SDK 10.0.404,
PowerShell 7.6.10, Azurite 3.38.0); the baseline, 1,153 test cases, passed.
