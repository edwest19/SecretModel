# Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-12-04, from the design approved by
# Edwin West the same day (PR F, Harness, point 2a). AI-generated.
#
# Generates tests/SecretModel.Tests/GoldenVectors/harness.json: the harness's journal and purchases to
# score for 2 cards, seed 9, 50 purchases each (README section 11.1), pinned by byte count, SHA-256 and
# sample lines, so that HarnessDataTests compares the C# tool with values made outside it. README
# section 11.1 promises that the same arguments give the same file byte for byte.
#
# An independent Python port of tools/SecretModel.Harness/HarnessData.cs, written from README section
# 11.1 and docs/formats/journal-v1.md, not a call into the C#. It reuses the shopper port of
# generate_synthetic_vectors.py (itself checked against the published SplitMix64 outputs) and adds the
# takeover anomaly (SyntheticShopper.Anomaly, README section 7.1). The category names and their group
# numbers come from the Python reference, reference/python/client/quantizer.py (MCC_GROUPS), which
# docs/formats/journal-v1.md lists in the same order.
#
# Standard library only. Run from the repository root:   python3 -I tools/golden/generate_harness_vectors.py

import hashlib
import importlib.util
import json
import os

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
OUT = os.path.join(REPO, "tests", "SecretModel.Tests", "GoldenVectors", "harness.json")

CARDS, SEED, HISTORY = 2, 9, 50
HABITUAL, TAKEOVER = 100, 100

# reference/python/client/quantizer.py, MCC_GROUPS: group g is CATEGORIES[g].
CATEGORIES = ["grocery", "gas", "restaurant", "retail", "travel", "online_market", "atm", "other"]

_spec = importlib.util.spec_from_file_location("generate_synthetic_vectors", os.path.join(HERE, "generate_synthetic_vectors.py"))
synthetic = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(synthetic)


def token(kind, owner, number):
    # tok_{kind}_ and the first 24 hex digits of SHA-256 over secretmodel-harness:{kind}:{seed}:{number}.
    digest = hashlib.sha256(f"secretmodel-harness:{kind}:{owner}:{number}".encode("utf-8")).hexdigest()
    return f"tok_{kind}_{digest[:24]}"


def hour(time_bucket, number):
    # 6 x time bucket + number mod 6.
    return 6 * time_bucket + number % 6


def fields(transaction, customer, card, purchase, number):
    amount_bin, mcc_group, time_bucket, is_online = purchase
    return (f'"transaction_token":"{transaction}","customer_token":"{customer}","card_token":"{card}",'
            f'"amount_bin":{amount_bin},"merchant_category":"{CATEGORIES[mcc_group]}",'
            f'"hour":{hour(time_bucket, number)},"is_online":{"true" if is_online else "false"}}}')


def takeover(shopper):
    # ATM, travel or online market, amount bin 6 or 7, mostly at night and mostly online (README 7.1).
    # Arguments are evaluated left to right in both languages.
    amount_bin = 6 + shopper.next(2)
    mcc_group = shopper.pick([4, 5, 6])
    time_bucket = 0 if shopper.rng.next_unit_interval() < 0.7 else shopper.next(4)
    is_online = shopper.rng.next_unit_interval() < 0.8
    return (amount_bin, mcc_group, time_bucket, is_online)


def journal():
    lines = []
    for c in range(CARDS):
        seed = SEED + c
        shopper = synthetic.SyntheticShopper(seed)
        customer, card = token("cus", seed, 0), token("card", seed, 0)
        for seq in range(1, HISTORY + 1):
            lines.append('{"seq":' + str(seq) + "," + fields(token("txn", seed, seq), customer, card, shopper.next_purchase(), seq) + "\n")
    return "".join(lines).encode("utf-8")


def scored_purchases():
    bodies = []
    for c in range(CARDS):
        seed = SEED + c
        shopper = synthetic.SyntheticShopper(seed)
        for _ in range(HISTORY):
            shopper.next_purchase()
        customer, card = token("cus", seed, 0), token("card", seed, 0)
        n = HISTORY
        for _ in range(HABITUAL):
            n += 1
            bodies.append("{" + fields(token("txn", seed, n), customer, card, shopper.next_purchase(), n))
        for _ in range(TAKEOVER):
            n += 1
            bodies.append("{" + fields(token("txn", seed, n), customer, card, takeover(shopper), n))
    # The card in no harness journal: label unknown-card, amount bin 3, grocery, time bucket 2, in person, number 0.
    bodies.append("{" + fields(token("txn", "unknown-card", 1), token("cus", "unknown-card", 0), token("card", "unknown-card", 0), (3, 0, 2, False), 0))
    return bodies


def main():
    data = journal()
    bodies = scored_purchases()
    joined = "\n".join(bodies).encode("utf-8")
    doc = {
        "description": "The harness's journal and purchases to score for 2 cards, seed 9, 50 purchases (README section 11.1), "
                       "from tools/golden/generate_harness_vectors.py: an independent Python port of HarnessData, using the "
                       "shopper port checked against splitmix64.json. scored_sha256 is over the bodies joined by a newline. "
                       "Not made by the C# under test.",
        "cards": CARDS,
        "seed": SEED,
        "history": HISTORY,
        "journal_bytes": len(data),
        "journal_sha256": hashlib.sha256(data).hexdigest(),
        "journal_first_line": data.decode("utf-8").split("\n")[0],
        "scored_count": len(bodies),
        "scored_sha256": hashlib.sha256(joined).hexdigest(),
        "scored_first_habitual": bodies[0],
        "scored_first_takeover": bodies[HABITUAL],
        "scored_unknown_card": bodies[-1],
    }
    with open(OUT, "w", encoding="ascii", newline="\n") as f:
        f.write(json.dumps(doc, indent=1, sort_keys=True, ensure_ascii=True) + "\n")
    print(f"wrote {os.path.relpath(OUT, REPO)}: journal {doc['journal_bytes']} bytes, {doc['scored_count']} purchases")


if __name__ == "__main__":
    main()
