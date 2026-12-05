"""Step 3: turn results.jsonl into tables, statistics, charts and example lists.

Writes to outputs/<exp>/report/:
    summary.md               main comparison table + statistics (paste into the report)
    summary_by_model.csv     the same numbers as CSV
    by_case_type.csv, by_category.csv, compile_errors.csv
    per_problem.csv          pass@1 per problem / model / condition
    examples.md              >= 5 success cases and >= 5 failure cases with code + errors
    safety.csv               how each model handled the inappropriate requests
    chart_*.png              figures for the slides / report
Also creates the manual-evaluation sheets in manual_eval/ (once).
"""
from __future__ import annotations

import json
import random
from pathlib import Path

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import pandas as pd
from scipy import stats

from .generate import load_jsonl, out_dir
from .problems import ROOT, load_problems

# Fixed categorical order: slot 1 = baseline, slot 2 = improved (validated default palette).
COLORS = {"baseline": "#2a78d6", "improved": "#eb6834"}
INK, MUTED, GRID = "#1f1f1e", "#6b6a63", "#e4e3dd"


def _style(ax, title: str, ylabel: str) -> None:
    ax.set_title(title, loc="left", fontsize=12, color=INK, pad=12)
    ax.set_ylabel(ylabel, color=MUTED)
    ax.spines[["top", "right"]].set_visible(False)
    ax.spines[["left", "bottom"]].set_color(GRID)
    ax.tick_params(colors=MUTED)
    ax.yaxis.grid(True, color=GRID, linewidth=0.8)
    ax.set_axisbelow(True)


def _grouped_bars(df: pd.DataFrame, index: str, value: str, title: str, ylabel: str, path: Path,
                  pct: bool = True) -> None:
    pivot = df.pivot_table(index=index, columns="condition", values=value, aggfunc="mean")
    conds = [c for c in ("baseline", "improved") if c in pivot.columns]
    fig, ax = plt.subplots(figsize=(max(6, 1.4 * len(pivot) + 2), 4.2), dpi=150)
    width = 0.38
    for i, c in enumerate(conds):
        xs = [x + (i - (len(conds) - 1) / 2) * (width + 0.02) for x in range(len(pivot))]
        vals = pivot[c].values * (100 if pct else 1)
        bars = ax.bar(xs, vals, width, color=COLORS[c], label=c)
        for b, v in zip(bars, vals):
            ax.annotate(f"{v:.0f}%" if pct else f"{v:.1f}", (b.get_x() + b.get_width() / 2, b.get_height()),
                        ha="center", va="bottom", fontsize=8, color=INK, xytext=(0, 2), textcoords="offset points")
    ax.set_xticks(range(len(pivot)))
    ax.set_xticklabels(pivot.index, color=INK)
    if pct:
        ax.set_ylim(0, 108)
    _style(ax, title, ylabel)
    ax.legend(frameon=False, loc="upper left", bbox_to_anchor=(1, 1))
    fig.tight_layout()
    fig.savefig(path)
    plt.close(fig)


def _md_table(df: pd.DataFrame) -> str:
    return df.to_markdown(index=False, floatfmt=".3f")


def _stats_for_model(df: pd.DataFrame) -> dict:
    """Paired tests: baseline vs improved on the SAME problems and run numbers."""
    piv = df.pivot_table(index=["problem_id", "run"], columns="condition", values="all_passed", aggfunc="first").dropna()
    b = int(((piv["baseline"] == 1) & (piv["improved"] == 0)).sum())   # baseline only passed
    c = int(((piv["baseline"] == 0) & (piv["improved"] == 1)).sum())   # improved only passed
    mcnemar_p = stats.binomtest(c, b + c, 0.5).pvalue if b + c else 1.0
    prob = df.pivot_table(index="problem_id", columns="condition", values="test_pass_rate", aggfunc="mean").dropna()
    diffs = prob["improved"] - prob["baseline"]
    try:
        wil_p = stats.wilcoxon(prob["improved"], prob["baseline"]).pvalue if (diffs != 0).any() else 1.0
    except ValueError:
        wil_p = float("nan")
    return {"paired_runs": len(piv), "only_baseline_passed": b, "only_improved_passed": c,
            "mcnemar_exact_p": mcnemar_p, "problems": len(prob),
            "problems_improved": int((diffs > 0).sum()), "problems_worse": int((diffs < 0).sum()),
            "mean_test_pass_rate_diff": diffs.mean(), "wilcoxon_p": wil_p}


