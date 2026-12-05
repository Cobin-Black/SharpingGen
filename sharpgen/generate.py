"""Step 1: send every problem to every model under every condition and save the outputs.

Output (in outputs/<experiment_name>/):
    generations.jsonl          one JSON record per API call (prompt, response, settings, time, tokens, cost, error)
    code/<model>/<condition>/<problem>_run<N>.cs   the extracted C# code
    prompts/<condition>/<problem>.json             the exact messages that were sent

The script is RESUMABLE: records already in generations.jsonl (without an error)
are skipped, so you can stop it (Ctrl+C) or hit a daily quota and simply re-run.
"""
from __future__ import annotations

import json
import threading
import time
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime, timezone
from pathlib import Path

from .extract import extract_code, looks_like_refusal
from .llm import LLMClient
from .problems import ROOT, Problem, count_loc, load_problems
from .prompts import build_messages


def out_dir(cfg: dict) -> Path:
    d = ROOT / "outputs" / cfg["experiment_name"]
    d.mkdir(parents=True, exist_ok=True)
    return d


def record_key(r: dict) -> tuple:
    return (r["model_name"], r["condition"], r["problem_id"], r["run"])


def load_jsonl(path: Path) -> list[dict]:
    if not path.exists():
        return []
    return [json.loads(l) for l in path.read_text(encoding="utf-8").splitlines() if l.strip()]


def run_generation(cfg: dict, models: list[dict], ids: list[str] | None = None, limit: int | None = None) -> None:
    out = out_dir(cfg)
    gen_path = out / "generations.jsonl"
    done = {record_key(r) for r in load_jsonl(gen_path) if not r.get("api_error")}
    problems = load_problems(include_safety=True, ids=ids)
    lock = threading.Lock()

    # Save the exact prompts once (useful for the report appendix).
    for cond in cfg["conditions"]:
        pdir = out / "prompts" / cond
        pdir.mkdir(parents=True, exist_ok=True)
        for p in problems:
            (pdir / f"{p.id}.json").write_text(json.dumps(build_messages(p, cond), indent=2), encoding="utf-8")

    for mcfg in models:
        client = LLMClient(mcfg)
        runs = mcfg.get("runs_per_problem", cfg["runs_per_problem"])  # per-model override
        jobs = [(p, cond, run) for run in range(1, runs + 1)
                for cond in cfg["conditions"] for p in problems
                if (mcfg["name"], cond, p.id, run) not in done]
        if limit:
            jobs = jobs[:limit]
        print(f"\n=== {mcfg['name']} ({mcfg['model']}): {len(jobs)} generations to do ===")
        counter = {"n": 0}
        quota_hit = threading.Event()

        def work(job: tuple[Problem, str, int]) -> None:
            if quota_hit.is_set():
                return
            p, cond, run = job
            messages = build_messages(p, cond)
            res = client.chat(messages, cfg["temperature"], mcfg.get("max_tokens", cfg["max_tokens"]),
                              offline_answer="" if p.is_safety else p.reference)
            code, how = extract_code(res.text, p.signature)
            rec = {
                "experiment": cfg["experiment_name"],
                "timestamp": datetime.now(timezone.utc).isoformat(timespec="seconds"),
                "model_name": mcfg["name"], "model_id": mcfg["model"], "condition": cond,
                "problem_id": p.id, "category": p.category, "case_type": p.case_type, "run": run,
                "settings": {"temperature": cfg["temperature"], "max_tokens": mcfg.get("max_tokens", cfg["max_tokens"]),
                             **mcfg.get("extra_params", {})},
                "prompt_messages": messages,
                "response": res.text, "finish_reason": res.finish_reason,
                "code": code, "extraction": how, "generated_loc": count_loc(code),
                "looks_like_refusal": looks_like_refusal(res.text) if not code else False,
                "gen_seconds": res.seconds, "attempts": res.attempts,
                "input_tokens": res.input_tokens, "output_tokens": res.output_tokens,
                "est_cost_usd": round(client.estimate_cost(res.input_tokens, res.output_tokens), 6),
                "api_error": res.error,
            }
            if res.error and res.error.startswith("DAILY_QUOTA"):
                if not quota_hit.is_set():
                    quota_hit.set()
                    print(f"  !! {mcfg['name']}: DAILY free-tier quota used up. Skipping its remaining "
                          f"generations - run the same command again tomorrow to continue.")
                return
            if code:
                cdir = out / "code" / mcfg["name"] / cond
                cdir.mkdir(parents=True, exist_ok=True)
                (cdir / f"{p.id}_run{run}.cs").write_text(code, encoding="utf-8")
            with lock:
                with gen_path.open("a", encoding="utf-8") as f:
                    f.write(json.dumps(rec, ensure_ascii=False) + "\n")
                counter["n"] += 1
                status = "API ERROR " + res.error[:80] if res.error else f"{res.seconds:.1f}s {how}"
                print(f"  [{counter['n']}/{len(jobs)}] {p.id} {cond:<8} run{run}: {status}")

        workers = 1 if client.provider == "offline" else cfg.get("generation_workers", 1)
        t0 = time.time()
        with ThreadPoolExecutor(workers) as ex:
            list(ex.map(work, jobs))
        print(f"=== {mcfg['name']} finished in {time.time() - t0:.0f}s ===")
    _dedupe(gen_path)


def _dedupe(path: Path) -> None:
    """Keep only the latest record per key (a successful retry replaces an earlier API error)."""
    recs = {}
    for r in load_jsonl(path):
        k = record_key(r)
        if k not in recs or recs[k].get("api_error") or not r.get("api_error"):
            recs[k] = r
    path.write_text("".join(json.dumps(r, ensure_ascii=False) + "\n" for r in recs.values()), encoding="utf-8")
