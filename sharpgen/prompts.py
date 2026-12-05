"""Build the chat messages for each experimental condition.

The ONLY thing that differs between the two conditions is the prompt:

* baseline - one short user message: the task description + the signature.
             No system prompt, no examples, no rules.
* improved - (a) a system prompt with explicit output constraints and
             error-handling / edge-case rules, (b) two few-shot examples
             (not in the test set), and (c) a structured Task / Required API layout.

Model, temperature, max_tokens and the problem text are identical for both.
"""
from __future__ import annotations

from functools import lru_cache
from pathlib import Path

import yaml

from .problems import ROOT, Problem

PROMPT_DIR = ROOT / "prompts"
CONDITIONS = ("baseline", "improved")


@lru_cache
def _read(name: str) -> str:
    return (PROMPT_DIR / name).read_text(encoding="utf-8")


@lru_cache
def fewshot_examples() -> list[dict]:
    return yaml.safe_load(_read("fewshot_examples.yaml"))


def _fill(template: str, description: str, signature: str) -> str:
    return template.replace("{description}", description.strip()).replace("{signature}", signature.strip())


def build_messages(problem: Problem, condition: str) -> list[dict]:
    if condition == "baseline":
        return [{"role": "user", "content": _fill(_read("baseline_user.txt"), problem.description, problem.signature)}]

    if condition == "improved":
        user_t = _read("improved_user.txt")
        messages = [{"role": "system", "content": _read("improved_system.txt").strip()}]
        for ex in fewshot_examples():
            messages.append({"role": "user", "content": _fill(user_t, ex["description"], ex["signature"])})
            messages.append({"role": "assistant", "content": ex["answer"].strip()})
        messages.append({"role": "user", "content": _fill(user_t, problem.description, problem.signature)})
        return messages

    raise ValueError(f"Unknown condition {condition!r}; expected one of {CONDITIONS}")