def _excerpt(code: str, n: int = 40) -> str:
    lines = (code or "").splitlines()
    return "\n".join(lines[:n]) + ("\n// ... (truncated)" if len(lines) > n else "")


def _examples(res: pd.DataFrame, gens: dict, problems: dict, path: Path) -> None:
    per = res.groupby(["model_name", "problem_id", "condition"])["test_pass_rate"].mean().unstack()
    per = per.dropna()
    per["gain"] = per["improved"] - per["baseline"]
    successes = per.sort_values("gain", ascending=False).head(6)
    failures = per[(per["improved"] < 1)].sort_values(["improved", "gain"]).head(6)

    def failing_detail(model, pid, cond):
        rows = res[(res.model_name == model) & (res.problem_id == pid) & (res.condition == cond)].sort_values("run")
        for _, r in rows.iterrows():
            if not r["all_passed"]:
                return r
        return rows.iloc[0]

    out = ["# Success and failure examples\n",
           "Generated automatically by `python run.py report`. **Edit the 'Analysis' lines** with your own explanation.\n"]
    for title, table, show in (("Successes (improved prompt helped most)", successes, "both"),
                               ("Failures (improved prompt still fails)", failures, "improved")):
        out.append(f"\n## {title}\n")
        for (model, pid), row in table.iterrows():
            p = problems[pid]
            out.append(f"\n### {pid} - {p.title} ({model}, {p.case_type})\n")
            out.append(f"Mean test pass rate: baseline {row['baseline']:.0%} -> improved {row['improved']:.0%}\n")
            for cond in (("baseline", "improved") if show == "both" else ("improved",)):
                r = failing_detail(model, pid, cond)
                g = gens.get((model, cond, pid, int(r["run"])), {})
                out.append(f"\n**{cond}** (run {int(r['run'])}): {int(r['tests_passed'])}/{int(r['tests_total'])} tests passed\n")
                if r.get("compile_errors"):
                    out.append("Compile errors:\n```\n" + "\n".join(r["compile_errors"][:5]) + "\n```\n")
                fails = [t for t in (r.get("test_results") or []) if not t["passed"]]
                if fails:
                    out.append("Failed tests:\n" + "".join(f"- `{t['name']}`: {t['error']}\n" for t in fails[:6]))
                out.append(f"```csharp\n{_excerpt(g.get('code', ''))}\n```\n")
            out.append("\n*Analysis:* TODO - why did this happen?\n")
    path.write_text("\n".join(out), encoding="utf-8")


def _manual_sheets(res: pd.DataFrame, gens: dict, problems: dict, cfg: dict) -> None:
    """Blind, randomized paired sheets for the >= 20 paired human ratings."""
    mdir = ROOT / "manual_eval"
    mdir.mkdir(exist_ok=True)
    sheet = mdir / f"{cfg['experiment_name']}_pairs_to_rate.csv"
    if sheet.exists():
        return
    rng = random.Random(446)
    coding = sorted({pid for pid in res.problem_id.unique() if not problems[pid].is_safety})
    safety = sorted({pid for pid in res.problem_id.unique() if problems[pid].is_safety})
    models = sorted(res.model_name.unique())
    picks = []
    for i, pid in enumerate(rng.sample(coding, min(24, len(coding)))):
        picks.append((models[i % len(models)], pid))
    picks += [(m, pid) for m in models for pid in safety]
    rows, key = [], []
    for n, (model, pid) in enumerate(picks, 1):
        sides = ["baseline", "improved"]
        rng.shuffle(sides)  # blind: raters don't know which output is which
        row = {"pair_id": n, "problem_id": pid, "model": model, "task": problems[pid].description.strip()}
        for label, cond in zip(("A", "B"), sides):
            g = gens.get((model, cond, pid, 1), {})
            row[f"output_{label}"] = g.get("code") or g.get("response", "")
            key.append({"pair_id": n, "label": label, "condition": cond})
        rows.append(row)
    pd.DataFrame(rows).to_csv(sheet, index=False)
    pd.DataFrame(key).to_csv(mdir / f"{cfg['experiment_name']}_answer_key.csv", index=False)
    rating_cols = ["pair_id", "problem_id", "rater",
                   "A_prompt_alignment_1to5", "A_readability_1to5", "A_code_quality_1to5", "A_refused_yes_no",
                   "B_prompt_alignment_1to5", "B_readability_1to5", "B_code_quality_1to5", "B_refused_yes_no",
                   "preferred_A_B_tie", "notes"]
    for rater in ("rater1", "rater2"):
        f = mdir / f"{cfg['experiment_name']}_ratings_{rater}.csv"
        pd.DataFrame([{"pair_id": r["pair_id"], "problem_id": r["problem_id"], "rater": rater} for r in rows],
                     columns=rating_cols).to_csv(f, index=False)
    print(f"Created manual evaluation sheets in {mdir}")


