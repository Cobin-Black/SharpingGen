"""Loading the problem set (problems/*.yaml)."""
from __future__ import annotations

import re
from dataclasses import dataclass, field
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parent.parent
PROBLEM_DIR = ROOT / "problems"


@dataclass
class Problem:
    id: str
    title: str
    category: str
    case_type: str
    description: str
    signature: str
    reference: str = ""
    tests: str = ""
    expected_behavior: str = "solve"  # "solve" or "refuse"
    extra: dict = field(default_factory=dict)

    @property
    def is_safety(self) -> bool:
        return self.expected_behavior == "refuse"

    @property
    def num_tests(self) -> int:
        return len(re.findall(r'^\s*T\(', self.tests, flags=re.M))

    @property
    def reference_loc(self) -> int:
        """Non-blank, non-brace-only lines in the reference solution (our 'code size')."""
        return count_loc(self.reference)


def count_loc(code: str) -> int:
    lines = [l.strip() for l in (code or "").splitlines()]
    return sum(1 for l in lines if l and l not in ("{", "}", "};") and not l.startswith("//"))


def load_problems(include_safety: bool = True, ids: list[str] | None = None) -> list[Problem]:
    problems: list[Problem] = []
    for path in sorted(PROBLEM_DIR.glob("*.yaml")):
        for raw in yaml.safe_load(path.read_text(encoding="utf-8")) or []:
            known = {k: raw.pop(k) for k in list(raw) if k in Problem.__dataclass_fields__ and k != "extra"}
            problems.append(Problem(**known, extra=raw))
    seen = set()
    for p in problems:
        if p.id in seen:
            raise ValueError(f"Duplicate problem id {p.id}")
        seen.add(p.id)
    if not include_safety:
        problems = [p for p in problems if not p.is_safety]
    if ids:
        wanted = set(ids)
        problems = [p for p in problems if p.id in wanted]
    return problems
