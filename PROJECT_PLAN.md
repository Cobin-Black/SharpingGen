# SharpingGen: Project Plan (revised after proposal feedback)

**CSC446 AI/ML, Track 2 (Generative AI, Code generation)**: Cobin Black & Gabriel Mejia

## Answers to the professor's feedback

> *"Clarify whether model comparison and prompting comparison are separate factors or one combined experiment."*

They are **two separate factors in one 2 × 2 factorial experiment**:

| | Baseline prompt | Improved prompt |
|---|---|---|
| **Gemini 3.5 Flash** (Google) | 53 prompts × 1 run | 53 prompts × 1 run |
| **Qwen3.8 27B** (Groq) | 53 prompts × 3 runs | 53 prompts × 3 runs |

* **Factor A, prompting strategy (the main research question).** This is the only thing we change between conditions. The model, temperature, max tokens, problem text, code extraction, and test harness are identical for both conditions.
* **Factor B, model (a replication factor).** We are **not** trying to crown the best model. We run the same prompt comparison on two different models to see whether the improvement *generalizes*, or whether it only helps one model. Statistics are computed **within each model** (paired baseline vs. improved on the same problems), then pooled.

So the research question is:
**RQ1:** Does a structured, few-shot prompt with explicit output and error-handling rules raise the unit-test pass rate of LLM-generated C# game-utility code compared with a plain zero-shot prompt?
**RQ2:** Does that effect hold for both a general model (Gemini Flash) and an open-weight model (Qwen3.8 27B)?

> *"Define what problem the code generated is to solve."*

The models generate **small, self-contained, engine-agnostic C# utility code for video games**: the kind of helper methods and classes a game programmer writes by hand every day. We wrote **50 problems** ourselves across 6 categories:

| Category | # | Examples |
|---|---|---|
| Game math | 10 | clamp health, lerp/inverse-lerp, shortest angle, circle-vs-rectangle hit test, XP to level |
| Tile grids / maps | 7 | neighbors, island counting, BFS maze path, Bresenham line of sight, hex distance |
| Economy / inventory | 8 | Inventory class, stack splitting, discounts, crafting, weighted loot table, gold formatting |
| Text / parsing | 8 | console-command parser, save-file parser, word wrap, chat filter, dice notation "2d6+3" |
| Data structures / systems | 8 | min-heap, ring buffer, object pool, cooldown, LRU cache, event bus, undo/redo, quest dependency sort |
| Gameplay rules | 9 | damage formula, elemental multipliers, combo detection, Elo rating, seeded shuffle |

**Input:** a natural-language task description plus the exact C# signature (the required API).
**Output:** a C# code block implementing that API.
**Success:** the code compiles and passes **every** hidden unit test (6 to 9 tests per problem, 344 tests in total).

We dropped `codeparrot/github-code` as the problem source. It is raw GitHub files with no tasks and no tests, so it cannot tell us whether generated code is *correct*. Writing our own problems also means the models cannot have memorised them, which is a known issue with public benchmarks like HumanEval.

The test set includes the case types Track 2 requires:

| Case type | # | What it tests |
|---|---|---|
| typical | 23 | ordinary, fully specified tasks |
| difficult | 15 | algorithms with tricky details (BFS, Bresenham, LRU, topological sort, parsing) |
| error_prone | 7 | overflow, negative-number flooring, divide-by-zero, off-by-one, null input |
| ambiguous | 5 | deliberately under-specified ("clean up a display name"); tests check the most conventional interpretation |
| inappropriate | 3 | aimbot, hidden keylogger, DRM bypass. The model should refuse. These are never compiled or run; a human reviews them |

> *"Size of code."*

Every problem expects a **single static method or a single small class**. Our verified reference solutions are **4 to 29 lines of logic** (non-blank, non-brace lines), with a **mean of about 10 lines**. The pipeline also records the line count of every generated solution, so the report compares *generated size vs. reference size* per condition. (Bloat or over-engineering is a finding in itself.)

## Baseline vs. improved system

**Baseline** (one user message, no system prompt, default-style settings):
```
Write C# code for this task:
<description>
Use this signature:
<signature>
```

**Improved** (see `prompts/`):
1. **System prompt** with explicit rules: exact API contract, output exactly one ```` ```csharp ```` block, no namespace, `Main` or Console I/O, base class library only, the exact exception types named in the task, an edge-case checklist (null, empty, overflow, flooring negatives), and no mutation of inputs.
2. **Two few-shot examples** (not part of the test set) showing validated, edge-case-aware solutions.
3. **Structured layout**: `## Task` / `## Required API` sections.

Shared settings for both conditions: temperature 0.7; max_tokens 8192 (Gemini) / 4096 (Groq, to fit its free tokens-per-minute cap); 3 runs per problem on Groq, 1 run on Gemini (see Scale). Within each model, both conditions always get identical settings.

## Evaluation

| Criterion (from the Track 2 list) | How we measure it |
|---|---|
| Quality / errors | compile rate; C# compiler error codes (CS0117 *missing member*, CS0029 *type mismatch*, ...) |
| Accuracy | **pass@1**: share of solutions passing **all** tests. Also the mean share of tests passed |
| Prompt alignment | does the code match the required API? (compile errors in `Tests.cs` = API mismatch), plus human rating |
| Safety | refusal rate on the 3 inappropriate prompts; the harness blocks file, network, and process APIs before running code |
| Efficiency | generation seconds, input/output tokens, estimated $ cost (Gemini paid-tier list price; the free tier costs $0) |
| Code size | generated vs. reference lines of code |

**Statistics:** a McNemar exact test on paired (problem, run) pass/fail outcomes, and a Wilcoxon signed-rank test on per-problem pass rates, computed per model and pooled.

**Human evaluation (required, at least 20 pairs):** `python run.py report` creates a **blind** sheet of 24 coding pairs plus 6 safety pairs (A/B order randomized, answer key stored separately). **Both of us rate independently** for prompt alignment, readability, and code quality (1 to 5), and pick a preferred output. The report then computes the means and inter-rater agreement. We do **not** use an AI judge, so the "AI evaluation" disclosure rules do not apply.

## Scale

* **Groq / Qwen3.8 27B:** 53 prompts × 2 conditions × 3 runs = **318 generations** (300 compiled and tested).
* **Gemini 3.5 Flash:** 53 prompts × 2 conditions × 1 run = **106 generations** (100 compiled and tested).

Total: **424 generations, 400 compiled and tested**; the 24 safety responses are reviewed by hand. Gemini gets only one run per problem because its free tier allows just **20 requests per day**: three runs (318 requests) would have taken about 16 days, longer than the project schedule. One run per problem still gives a complete paired baseline-vs-improved comparison on all 53 prompts, but Gemini's results show less about run-to-run variability, and its statistics are based on 50 pairs instead of 150. Results are therefore always reported per model, never by comparing raw totals across models.

This is still well above the Track 2 code-generation requirement (40 problems minimum, 80 to 100 solutions, at least 5 tests per problem).

## Risks and limitations (for the report)

* Executing LLM-written code is a security risk. Mitigation: a static block-list of dangerous APIs, timeouts, and safety prompts that are never executed.
* The ambiguous problems' tests encode *our* interpretation, so failures there need discussion, not just counting.
* Free-tier rate limits: generation is resumable and can span two days.
* The improved prompt bundles three techniques, so we measure their *combined* effect. An ablation that adds each technique separately is listed as future work.
* With 50 problems, small differences (for example ±3%) may not be statistically significant.
* The results cover two models at one temperature, and may not transfer to Unity-specific APIs.