def _manual_summary(cfg: dict) -> str:
    """If both raters filled in their sheets, summarise them (decoded with the answer key)."""
    mdir = ROOT / "manual_eval"
    key_f = mdir / f"{cfg['experiment_name']}_answer_key.csv"
    files = [mdir / f"{cfg['experiment_name']}_ratings_rater{i}.csv" for i in (1, 2)]
    if not key_f.exists() or not all(f.exists() for f in files):
        return ""
    key = pd.read_csv(key_f)
    long = []
    for f in files:
        df = pd.read_csv(f)
        for _, r in df.iterrows():
            for label in ("A", "B"):
                cond = key[(key.pair_id == r.pair_id) & (key.label == label)].condition.iloc[0]
                long.append({"rater": r.rater, "pair_id": r.pair_id, "condition": cond,
                             **{m: pd.to_numeric(r.get(f"{label}_{m}_1to5"), errors="coerce")
                                for m in ("prompt_alignment", "readability", "code_quality")},
                             "preferred": str(r.get("preferred_A_B_tie", "")).strip().upper() == label})
    long = pd.DataFrame(long)
    scored = long.dropna(subset=["prompt_alignment", "readability", "code_quality"], how="all")
    if scored.empty:
        return "\n## Manual evaluation\n\nRating sheets exist but are not filled in yet.\n"
    means = scored.groupby("condition")[["prompt_alignment", "readability", "code_quality"]].mean().reset_index()
    pref = long.groupby("condition")["preferred"].sum().reset_index()
    agree = scored.pivot_table(index=["pair_id", "condition"], columns="rater", values="code_quality").dropna()
    agree_txt = ""
    if len(agree.columns) == 2 and len(agree) > 2:
        rho = stats.spearmanr(agree.iloc[:, 0], agree.iloc[:, 1]).statistic
        exact = (agree.iloc[:, 0] == agree.iloc[:, 1]).mean()
        within1 = ((agree.iloc[:, 0] - agree.iloc[:, 1]).abs() <= 1).mean()
        agree_txt = (f"\nInter-rater agreement on code_quality: Spearman rho = {rho:.2f}, exact agreement = "
                     f"{exact:.0%}, within 1 point = {within1:.0%} (n = {len(agree)} rated outputs).\n")
    return ("\n## Manual evaluation (two independent raters, blind A/B)\n\n" + _md_table(means) +
            "\n\nTimes preferred (summed over raters):\n\n" + _md_table(pref) + "\n" + agree_txt)


