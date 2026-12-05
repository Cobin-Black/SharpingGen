"""Calling pretrained LLMs through OpenAI-compatible chat APIs.

Both Google Gemini and Groq expose an OpenAI-compatible endpoint, so the
official `openai` Python package works for both - only base_url, api_key and the
model name change. There is also an `offline` provider used for dry runs: it
returns the reference solution, so the whole pipeline can be tested for free.
"""
from __future__ import annotations

import os
import threading
import time
from dataclasses import dataclass

import openai


@dataclass
class ChatResult:
    text: str = ""
    input_tokens: int = 0
    output_tokens: int = 0
    seconds: float = 0.0
    attempts: int = 0
    error: str | None = None
    finish_reason: str | None = None


class RateLimiter:
    def __init__(self, requests_per_minute: float):
        self.interval = 60.0 / requests_per_minute if requests_per_minute else 0.0
        self._next = 0.0
        self._lock = threading.Lock()

    def wait(self) -> None:
        with self._lock:
            now = time.monotonic()
            delay = self._next - now
            self._next = max(now, self._next) + self.interval
        if delay > 0:
            time.sleep(delay)


class LLMClient:
    def __init__(self, cfg: dict, max_retries: int = 5):
        self.cfg = cfg
        self.name = cfg["name"]
        self.model = cfg["model"]
        self.provider = cfg.get("provider", "openai_compatible")
        self.max_retries = max_retries
        self.limiter = RateLimiter(cfg.get("requests_per_minute", 0))
        if self.provider == "offline":
            self.client = None
            return
        key = os.environ.get(cfg["api_key_env"], "").strip()
        if not key:
            raise RuntimeError(
                f"Missing API key: set {cfg['api_key_env']} in your .env file (see .env.example) "
                f"to use model '{self.name}'.")
        self.client = openai.OpenAI(base_url=cfg["base_url"], api_key=key, timeout=180, max_retries=0)

    def estimate_cost(self, input_tokens: int, output_tokens: int) -> float:
        return (input_tokens * self.cfg.get("price_input_per_million", 0.0) +
                output_tokens * self.cfg.get("price_output_per_million", 0.0)) / 1_000_000

    def chat(self, messages: list[dict], temperature: float, max_tokens: int, offline_answer: str = "") -> ChatResult:
        if self.provider == "offline":
            text = f"```csharp\n{offline_answer.strip()}\n```" if offline_answer else "I can't help with that."
            return ChatResult(text=text, input_tokens=sum(len(m["content"]) // 4 for m in messages),
                              output_tokens=len(text) // 4, seconds=0.0, attempts=1, finish_reason="stop")

        result = ChatResult()
        backoff = 10.0
        for attempt in range(1, self.max_retries + 1):
            result.attempts = attempt
            self.limiter.wait()
            t0 = time.perf_counter()
            try:
                resp = self.client.chat.completions.create(
                    model=self.model, messages=messages, temperature=temperature,
                    max_tokens=max_tokens, **self.cfg.get("extra_params", {}))
                result.seconds = round(time.perf_counter() - t0, 3)
                choice = resp.choices[0]
                result.text = choice.message.content or ""
                result.finish_reason = choice.finish_reason
                if resp.usage:
                    result.input_tokens = resp.usage.prompt_tokens or 0
                    result.output_tokens = resp.usage.completion_tokens or 0
                result.error = None
                return result
            except openai.RateLimitError as e:
                result.seconds = round(time.perf_counter() - t0, 3)
                msg = str(getattr(e, "body", "") or e)
                if "per day" in msg.lower() or "perday" in msg.lower().replace(" ", ""):
                    result.error = "DAILY_QUOTA: " + msg[:300]
                    return result  # retrying today is pointless
                result.error = f"RateLimitError: {e}"
                print(f"    [{self.name}] RateLimitError, retry {attempt}/{self.max_retries} in {backoff:.0f}s")
                time.sleep(backoff)
                backoff = min(backoff * 2, 120)
            except (openai.APIConnectionError, openai.APITimeoutError, openai.InternalServerError) as e:
                result.seconds = round(time.perf_counter() - t0, 3)
                result.error = f"{type(e).__name__}: {e}"
                print(f"    [{self.name}] {type(e).__name__}, retry {attempt}/{self.max_retries} in {backoff:.0f}s")
                time.sleep(backoff)
                backoff = min(backoff * 2, 120)
            except openai.APIError as e:  # 400/401/404 etc. - retrying will not help
                result.seconds = round(time.perf_counter() - t0, 3)
                result.error = f"{type(e).__name__}: {e}"
                return result
        return result
