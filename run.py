"""SharpingGen command-line entry point.

    python run.py verify                 check all 50 problems' reference solutions + tests
    python run.py models                 list model ids your API keys can use
    python run.py generate               call the LLMs (resumable)
    python run.py evaluate               compile + test every generated solution
    python run.py report                 tables, statistics, charts, examples, rating sheets
    python run.py all                    generate + evaluate + report
    python run.py dryrun                 whole pipeline with NO API key (offline reference "model")

Options: --models gemini-flash groq-qwen  only these models
         --problems P01 P02                  only these problems
         --limit 10                          at most N new generations per model (good for a first test)
         --config other.yaml                 a different config file
"""
from __future__ import annotations

import argparse
import copy
import sys

import yaml
from dotenv import load_dotenv

from sharpgen.problems import ROOT


def load_config(path: str) -> dict:
    with open(ROOT / path, encoding="utf-8") as f:
        return yaml.safe_load(f)


def main() -> int:
    load_dotenv(ROOT / ".env")
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("command", choices=["verify", "models", "generate", "evaluate", "report", "all", "dryrun"])
    ap.add_argument("--config", default="config.yaml")
    ap.add_argument("--models", nargs="*", help="model names from config.yaml")
    ap.add_argument("--problems", nargs="*", help="problem ids, e.g. P01 P02 S01")
    ap.add_argument("--limit", type=int, help="max new generations per model")
    ap.add_argument("--force", action="store_true", help="re-evaluate everything")
    args = ap.parse_args()
    cfg = load_config(args.config)

    models = cfg["models"]
    if args.models:
        models = [m for m in models if m["name"] in args.models]
        if not models:
            sys.exit(f"No model named {args.models} in {args.config}")

    if args.command == "verify":
        from sharpgen import verify
        return 0 if verify.main(workers=cfg.get("eval_workers", 2), ids=args.problems) else 1

    if args.command == "models":
        from sharpgen.llm import LLMClient
        for m in models:
            try:
                ids = sorted(x.id for x in LLMClient(m).client.models.list())
                print(f"\n{m['name']} ({m['base_url']}): {len(ids)} models. Configured: {m['model']} "
                      f"-> {'AVAILABLE' if any(m['model'] in i for i in ids) else 'NOT FOUND, update config.yaml'}")
                for i in ids:
                    if any(k in i.lower() for k in ("flash", "coder", "qwen", "gemini")):
                        print("   ", i)
            except Exception as e:  # noqa: BLE001 - just report it
                print(f"\n{m['name']}: could not list models: {e}")
        return 0

    if args.command == "dryrun":
        cfg = copy.deepcopy(cfg)
        cfg.update(experiment_name="dryrun", runs_per_problem=1)
        models = [cfg["offline_model"]]

    from sharpgen.evaluate import run_evaluation
    from sharpgen.generate import run_generation
    from sharpgen.report import run_report

    if args.command in ("generate", "all", "dryrun"):
        run_generation(cfg, models, ids=args.problems, limit=args.limit)
    if args.command in ("evaluate", "all", "dryrun"):
        run_evaluation(cfg, force=args.force)
    if args.command in ("report", "all", "dryrun"):
        run_report(cfg)
    return 0


if __name__ == "__main__":
    sys.exit(main())
