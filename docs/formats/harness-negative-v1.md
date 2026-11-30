<!-- Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by Edwin West the same day (Task 11, decision D6b). AI-generated. -->

# Harness negative suite, version 1

What `SecretModel.Harness negative` prints on success (README §11.1, SM-PS-004): what six requests
the server must refuse, or answer as cold start, got back, for `Invoke-Harness.ps1` to check. The
tool writes it with `SecretModel.Harness.NegativeResult` and reports what it saw; the script decides
whether each check passed. This document locks the format. The known-answer test
`HarnessNegativeTests.Negative_TheDocumentedExamples_GiveTheDocumentedBytes` checks the examples
below byte for byte.

## The six requests

Each goes over its own connection, accepting only the pinned server certificate. Each sends the same
body: the first purchase to score, a habitual purchase on the first card of the client's harness
journal (README §11.1), except where the table says otherwise.

| Property | The request |
|---|---|
| `no_certificate` | No client certificate. |
| `unlisted_certificate` | A self-signed client certificate made for this run, on no allowlist. No file is written. |
| `forged_header` | No client certificate in the handshake, and the client's own certificate (base64 DER) in an `X-ARR-ClientCert` header. |
| `card_number` | The client's certificate, with the card token replaced by the published test card number `4111111111111111`. |
| `token_prefixed_card_number` | The same, with `tok_4111111111111111`. |
| `other_client` | The other client's certificate, for the client's card. |

## Text

- One line of UTF-8 JSON, ASCII only, with no byte-order mark and no whitespace, and one `\n` at the end.
- One object with exactly the six properties above, in that order. Each is an object:
  - every one has `status`: the HTTP status code as a whole number, or `null` when no HTTP answer came
    back (such as a server that closes the connection during the TLS handshake);
  - `card_number` and `token_prefixed_card_number` also have `echoed`: `true` when the answer's body
    or one of its headers held `4111111111111111`, otherwise `false`;
  - `other_client` also has `verdict`, the answer's verdict as a string when it was `200` in the
    locked format (`docs/formats/score-response-v1.md`) for that request's transaction token,
    otherwise `null`; and `cold_start`, `true` when that answer's `anomaly_factors` held
    `cold_start_no_history`, otherwise `false`.
- The properties within each object come in the order given here.

Before the six requests, the tool asks for `/health` with the client's certificate. If the server can't be
reached, or its certificate isn't the pinned one, nothing is printed and the exit code is 2.

## Examples (known answer)

Byte counts and SHA-256 hashes were computed by Python from these exact texts, each with its `\n`,
not by the C# under test.

**A.** Every request got what the Home-mode server must answer: 273 bytes, SHA-256
`bfcd55f9f8b8e3563762764373160b0514c831fe5ebfbbfdafe43a2ef08447aa`.

```json
{"no_certificate":{"status":401},"unlisted_certificate":{"status":403},"forged_header":{"status":401},"card_number":{"status":400,"echoed":false},"token_prefixed_card_number":{"status":400,"echoed":false},"other_client":{"status":200,"verdict":"REVIEW","cold_start":true}}
```

**B.** Made up, as a server that gets everything wrong might answer: 271 bytes, SHA-256
`86392a49e240984b5eaeb8cc73597849c97e859784866f8e68cc1b3f9e7bece1`.

```json
{"no_certificate":{"status":null},"unlisted_certificate":{"status":200},"forged_header":{"status":null},"card_number":{"status":200,"echoed":true},"token_prefixed_card_number":{"status":200,"echoed":false},"other_client":{"status":500,"verdict":null,"cold_start":false}}
```
