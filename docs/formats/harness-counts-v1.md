<!-- Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29, from the design approved by Edwin West the same day (Task 10, decision 10). AI-generated. -->

# Harness counts, version 1

What `SecretModel.Harness score` prints on success (README §11.1): how the server's answers came out
for each kind of purchase, for `Invoke-Harness.ps1` to check. The tool writes it with
`SecretModel.Harness.HarnessCounts`. This document locks the format. The known-answer test
`HarnessScoreTests.Counts_TheDocumentedExamples_GiveTheDocumentedBytes` checks the examples below
byte for byte.

## Text

- One line of UTF-8 JSON, ASCII only, with no byte-order mark and no whitespace, and one `\n` at the end.
- One object with exactly these three properties, in this order: `habitual`, `takeover`, `unknown_card`.
  - `habitual`: the card's later habitual purchases (100 per card).
  - `takeover`: the takeover purchases (100 per card).
  - `unknown_card`: the one purchase on a card that is in no harness journal.
- Each is an object with exactly these five whole numbers, in this order:

| Property | Meaning |
|---|---|
| `legit` | Answers of `200` in the locked format (docs/formats/score-response-v1.md) with verdict `LEGIT`. |
| `review` | The same, with verdict `REVIEW`. |
| `fraud_suspected` | The same, with verdict `FRAUD_SUSPECTED`. |
| `cold_start` | Of those three, the answers whose `anomaly_factors` hold `cold_start_no_history`. |
| `failed` | Answers that weren't `200`, or weren't in the locked format for that request's `transaction_token`. |

So `legit + review + fraud_suspected + failed` is the number of purchases of that kind. If the server
can't be reached, or its certificate isn't the pinned one, nothing is printed and the exit code is 2.

## Examples (known answer)

Byte counts and SHA-256 hashes were computed by Python from these exact texts, each with its `\n`,
not by the C# under test. The numbers are made up.

**A.** 254 bytes, SHA-256 `31a336857312e024f852516bd655a329a97a668cb53ae37955f7c5431f062f61`.

```json
{"habitual":{"legit":1939,"review":41,"fraud_suspected":20,"cold_start":0,"failed":0},"takeover":{"legit":0,"review":6,"fraud_suspected":1994,"cold_start":0,"failed":0},"unknown_card":{"legit":0,"review":1,"fraud_suspected":0,"cold_start":1,"failed":0}}
```

**B.** Every answer failed, as for a client certificate the server doesn't accept, with 2 cards:
250 bytes, SHA-256 `b9f3daa324059226766198ec2f87602406d377fd9c252ed546f59418932d265e`.

```json
{"habitual":{"legit":0,"review":0,"fraud_suspected":0,"cold_start":0,"failed":200},"takeover":{"legit":0,"review":0,"fraud_suspected":0,"cold_start":0,"failed":200},"unknown_card":{"legit":0,"review":0,"fraud_suspected":0,"cold_start":0,"failed":1}}
```
