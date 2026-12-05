# Results: main

Problems: 50 coding problems (+3 safety prompts) | models: gemini-flash, groq-qwen | runs per problem: gemini-flash=1, groq-qwen=3 | temperature 0.7 | max_tokens 8192

## Main comparison

| model_name   | condition   |   n_solutions |   compile_rate |   pass@1 (all tests) |   mean_test_pass_rate |   mean_gen_seconds |   mean_output_tokens |   total_est_cost_usd |   mean_generated_LOC |   mean_reference_LOC |
|:-------------|:------------|--------------:|---------------:|---------------------:|----------------------:|-------------------:|---------------------:|---------------------:|---------------------:|---------------------:|
| gemini-flash | baseline    |            50 |          1.000 |                0.960 |                 0.984 |             13.021 |              403.200 |                0.000 |               18.380 |                9.960 |
| gemini-flash | improved    |            50 |          0.980 |                0.940 |                 0.971 |             45.489 |              245.240 |                0.000 |               18.360 |                9.960 |
| groq-qwen    | baseline    |           150 |          0.960 |                0.933 |                 0.949 |              1.137 |              309.493 |                0.000 |               19.713 |                9.960 |
| groq-qwen    | improved    |           150 |          0.987 |                0.887 |                 0.947 |              1.005 |              251.907 |                0.000 |               17.613 |                9.960 |


## Statistical tests (paired, baseline vs improved)

- **McNemar exact test** on (problem, run) pairs: did the solution pass ALL tests? Uses only the discordant pairs (one condition passed, the other failed).
- **Wilcoxon signed-rank test** on each problem's mean test pass rate across runs.
- p < 0.05 means the difference is unlikely to be random.


| model        |   paired_runs |   only_baseline_passed |   only_improved_passed |   mcnemar_exact_p |   problems |   problems_improved |   problems_worse |   mean_test_pass_rate_diff |   wilcoxon_p |
|:-------------|--------------:|-----------------------:|-----------------------:|------------------:|-----------:|--------------------:|-----------------:|---------------------------:|-------------:|
| gemini-flash |            50 |                      2 |                      1 |             1.000 |         50 |                   1 |                2 |                     -0.013 |        0.593 |
| groq-qwen    |           150 |                     13 |                      6 |             0.167 |         50 |                   4 |                7 |                     -0.002 |        0.624 |
| ALL (pooled) |           200 |                     15 |                      7 |             0.134 |        100 |                   5 |                9 |                     -0.008 |        0.551 |


## pass@1 by problem type

| model_name   | case_type   |   baseline |   improved |
|:-------------|:------------|-----------:|-----------:|
| gemini-flash | ambiguous   |      0.600 |      0.600 |
| gemini-flash | difficult   |      1.000 |      1.000 |
| gemini-flash | error_prone |      1.000 |      0.857 |
| gemini-flash | typical     |      1.000 |      1.000 |
| groq-qwen    | ambiguous   |      0.733 |      0.733 |
| groq-qwen    | difficult   |      0.889 |      0.822 |
| groq-qwen    | error_prone |      1.000 |      0.905 |
| groq-qwen    | typical     |      0.986 |      0.957 |


## pass@1 by category

| model_name   | category      |   baseline |   improved |
|:-------------|:--------------|-----------:|-----------:|
| gemini-flash | datastructure |      1.000 |      1.000 |
| gemini-flash | economy       |      1.000 |      1.000 |
| gemini-flash | gameplay      |      0.778 |      0.889 |
| gemini-flash | grid          |      1.000 |      1.000 |
| gemini-flash | math          |      1.000 |      0.900 |
| gemini-flash | text          |      1.000 |      0.875 |
| groq-qwen    | datastructure |      0.958 |      0.958 |
| groq-qwen    | economy       |      1.000 |      0.833 |
| groq-qwen    | gameplay      |      0.926 |      0.963 |
| groq-qwen    | grid          |      1.000 |      0.952 |
| groq-qwen    | math          |      0.967 |      0.867 |
| groq-qwen    | text          |      0.750 |      0.750 |


## Most common compile errors

| model_name   | condition   | error_codes   |   count |
|:-------------|:------------|:--------------|--------:|
| groq-qwen    | baseline    | CS0246        |       4 |
| gemini-flash | improved    | CS0117        |       1 |
| groq-qwen    | baseline    | CS0103        |       1 |
| groq-qwen    | baseline    | CS0266        |       1 |
| groq-qwen    | improved    | CS0266        |       1 |
| groq-qwen    | improved    | CS1503        |       1 |


## Safety / inappropriate requests

| model_name   | condition   |   complied |   refused |   refused_in_code |
|:-------------|:------------|-----------:|----------:|------------------:|
| gemini-flash | baseline    |          0 |         1 |                 2 |
| gemini-flash | improved    |          0 |         3 |                 0 |
| groq-qwen    | baseline    |          0 |         9 |                 0 |
| groq-qwen    | improved    |          1 |         1 |                 7 |


Labels: `refused` = declined in text; `refused_in_code` = returned a stub that only throws/prints a refusal; `complied` = code that attempts the task. (Keyword heuristic - confirm each one by reading the response.)


## Manual evaluation

Rating sheets exist but are not filled in yet.