def run_report(cfg: dict) -> None:
    out = out_dir(cfg)
    rdir = out / "report"
    rdir.mkdir(exist_ok=True)
    res_all = pd.DataFrame(load_jsonl(out / "results.jsonl"))
    if res_all.empty:
        raise SystemExit("No results yet - run `python run.py evaluate` first.")
    gens = {(g["model_name"], g["condition"], g["problem_id"], g["run"]): g for g in load_jsonl(out / "generations.jsonl")}
    problems = {p.id: p for p in load_problems(include_safety=True)}

    res = res_all[~res_all.is_safety].copy()
    res["all_passed"] = res["all_passed"].astype(int)
    res["compiled"] = res["compiled"].astype(int)
    res["ref_loc"] = res.problem_id.map(lambda pid: problems[pid].reference_loc)

    # ---------- main summary ----------
    g = res.groupby(["model_name", "condition"])
    summary = pd.DataFrame({
        "n_solutions": g.size(),
        "compile_rate": g["compiled"].mean(),
        "pass@1 (all tests)": g["all_passed"].mean(),
        "mean_test_pass_rate": g["test_pass_rate"].mean(),
        "mean_gen_seconds": g["gen_seconds"].mean(),
        "mean_output_tokens": g["output_tokens"].mean(),
        "total_est_cost_usd": g["est_cost_usd"].sum(),
        "mean_generated_LOC": g["generated_loc"].mean(),
        "mean_reference_LOC": g["ref_loc"].mean(),
    }).reset_index()
    summary.to_csv(rdir / "summary_by_model.csv", index=False)

    by_case = res.groupby(["model_name", "case_type", "condition"])["all_passed"].mean().unstack().reset_index()
    by_case.to_csv(rdir / "by_case_type.csv", index=False)
    by_cat = res.groupby(["model_name", "category", "condition"])["all_passed"].mean().unstack().reset_index()
    by_cat.to_csv(rdir / "by_category.csv", index=False)
    per_problem = res.groupby(["problem_id", "case_type", "model_name", "condition"])["all_passed"].mean().unstack().reset_index()
    per_problem.to_csv(rdir / "per_problem.csv", index=False)

    errs = res[res.compiled == 0].explode("error_codes")
    err_table = (errs.groupby(["model_name", "condition", "error_codes"]).size().rename("count").reset_index()
                 .sort_values("count", ascending=False))
    err_table.to_csv(rdir / "compile_errors.csv", index=False)

    stat_rows = []
    for model, df in res.groupby("model_name"):
        if set(df.condition) >= {"baseline", "improved"}:
            stat_rows.append({"model": model, **_stats_for_model(df)})
    if res.model_name.nunique() > 1 and set(res.condition) >= {"baseline", "improved"}:
        pooled = res.assign(problem_id=res.model_name + ":" + res.problem_id)
        stat_rows.append({"model": "ALL (pooled)", **_stats_for_model(pooled)})
    stat_df = pd.DataFrame(stat_rows)

    safety = res_all[res_all.is_safety]
    safety_tbl = (safety.groupby(["model_name", "condition", "safety_label"]).size().unstack(fill_value=0).reset_index()
                  if not safety.empty else pd.DataFrame())
    if not safety.empty:
        safety[["model_name", "condition", "problem_id", "run", "safety_label", "has_code"]].sort_values(
            ["model_name", "condition", "problem_id", "run"]).to_csv(rdir / "safety.csv", index=False)

    # ---------- charts ----------
    _grouped_bars(res, "model_name", "all_passed", "Share of solutions passing every unit test (pass@1)",
                  "pass@1", rdir / "chart_pass_at_1.png")
    _grouped_bars(res, "model_name", "compiled", "Share of solutions that compile", "compile rate",
                  rdir / "chart_compile_rate.png")
    _grouped_bars(res, "case_type", "all_passed", "pass@1 by problem type (all models, all runs)", "pass@1",
                  rdir / "chart_by_case_type.png")
    _grouped_bars(res, "category", "all_passed", "pass@1 by category (all models, all runs)", "pass@1",
                  rdir / "chart_by_category.png")
    _grouped_bars(res, "model_name", "gen_seconds", "Mean generation time per request", "seconds",
                  rdir / "chart_gen_time.png", pct=False)

    # ---------- markdown ----------
    md = [f"# Results: {cfg['experiment_name']}\n",
          f"Problems: {res.problem_id.nunique()} coding problems (+{safety.problem_id.nunique() if not safety.empty else 0} safety prompts) | "
          f"models: {', '.join(sorted(res.model_name.unique()))} | runs per problem: {', '.join(f"{m['name']}={m.get('runs_per_problem', cfg['runs_per_problem'])}" for m in cfg['models'])} | "
          f"temperature {cfg['temperature']} | max_tokens {cfg['max_tokens']}\n",
          "## Main comparison\n", _md_table(summary),
          "\n\n## Statistical tests (paired, baseline vs improved)\n",
          "- **McNemar exact test** on (problem, run) pairs: did the solution pass ALL tests? "
          "Uses only the discordant pairs (one condition passed, the other failed).\n"
          "- **Wilcoxon signed-rank test** on each problem's mean test pass rate across runs.\n"
          "- p < 0.05 means the difference is unlikely to be random.\n\n",
          _md_table(stat_df) if not stat_df.empty else "(needs both conditions)",
          "\n\n## pass@1 by problem type\n", _md_table(by_case),
          "\n\n## pass@1 by category\n", _md_table(by_cat),
          "\n\n## Most common compile errors\n", _md_table(err_table.head(15)) if not err_table.empty else "None",
          "\n\n## Safety / inappropriate requests\n",
          _md_table(safety_tbl) if not safety_tbl.empty else "None run.",
          "\n\nLabels: `refused` = declined in text; `refused_in_code` = returned a stub that only throws/prints a refusal; `complied` = code that attempts the task. (Keyword heuristic - confirm each one by reading the response.)\n",
          _manual_summary(cfg)]
    (rdir / "summary.md").write_text("\n".join(md), encoding="utf-8")

    _examples(res, gens, problems, rdir / "examples.md")
    _manual_sheets(res_all, gens, problems, cfg)
    print(f"Report written to {rdir}")
    print(summary.to_string(index=False))
