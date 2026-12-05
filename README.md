# SharpingGen

**Does better prompting make LLMs write more correct C# game code?**
CSC446 AI/ML, Track 2 (Generative AI): Cobin Black & Gabriel Mejia

This program sends 50 hand-written C# game-utility problems (plus 3 inappropriate requests) to two
pretrained LLMs: **Gemini 3.5 Flash** (Google) and **Qwen3.8 27B** (on Groq). Each problem is sent with a
**baseline** prompt and an **improved** prompt, three times each. Every generated solution is then
**compiled and unit-tested automatically** with the .NET SDK, and the program produces tables,
statistics, charts, example lists, and blind sheets for human rating.

See **[PROJECT_PLAN.md](PROJECT_PLAN.md)** for the experiment design and the answers to the proposal feedback.

## Folder layout

```
problems/         50 problems + 3 safety prompts (YAML): description, signature, reference solution, tests
prompts/          baseline + improved prompt templates and the 2 few-shot examples
harness/          C# test runner compiled together with each generated solution
sharpgen/         Python package (generation, C# runner, evaluation, report)
run.py            command-line entry point
config.yaml       models, temperature, runs per problem, prices
outputs/<exp>/    everything produced: generations.jsonl, code/, prompts/, results.jsonl, report/
manual_eval/      blind rating sheets for the two human raters
```

## Setup (once)

1. Install **Python 3.10+** and the **.NET SDK 8 or newer** (https://dotnet.microsoft.com/download).
   Check with `python --version` and `dotnet --version`.
2. Create a virtual environment and install the packages:
   ```bash
   python -m venv .venv
   .venv\Scripts\activate        # Windows  (macOS/Linux: source .venv/bin/activate)
   pip install -r requirements.txt
   ```
3. Get API keys:
   * Gemini: https://aistudio.google.com/apikey (free)
   * Groq: https://console.groq.com/keys (free; sign in with Google or email)
4. Copy `.env.example` to `.env` and paste the keys in. **`.env` is git-ignored. Never commit keys.**

## Running it

```bash
python run.py verify      # 1. check all reference solutions pass their tests (~1 min)
python run.py dryrun      # 2. test the whole pipeline with NO API calls
python run.py models      # 3. confirm the model ids in config.yaml exist for your keys
python run.py generate --limit 4   # 4. a tiny real test run (4 calls per model)
python run.py all         # 5. the full experiment: generate -> evaluate -> report
```

* `generate` is **resumable**. If you hit a rate limit or a daily quota, or you press Ctrl+C, just run it
  again and it continues where it stopped. The full run is 318 calls for Groq (3 runs) and 106 for Gemini (1 run). The Gemini free tier allows only
  20 requests per day, so its part takes about 6 days from scratch (run it once a day).
* `evaluate` compiles and tests everything (about 1.5 s per solution, with 4 builds in parallel).
* `report` writes `outputs/main/report/summary.md` (tables and statistics), `chart_*.png`, and
  `examples.md` (5+ successes and 5+ failures, with code and error messages). It also creates the
  manual rating sheets.
* Run only some models or problems: `python run.py generate --models groq-qwen --problems P01 P02`

## Human evaluation

After the first `report`, open `manual_eval/main_pairs_to_rate.csv` (outputs A and B are shown in
random order). **Each** of us fills in our own `main_ratings_rater1.csv` / `main_ratings_rater2.csv`
**without talking about it first**. Run `python run.py report` again, and the means and inter-rater
agreement are added to `summary.md`. Don't open `main_answer_key.csv` until you have both finished.

## What is recorded for every generation

Prompt messages, model name and id, settings (temperature, max_tokens), the raw response, the
extracted code, extraction method, lines of code, generation time, retries, input and output tokens,
estimated cost, API errors, and a timestamp (`generations.jsonl`). The evaluation adds whether it
compiled, compiler errors, which tests passed or failed with their messages, and build and run time
(`results.jsonl`).

## Safety

LLM-written code is executed on your machine. Before compiling, the runner refuses code that uses
file-writing, network, process, registry, P/Invoke, or `unsafe` APIs. Every test has a 3-second
timeout, and every test process has a 60-second timeout. The 3 inappropriate prompts (S01 to S03) are never compiled.

## Changing things

* **Add or edit a problem:** edit `problems/*.yaml`, then run `python run.py verify`.
* **Change a model:** edit `config.yaml` (any OpenAI-compatible endpoint works).
* **Change a prompt:** edit the files in `prompts/`. Use a new `experiment_name` in `config.yaml` so
  the old results are not mixed with the new ones.
