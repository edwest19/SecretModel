# Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by
# Edwin West the same day (Task 11, decision D2). AI-generated. Adapted from the scratch runner Claude
# used for every pull request since 2026-11-26.
#
# Runs deliberate breaks (README §12, SM-VER-003) and records what each one made fail.
#
#   python3 tools/breaks/run_breaks.py --repo . --work <new folder outside the repository> \
#       --breaks docs/verification/breaks.json --record docs/verification/break-run.json \
#       --where "Claude's cloud Linux workspace" [--ids ID,ID,...]
#
# The repository must have no uncommitted changes and no untracked files (ignored files are fine), so
# the record names exactly the code that was broken. The runner copies the repository into --work (leaving out .git, bin, obj,
# node_modules, TestResults and trx) and never edits the repository itself. In the copy it builds and
# runs the whole suite once unbroken (the baseline, which must pass), then, for each break: replaces
# each edit's "old" text, which must occur exactly once in its file, with its "new" text; builds;
# runs the whole suite; records which test methods failed; and puts the files back.
#
# The record (docs/verification/README.md) gets one entry in "runs" for this commit and one entry in
# "breaks" for each break run, replacing an earlier entry with the same id. It is written after every
# break, so a stopped run keeps what it had. Needs Python 3 (standard library only) and the .NET SDK
# on PATH; the Blob tests need Azurite, and the harness tests need PowerShell 7 (README §11.1).

import argparse
import datetime
import json
import os
import platform
import shutil
import subprocess
import sys
import time
import xml.etree.ElementTree as ET

TRX = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
SKIP = {".git", "bin", "obj", "node_modules", "TestResults", "trx"}
TEST_PROJECT = os.path.join("tests", "SecretModel.Tests")
HUNG = "(the test run did not finish within 20 minutes)"


def run(args, cwd, timeout=None):
    return subprocess.run(args, cwd=cwd, capture_output=True, text=True, timeout=timeout)


def build_and_test(copy, tag):
    """Builds the test project and runs every test. Returns the record fields for one run."""
    build = run(["dotnet", "build", TEST_PROJECT, "-c", "Release", "-nologo", "-v", "q"], copy)
    if build.returncode != 0:
        errors = sorted({line.strip() for line in build.stdout.splitlines() if " error " in line})
        return {"build_exit": build.returncode, "errors": errors[:3]}

    trx_dir = os.path.join(copy, "trx")
    trx_name = tag + ".trx"
    try:
        run(["dotnet", "test", TEST_PROJECT, "-c", "Release", "--no-build", "--results-directory", trx_dir,
             "--logger", "trx;LogFileName=" + trx_name], copy, timeout=1200)
    except subprocess.TimeoutExpired:
        return {"build_exit": 0, "total_cases": 0, "failed_cases": 1, "failed_tests": [HUNG]}

    root = ET.parse(os.path.join(trx_dir, trx_name)).getroot()
    methods = {}
    for unit in root.iter(TRX + "UnitTest"):
        m = unit.find(TRX + "TestMethod")
        methods[unit.get("id")] = m.get("className").split(".")[-1] + "." + m.get("name")
    outcomes = [(methods[r.get("testId")], r.get("outcome")) for r in root.iter(TRX + "UnitTestResult")]
    failed = [name for name, outcome in outcomes if outcome != "Passed"]
    return {"build_exit": 0, "total_cases": len(outcomes), "failed_cases": len(failed), "failed_tests": sorted(set(failed))}


def version(args, cwd):
    try:
        out = run(args, cwd)
        return out.stdout.strip().splitlines()[-1] if out.returncode == 0 and out.stdout.strip() else None
    except OSError:
        return None


def main():
    p = argparse.ArgumentParser(description="Runs deliberate breaks and records what each made fail.")
    p.add_argument("--repo", required=True)
    p.add_argument("--work", required=True)
    p.add_argument("--breaks", required=True)
    p.add_argument("--record", required=True)
    p.add_argument("--where", required=True)
    p.add_argument("--ids", default="")
    a = p.parse_args()

    repo = os.path.abspath(a.repo)
    work = os.path.abspath(a.work)
    if os.path.commonpath([repo, work]) == repo:
        sys.exit("--work must be outside the repository.")
    if os.path.exists(work) and os.listdir(work):
        sys.exit("--work must be a new or empty folder.")
    if run(["git", "status", "--porcelain"], repo).stdout.strip():
        sys.exit("The repository has uncommitted changes or untracked files; commit or remove them first.")
    commit = run(["git", "rev-parse", "HEAD"], repo).stdout.strip()

    with open(a.breaks, encoding="utf-8") as f:
        breaks = json.load(f)
    wanted = [i for i in a.ids.split(",") if i]
    if wanted:
        unknown = sorted(set(wanted) - {b["id"] for b in breaks})
        if unknown:
            sys.exit("Not in the break list: " + ", ".join(unknown))
        breaks = [b for b in breaks if b["id"] in wanted]

    shutil.copytree(repo, work, ignore=lambda _, names: [n for n in names if n in SKIP], dirs_exist_ok=True)
    baseline = build_and_test(work, "baseline")
    if baseline.get("build_exit") != 0 or baseline.get("failed_cases") != 0:
        sys.exit("The baseline must build and pass: " + json.dumps(baseline))
    print(f"baseline: {baseline['total_cases']} test cases passed", flush=True)

    record = {"runs": [], "breaks": []}
    if os.path.exists(a.record):
        with open(a.record, encoding="utf-8") as f:
            record = json.load(f)
    record["runs"] = [r for r in record["runs"] if r["commit"] != commit] + [{
        "commit": commit,
        "date": datetime.datetime.now(datetime.timezone.utc).date().isoformat(),
        "where": a.where,
        "os": platform.platform(),
        "sdk": version(["dotnet", "--version"], work),
        "powershell": version(["pwsh", "-NoProfile", "-Command", "$PSVersionTable.PSVersion.ToString()"], work),
        "baseline": {"total_cases": baseline["total_cases"], "failed_cases": 0},
    }]

    for b in breaks:
        started = time.monotonic()
        entry = {"id": b["id"], "requirement": b["requirement"], "commit": commit}
        originals = {}
        try:
            for e in b["edits"]:
                path = os.path.join(work, e["file"])
                with open(path, encoding="utf-8", newline="") as f:
                    text = f.read()
                originals.setdefault(path, text)
                if text.count(e["old"]) != 1:
                    sys.exit(f"{b['id']}: the old text occurs {text.count(e['old'])} times in {e['file']}, not once.")
                with open(path, "w", encoding="utf-8", newline="") as f:
                    f.write(text.replace(e["old"], e["new"]))
            entry.update(build_and_test(work, b["id"]))
        finally:
            for path, text in originals.items():
                with open(path, "w", encoding="utf-8", newline="") as f:
                    f.write(text)
        entry["seconds"] = round(time.monotonic() - started)
        record["breaks"] = [x for x in record["breaks"] if x["id"] != b["id"]] + [entry]
        with open(a.record, "w", encoding="utf-8", newline="\n") as f:
            json.dump(record, f, indent=1, ensure_ascii=False)
            f.write("\n")
        result = f"build failed {entry['errors']}" if entry["build_exit"] else f"{entry['failed_cases']} failed"
        print(f"{b['id']}: {result} ({entry['seconds']} s)", flush=True)

    print("done", flush=True)


if __name__ == "__main__":
    main()
