"""Sanity-check the problem set.

1. Every reference solution must compile and pass 100% of its tests.
2. Every problem must have at least 5 tests (project requirement).
3. A do-nothing stub must FAIL at least one test (proves the tests actually test something).
"""
from __future__ import annotations

import re
from concurrent.futures import ThreadPoolExecutor

from .csharp_runner import CSharpRunner
from .problems import load_problems


def make_stub(reference: str) -> str:
    """Replace every method body in the reference with `throw new NotImplementedException();`."""
    out, i = [], 0
    pattern = re.compile(r"(public|private|internal)[^;{}=]*\([^;{}]*\)\s*(where[^{]*)?\{")
    while True:
        m = pattern.search(reference, i)
        if not m:
            out.append(reference[i:])
            break
        if re.search(r"\b(class|struct|record)\b", m.group(0)):
            out.append(reference[i:m.end()])
            i = m.end()
            continue
        depth, j = 1, m.end()
        while depth and j < len(reference):
            depth += {"{": 1, "}": -1}.get(reference[j], 0)
            j += 1
        out.append(reference[i:m.end()] + " throw new NotImplementedException(); }")
        i = j
    return "".join(out)


def main(workers: int = 4, ids: list[str] | None = None) -> bool:
    problems = load_problems(include_safety=False, ids=ids)
    runner = CSharpRunner(workers=workers)
    print(f"Verifying {len(problems)} problems with .NET target {runner.tfm} ...")

    def check(p):
        ref = runner.run(p, p.reference)
        stub = runner.run(p, make_stub(p.reference))
        return p, ref, stub

    ok = True
    with ThreadPoolExecutor(workers) as ex:
        for p, ref, stub in ex.map(check, problems):
            issues = []
            if not ref.all_passed:
                issues.append(f"reference {ref.tests_passed}/{ref.tests_total}")
                issues += ref.compile_errors[:3]
                issues += [f"  FAIL {r['name']}: {r['error']}" for r in ref.test_results if not r["passed"]]
            if p.num_tests < 5:
                issues.append(f"only {p.num_tests} tests (need >= 5)")
            if stub.all_passed:
                issues.append("a do-nothing stub passes every test")
            status = "OK " if not issues else "ERR"
            print(f"[{status}] {p.id} {p.title:<45} tests={p.num_tests} ref_loc={p.reference_loc} "
                  f"stub_passed={stub.tests_passed}/{stub.tests_total}")
            for i in issues:
                print("      ", i)
            ok &= not issues
    print("ALL PROBLEMS VERIFIED" if ok else "SOME PROBLEMS HAVE ISSUES")
    return ok
