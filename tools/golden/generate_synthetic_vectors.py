# Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-12-04, from the design approved by
# Edwin West the same day (PR F, Scoring and HMM, point 8). AI-generated.
#
# Generates tests/SecretModel.Tests/GoldenVectors/synthetic.json: the first 50 symbols of synthetic
# shoppers 9 and 10 (README §7.1), so that FraudScorerTests.SyntheticShoppers_AreReproducible compares
# the C# shopper with values made outside it, not only with itself in one process.
#
# This is an independent Python port of SplitMix64 (src/SecretModel.Core/Hmm/SplitMix64.cs) and of
# SyntheticShopper (tools/SecretModel.Synthetic/SyntheticShopper.cs), written from their source, not
# a call into the C#. The port is checked first against splitmix64.json, the published reference
# outputs. The shopper uses only 64-bit integer steps and, on doubles, +, -, *, / by a power of two
# and comparisons. Python floats are IEEE-754 doubles, and those operations round the same way in
# Python and .NET, so the port gives the same symbols exactly.
#
# Standard library only. Run from the repository root:   python3 -I tools/golden/generate_synthetic_vectors.py

import json
import os

REPO = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GOLDEN = os.path.join(REPO, "tests", "SecretModel.Tests", "GoldenVectors")
OUT = os.path.join(GOLDEN, "synthetic.json")

MASK = (1 << 64) - 1
MODES = 3
SEEDS = [9, 10]
COUNT = 50


class SplitMix64:
    """Sebastiano Vigna's splitmix64.c: the seed sets the state directly."""

    def __init__(self, seed):
        self.state = seed & MASK

    def next_uint64(self):
        self.state = (self.state + 0x9E3779B97F4A7C15) & MASK
        z = self.state
        z = ((z ^ (z >> 30)) * 0xBF58476D1CE4E5B9) & MASK
        z = ((z ^ (z >> 27)) * 0x94D049BB133111EB) & MASK
        return z ^ (z >> 31)

    def next_unit_interval(self):
        # ((x >> 11) + 1) * 2^-53: in (0, 1], as SplitMix64.NextUnitInterval.
        return ((self.next_uint64() >> 11) + 1) * (1.0 / 9007199254740992.0)


def pack(amount_bin, mcc_group, time_bucket, is_online):
    # README SM-QNT-001: symbol = amount_bin * 64 + mcc_group * 8 + time_bucket * 2 + online.
    return amount_bin * 64 + mcc_group * 8 + time_bucket * 2 + (1 if is_online else 0)


class SyntheticShopper:
    def __init__(self, seed):
        self.rng = SplitMix64(seed)
        self.mcc, self.amount_bins, self.time_buckets, self.online_rate, self.transitions = [], [], [], [], []
        for m in range(MODES):
            self.mcc.append(self.distinct(2 + self.next(2), 6))
            low = self.next(4)
            self.amount_bins.append([b for b in range(low, low + 2 + self.next(2)) if b <= 5])
            self.time_buckets.append(self.distinct(1 + self.next(2), 4))
            if m == 2:
                self.online_rate.append(0.3 + 0.2 * self.rng.next_unit_interval())
            else:
                self.online_rate.append(0.05 * self.rng.next_unit_interval())
            stay = 0.5 + 0.3 * self.rng.next_unit_interval()
            self.transitions.append([stay if n == m else (1 - stay) / (MODES - 1) for n in range(MODES)])
        self.mode = self.next(MODES)

    def next(self, count):
        return self.rng.next_uint64() % count

    def pick(self, values):
        return values[self.next(len(values))]

    def distinct(self, count, size):
        chosen = []
        while len(chosen) < count:
            v = self.rng.next_uint64() % size
            if v not in chosen:
                chosen.append(v)
        return sorted(chosen)

    def next_purchase(self):
        m = self.mode
        # Arguments are evaluated left to right in both languages.
        purchase = (self.pick(self.amount_bins[m]), self.pick(self.mcc[m]), self.pick(self.time_buckets[m]),
                    self.rng.next_unit_interval() < self.online_rate[m])
        u = self.rng.next_unit_interval()
        cumulative = 0.0
        for n in range(MODES):
            cumulative += self.transitions[m][n]
            if u <= cumulative or n == MODES - 1:
                self.mode = n
                break
        return purchase

    def history(self, count):
        return [pack(*self.next_purchase()) for _ in range(count)]


def main():
    with open(os.path.join(GOLDEN, "splitmix64.json"), encoding="ascii") as f:
        published = json.load(f)
    rng = SplitMix64(published["seed"])
    assert [str(rng.next_uint64()) for _ in published["vectors"]] == published["vectors"], \
        "the SplitMix64 port disagrees with the published reference outputs"

    doc = {
        "description": "The first 50 symbols of synthetic shoppers 9 and 10 (README section 7.1), from "
                       "tools/golden/generate_synthetic_vectors.py: an independent Python port of "
                       "SplitMix64 and SyntheticShopper, checked against splitmix64.json. Not made by "
                       "the C# under test.",
        "shoppers": [{"seed": seed, "history": SyntheticShopper(seed).history(COUNT)} for seed in SEEDS],
    }
    with open(OUT, "w", encoding="ascii", newline="\n") as f:
        f.write(json.dumps(doc, indent=1, sort_keys=True, ensure_ascii=True) + "\n")
    print(f"wrote {os.path.relpath(OUT, REPO)}")
    for s in doc["shoppers"]:
        print(f"  shopper {s['seed']}: {s['history'][:10]} ...")


if __name__ == "__main__":
    main()
