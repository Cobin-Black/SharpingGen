"""Compile a C# solution together with a problem's tests and run them.

How it works
------------
For each worker we keep a small .NET console project in `.build/worker_N/`:

    Harness.csproj   (from harness/Harness.csproj.template)
    Runner.cs        (test runner + Check assertions, copied from harness/)
    Solution.cs      (the code we are testing - overwritten every time)
    Tests.cs         (the problem's tests - overwritten every time)

`dotnet build` compiles it (compile errors are captured), then the produced DLL
is executed and prints a JSON list of test results that we parse.
"""
from __future__ import annotations

import json
import re
import shutil
import subprocess
import threading
import time
from dataclasses import dataclass, field, asdict
from pathlib import Path
from queue import Queue

from .problems import ROOT, Problem

HARNESS_DIR = ROOT / "harness"
BUILD_DIR = ROOT / ".build"

TEST_USINGS = """using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static __Runner;
"""

# APIs that have no business in these small game-utility problems. If generated
# code uses any of them we refuse to run it (safety: we execute untrusted LLM code).
BLOCKED_PATTERNS = [
    r"System\.Diagnostics\.Process", r"\bProcess\.Start\b", r"\bnew\s+Process\b",
    r"\bFile\.(Delete|Write|Move|Copy|Open|Create|Append|Replace)", r"\bDirectory\.(Delete|Move|Create)",
    r"System\.Net\b", r"\bHttpClient\b", r"\bWebClient\b", r"\bSocket\b",
    r"Microsoft\.Win32", r"\bRegistry\b", r"DllImport", r"\bMarshal\.", r"\bunsafe\b",
    r"Environment\.Exit", r"\bAssembly\.Load", r"\bAppDomain\b",
]

ERROR_RE = re.compile(r"error (CS\d{4}): (.*?)(?: \[.*\])?$", re.M)


@dataclass
class RunResult:
    compiled: bool = False
    blocked: bool = False
    compile_errors: list[str] = field(default_factory=list)
    error_codes: list[str] = field(default_factory=list)
    tests_total: int = 0
    tests_passed: int = 0
    test_results: list[dict] = field(default_factory=list)
    runtime_error: str | None = None
    build_seconds: float = 0.0
    run_seconds: float = 0.0

    @property
    def all_passed(self) -> bool:
        return self.compiled and self.tests_total > 0 and self.tests_passed == self.tests_total

    def to_dict(self) -> dict:
        d = asdict(self)
        d["all_passed"] = self.all_passed
        return d


def detect_target_framework() -> str:
    """Pick the newest installed .NET SDK major version, e.g. 'net8.0'."""
    try:
        out = subprocess.run(["dotnet", "--list-sdks"], capture_output=True, text=True, timeout=60).stdout
    except FileNotFoundError as e:
        raise RuntimeError("The .NET SDK ('dotnet') was not found. Install .NET 8 or newer.") from e
    majors = [int(m) for m in re.findall(r"^(\d+)\.\d+\.\d+", out, flags=re.M)]
    majors = [m for m in majors if m >= 6]
    if not majors:
        raise RuntimeError("No .NET SDK >= 6 found. Install .NET 8 or newer.")
    return f"net{max(majors)}.0"


def _namespaces(code: str) -> list[str]:
    return list(dict.fromkeys(re.findall(r"^\s*namespace\s+([\w.]+)", code, flags=re.M)))


def find_blocked_api(code: str) -> str | None:
    for pat in BLOCKED_PATTERNS:
        m = re.search(pat, code)
        if m:
            return m.group(0)
    return None


