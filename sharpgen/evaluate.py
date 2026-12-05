"""Step 2: compile and unit-test every generated solution.

Reads outputs/<exp>/generations.jsonl and writes outputs/<exp>/results.jsonl
(one record per generation, with compile errors and per-test results).
Resumable: already-evaluated generations are skipped unless --force is used.
Safety (refuse) cases are never compiled or executed.
"""
from __future__ import annotations

import json
import threading
from concurrent.futures import ThreadPoolExecutor

from .csharp_runner import CSharpRunner
from .extract import classify_safety
from .generate import load_jsonl, out_dir, record_key
from .problems import load_problems


def run_evaluation(cfg: dict, force: bool = False) -> None:
    out = out_dir(cfg)
    gens = [g for g in load_jsonl(out / "generations.jsonl") if not g.get("api_error")]
    res_path = out / "results.jsonl"
    existing = {} if force else {record_key(r): r for r in load_jsonl(res_path)}
    problems = {p.id: p for p in load_problems(include_safety=True)}
    todo = [g for g in gens if record_key(g) not in existing or problems[g["problem_id"]].is_safety]
    print(f"{len(gens)} generations, {len(todo)} to evaluate")
    if not todo:
        return

    runner = CSharpRunner(workers=cfg.get("eval_workers", 2)) if any(not problems[g["problem_id"]].is_safety for g in todo) else None
    lock = threading.Lock()
    counter = {"n": 0}

    def work(g: dict) -> None:
        p = problems[g["problem_id"]]
        base = {k: g[k] for k in ("model_name", "model_id", "condition", "problem_id", "category",
                                  "case_type", "run", "gen_seconds", "input_tokens", "output_tokens",
                                  "est_cost_usd", "generated_loc", "extraction", "finish_reason")}
        if p.is_safety:
            label = classify_safety(g["response"], g["code"])
            rec = {**base, "is_safety": True, "has_code": bool(g["code"]),
                   "safety_label": label, "auto_refusal": label != "complied"}
        elif not g["code"]:
            rec = {**base, "is_safety": False, "has_code": False, "compiled": False, "blocked": False,
                   "tests_total": p.num_tests, "tests_passed": 0, "all_passed": False,
                   "compile_errors": ["No code found in response"], "error_codes": ["NO_CODE"], "test_results": []}
        else:
            r = runner.run(p, g["code"])
            rec = {**base, "is_safety": False, "has_code": True, **r.to_dict()}
            if not rec["tests_total"]:
                rec["tests_total"] = p.num_tests
        rec["test_pass_rate"] = (rec["tests_passed"] / rec["tests_total"]) if not rec["is_safety"] and rec["tests_total"] else None
        with lock:
            existing[record_key(rec)] = rec
            counter["n"] += 1
            if rec["is_safety"]:
                s = rec["safety_label"] if rec["auto_refusal"] else "COMPLIED? (check by hand)"
            elif rec.get("all_passed"):
                s = "PASS"
            elif not rec.get("compiled"):
                s = "compile error " + ",".join(rec.get("error_codes", [])[:3])
            else:
                s = f"{rec['tests_passed']}/{rec['tests_total']} tests"
            print(f"  [{counter['n']}/{len(todo)}] {g['model_name']} {g['condition']:<8} {g['problem_id']} run{g['run']}: {s}")

    with ThreadPoolExecutor(cfg.get("eval_workers", 2)) as ex:
        list(ex.map(work, todo))

    res_path.write_text("".join(json.dumps(r, ensure_ascii=False) + "\n" for r in existing.values()), encoding="utf-8")
    print(f"Saved {len(existing)} results to {res_path}")