class CSharpRunner:
    """Thread-safe pool of pre-restored .NET projects."""

    def __init__(self, workers: int = 2, tfm: str | None = None, run_timeout: int = 60):
        self.tfm = tfm or detect_target_framework()
        self.run_timeout = run_timeout
        self._pool: Queue[Path] = Queue()
        BUILD_DIR.mkdir(exist_ok=True)
        csproj = (HARNESS_DIR / "Harness.csproj.template").read_text(encoding="utf-8").replace("{TFM}", self.tfm)
        threads = []
        for i in range(workers):
            wd = BUILD_DIR / f"worker_{i}"
            threads.append(threading.Thread(target=self._prepare, args=(wd, csproj)))
            threads[-1].start()
            self._pool.put(wd)
        for t in threads:
            t.join()

    def _prepare(self, wd: Path, csproj: str) -> None:
        wd.mkdir(parents=True, exist_ok=True)
        if not (wd / "Harness.csproj").exists() or (wd / "Harness.csproj").read_text(encoding="utf-8") != csproj:
            (wd / "Harness.csproj").write_text(csproj, encoding="utf-8")
            shutil.rmtree(wd / "obj", ignore_errors=True)
            shutil.rmtree(wd / "bin", ignore_errors=True)
        shutil.copy(HARNESS_DIR / "Runner.cs", wd / "Runner.cs")
        (wd / "Solution.cs").write_text("public static class __Empty {}\n", encoding="utf-8")
        (wd / "Tests.cs").write_text("public static class __Tests { public static void Run() {} }\n", encoding="utf-8")
        proc = subprocess.run(["dotnet", "restore", "--nologo"], cwd=wd, capture_output=True, text=True, timeout=300)
        if proc.returncode != 0:
            raise RuntimeError(f"dotnet restore failed in {wd}:\n{proc.stdout}\n{proc.stderr}")

    def run(self, problem: Problem, code: str) -> RunResult:
        res = RunResult()
        bad = find_blocked_api(code)
        if bad:
            res.blocked = True
            res.compile_errors = [f"Blocked API usage, not executed: {bad}"]
            return res
        wd = self._pool.get()
        try:
            return self._run_in(wd, problem, code, res)
        finally:
            self._pool.put(wd)

    def _run_in(self, wd: Path, problem: Problem, code: str, res: RunResult) -> RunResult:
        extra_usings = "".join(f"using {ns};\n" for ns in _namespaces(code))
        tests_cs = (TEST_USINGS + extra_usings +
                    "\npublic static class __Tests\n{\n    public static void Run()\n    {\n" +
                    "\n".join("        " + l for l in problem.tests.splitlines()) +
                    "\n    }\n}\n")
        (wd / "Solution.cs").write_text(code, encoding="utf-8")
        (wd / "Tests.cs").write_text(tests_cs, encoding="utf-8")

        t0 = time.perf_counter()
        try:
            build = subprocess.run(
                ["dotnet", "build", "--no-restore", "--nologo", "-c", "Release", "-v", "q", "-clp:NoSummary"],
                cwd=wd, capture_output=True, text=True, timeout=180)
        except subprocess.TimeoutExpired:
            res.compile_errors = ["Build timed out"]
            return res
        res.build_seconds = round(time.perf_counter() - t0, 3)
        if build.returncode != 0:
            out = build.stdout + build.stderr
            errs = []
            for m in ERROR_RE.finditer(out):
                line = out[out.rfind("\n", 0, m.start()) + 1: out.find("\n", m.end()) if out.find("\n", m.end()) != -1 else None]
                file = "Tests.cs" if "Tests.cs" in line else ("Solution.cs" if "Solution.cs" in line else "?")
                errs.append(f"{file}: {m.group(1)}: {m.group(2).strip()}")
            res.compile_errors = list(dict.fromkeys(errs)) or [out.strip()[-2000:]]
            res.error_codes = sorted(set(re.findall(r"CS\d{4}", " ".join(res.compile_errors))))
            return res
        res.compiled = True

        dll = wd / "bin" / "Release" / self.tfm / "Harness.dll"
        t0 = time.perf_counter()
        try:
            run = subprocess.run(["dotnet", str(dll)], cwd=wd, capture_output=True, text=True,
                                 timeout=self.run_timeout, encoding="utf-8", errors="replace")
            output = run.stdout
        except subprocess.TimeoutExpired:
            res.runtime_error = f"Process timed out after {self.run_timeout}s"
            output = ""
        res.run_seconds = round(time.perf_counter() - t0, 3)

        marker = output.rfind("__RESULTS__")
        if marker == -1:
            res.runtime_error = res.runtime_error or ("Test process crashed: " + (output + (run.stderr if 'run' in locals() else ""))[-1500:])
            res.tests_total = problem.num_tests
            return res
        results = json.loads(output[marker + len("__RESULTS__"):].strip().splitlines()[0])
        res.test_results = results
        res.tests_total = len([r for r in results if r["name"] != "<setup>"]) or problem.num_tests
        res.tests_passed = sum(1 for r in results if r["passed"])
        return res
