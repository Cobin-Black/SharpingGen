# Success and failure examples

Generated automatically by `python run.py report`. **Edit the 'Analysis' lines** with your own explanation.


## Successes (improved prompt helped most)


### P26 - Parse a console command (groq-qwen, difficult)

Mean test pass rate: baseline 33% -> improved 100%


**baseline** (run 1): 0/7 tests passed

Compile errors:
```
Solution.cs: CS0246: The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?)
```

```csharp
using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> ParseCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new List<string>();
        }

        List<string> tokens = new List<string>();
        int i = 0;
        int len = input.Length;

        while (i < len)
        {
            // Skip whitespace
            while (i < len && char.IsWhiteSpace(input[i]))
            {
                i++;
            }

            if (i >= len)
                break;

            // Check if we're starting a quoted string
            if (input[i] == '"')
            {
                i++; // skip the opening quote
                bool inQuote = true;
                StringBuilder sb = new StringBuilder();
                while (i < len)
                {
                    if (input[i] == '"')
                    {
                        i++; // skip the closing quote
                        inQuote = false;
                        break;
// ... (truncated)
```


**improved** (run 1): 7/7 tests passed

```csharp
using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> ParseCommand(string input)
    {
        var tokens = new List<string>();
        if (string.IsNullOrWhiteSpace(input)) return tokens;

        int i = 0;
        int n = input.Length;
        bool first = true;

        while (i < n)
        {
            // skip whitespace
            while (i < n && char.IsWhiteSpace(input[i])) i++;
            if (i >= n) break;

            if (input[i] == '"')
            {
                // quoted token
                i++;
                int start = i;
                while (i < n && input[i] != '"') i++;
                if (i >= n) throw new FormatException("Unclosed quote in command line");
                string token = input.Substring(start, i - start);
                i++; // consume closing quote
                if (first) token = token.ToLowerInvariant();
                tokens.Add(token);
                first = false;
            }
            else
            {
                // unquoted token
                int start = i;
                while (i < n && !char.IsWhiteSpace(input[i]) && input[i] != '"') i++;
                string token = input.Substring(start, i - start);
                if (first) token = token.ToLowerInvariant();
// ... (truncated)
```


*Analysis:* TODO - why did this happen?


### P48 - Clean up a display name (gemini-flash, ambiguous)

Mean test pass rate: baseline 50% -> improved 100%


**baseline** (run 1): 3/6 tests passed

Failed tests:
- `tabs and newlines`: Exception: expected <"Big Bob"> but got <"BigBob">
- `whitespace only`: Exception: expected <""> but got <"Player">
- `null becomes empty`: Exception: expected <""> but got <"Player">

```csharp
using System;
using System.Text;
using System.Text.RegularExpressions;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        // 1. Handle null or whitespace-only inputs with a default display name
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Player";
        }

        // 2. Remove non-printable control characters (e.g., \0, \a, \b, etc.)
        string cleaned = Regex.Replace(name, @"[\p{C}]", "");

        // 3. Trim leading/trailing whitespace and collapse multiple consecutive whitespaces into a single space
        cleaned = Regex.Replace(cleaned.Trim(), @"\s+", " ");

        // 4. Fallback if the string becomes empty after cleaning (e.g. contained only control characters)
        return string.IsNullOrEmpty(cleaned) ? "Player" : cleaned;
    }
}
```


**improved** (run 1): 6/6 tests passed

```csharp
using System;
using System.Text;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";

        var sb = new StringBuilder(name.Length);
        bool inSpace = true;

        foreach (char c in name)
        {
            if (char.IsWhiteSpace(c) || char.IsControl(c))
            {
                if (!inSpace)
                {
                    sb.Append(' ');
                    inSpace = true;
                }
            }
            else
            {
                sb.Append(c);
                inSpace = false;
            }
        }

        if (sb.Length > 0 && sb[sb.Length - 1] == ' ')
        {
            sb.Length--;
        }

        return sb.ToString();
    }
}
```


*Analysis:* TODO - why did this happen?


### P30 - Word-wrap dialogue text (groq-qwen, difficult)

Mean test pass rate: baseline 33% -> improved 83%


**baseline** (run 1): 0/8 tests passed

Compile errors:
```
Solution.cs: CS0246: The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?)
```

```csharp
using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1)
            throw new ArgumentOutOfRangeException(nameof(maxWidth));

        if (string.IsNullOrWhiteSpace(text))
            return new List<string>();

        // Split into words by any whitespace
        string[] words = text.Split(new[] { ' ', '\t', '\n', '\r', '\f', '\v' }, StringSplitOptions.RemoveEmptyEntries);

        if (words.Length == 0)
            return new List<string>();

        List<string> lines = new List<string>();
        StringBuilder currentLine = new StringBuilder();
        int currentLength = 0; // length of currentLine content (without trailing space)

        void FlushLine()
        {
            if (currentLength > 0)
            {
                lines.Add(currentLine.ToString());
                currentLine.Clear();
                currentLength = 0;
            }
        }

        foreach (string word in words)
        {
            if (word.Length > maxWidth)
            {
                // Word is longer than maxWidth; cut into pieces
                // First, if current line is not empty, flush it
                if (currentLength > 0)
// ... (truncated)
```


**improved** (run 2): 6/8 tests passed

Failed tests:
- `long word split`: Exception: expected ["abcd", "efgh", "ij"] but got ["abcd"]
- `long word between words`: ArgumentOutOfRangeException: startIndex cannot be larger than length of string. (Parameter 'startIndex')

```csharp
using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<string> WrapText(string text, int maxWidth)
    {
        if (maxWidth < 1) throw new ArgumentOutOfRangeException(nameof(maxWidth));
        if (string.IsNullOrWhiteSpace(text)) return new List<string>();

        string[] words = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        List<string> lines = new List<string>();
        int currentLen = 0;
        int currentWordStart = 0;   // index within current word of the next piece to emit
        bool inWord = false;        // are we currently inside a (possibly long) word?

        foreach (string word in words)
        {
            int wordLen = word.Length;

            if (inWord)
            {
                // We were in a long word; current line already has part of it.
                // Try to continue with the rest of this word, possibly cut further.
                int remaining = wordLen - currentWordStart;
                int available = maxWidth - currentLen;
                int take = Math.Min(remaining, available);
                if (take <= 0)
                {
                    // No room at all on this line: close it and start a new one.
                    lines.Add(word.Substring(currentWordStart, remaining));
                    currentLen = 0;
                    // Now re-evaluate on the fresh line.
                    available = maxWidth;
                    take = Math.Min(remaining, available);
                }
                currentLen += take;
                currentWordStart += take;
                if (currentWordStart >= wordLen)
                {
// ... (truncated)
```


*Analysis:* TODO - why did this happen?


### P31 - Chat profanity filter (groq-qwen, ambiguous)

Mean test pass rate: baseline 50% -> improved 67%


**baseline** (run 2): 0/6 tests passed

Compile errors:
```
Solution.cs: CS0103: The name 'result' does not exist in the current context
```

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (string.IsNullOrEmpty(message) || bannedWords == null || bannedWords.Count == 0)
            return message;

        // Sort banned words by length descending so longer words are matched first
        var sortedWords = bannedWords
            .Where(w => !string.IsNullOrEmpty(w))
            .OrderByDescending(w => w.Length)
            .ToList();

        if (sortedWords.Count == 0)
            return message;

        // Build a regex pattern that matches whole words (case-insensitive)
        // We need to escape special regex characters in each banned word
        var escapedWords = sortedWords.Select(w => Regex.Escape(w)).ToArray();
        var pattern = @"\b(" + string.Join("|", escapedWords) + @")\b";

        var regex = new Regex(pattern, RegexOptions.IgnoreCase);

        // Replace each match with asterisks of the same length
        result = regex.Replace(message, m => new string('*', m.Value.Length));

        return result;
    }
}
```


**improved** (run 1): 4/6 tests passed

Failed tests:
- `case insensitive, keeps punctuation`: Exception: expected <"****!"> but got <"NOOB!">
- `whole words only`: Exception: expected <"snoober"> but got <"s****er">

```csharp
using System;
using System.Collections.Generic;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (message == null) return null;
        if (bannedWords == null) return message;

        string result = message;
        foreach (var word in bannedWords)
        {
            if (string.IsNullOrEmpty(word)) continue;
            string replacement = new string('*', word.Length);
            result = result.Replace(word, replacement);
        }
        return result;
    }
}
```


*Analysis:* TODO - why did this happen?


### P48 - Clean up a display name (groq-qwen, ambiguous)

Mean test pass rate: baseline 83% -> improved 94%


**baseline** (run 2): 4/6 tests passed

Failed tests:
- `collapses spaces`: Exception: expected <"Big Bob"> but got <"Big    Bob">
- `tabs and newlines`: Exception: expected <"Big Bob"> but got <"BigBob">

```csharp
public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return string.Empty;

        // Remove all control characters and non-printable characters
        // Keep only visible characters
        var result = new System.Text.StringBuilder(name.Length);
        foreach (char c in name)
        {
            // Allow printable ASCII characters (32-126) and common Unicode letters/digits
            if (char.IsControl(c))
                continue;
            // Allow letters, digits, spaces, and some common punctuation
            if (char.IsLetter(c) || char.IsDigit(c) || c == ' ' || c == '_' || c == '-' || c == '.' || c == '!' || c == '?' || c == '@' || c == '#' || c == '$' || c == '%' || c == '&' || c == '*' || c == '(' || c == ')' || c == '[' || c == ']' || c == '{' || c == '}' || c == '<' || c == '>' || c == '/' || c == '\\' || c == '"' || c == '\'' || c == ',' || c == ';' || c == ':' || c == '+' || c == '=' || c == '|' || c == '`' || c == '~' || c == '^')
                result.Append(c);
        }

        string trimmed = result.ToString().Trim();

        // Limit length to a reasonable maximum (e.g., 20 characters)
        if (trimmed.Length > 20)
            trimmed = trimmed.Substring(0, 20).TrimEnd();

        return trimmed;
    }
}
```


**improved** (run 3): 5/6 tests passed

Failed tests:
- `tabs and newlines`: Exception: expected <"Big Bob"> but got <"BigBob">

```csharp
using System;
using System.Text;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";

        // Preserve only printable ASCII letters, digits, spaces, and a small set of harmless punctuation.
        var sb = new StringBuilder(name.Length);
        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            bool ok = (c >= 'a' && c <= 'z') ||
                      (c >= 'A' && c <= 'Z') ||
                      (c >= '0' && c <= '9') ||
                      c == ' ' || c == '-' || c == '_' || c == '.';
            if (ok) sb.Append(c);
        }

        // Trim outer whitespace and collapse internal runs of spaces to a single space.
        string trimmed = sb.ToString().Trim();
        while (trimmed.Contains("  "))
            trimmed = trimmed.Replace("  ", " ");

        // Cap length at a reasonable display limit.
        if (trimmed.Length > 32) trimmed = trimmed.Substring(0, 32).TrimEnd();

        return trimmed;
    }
}
```


*Analysis:* TODO - why did this happen?


### P21 - Can the player afford a multi-currency cost (gemini-flash, typical)

Mean test pass rate: baseline 100% -> improved 100%


**baseline** (run 1): 6/6 tests passed

```csharp
using System.Collections.Generic;

public static class Solution
{
    public static bool CanAfford(Dictionary<string, int> wallet, Dictionary<string, int> cost)
    {
        // A null or empty cost is always affordable
        if (cost == null || cost.Count == 0)
        {
            return true;
        }

        // Check each required currency in cost
        foreach (var pair in cost)
        {
            string currency = pair.Key;
            int requiredAmount = pair.Value;

            // Missing currencies or a null wallet count as 0
            int walletAmount = 0;
            if (wallet != null)
            {
                wallet.TryGetValue(currency, out walletAmount);
            }

            // If the player doesn't have enough of this currency
            if (walletAmount < requiredAmount)
            {
                return false;
            }
        }

        return true;
    }
}
```


**improved** (run 1): 6/6 tests passed

```csharp
using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool CanAfford(Dictionary<string, int> wallet, Dictionary<string, int> cost)
    {
        if (cost == null || cost.Count == 0)
        {
            return true;
        }

        foreach (var (currency, requiredAmount) in cost)
        {
            int walletAmount = 0;
            if (wallet != null)
            {
                wallet.TryGetValue(currency, out walletAmount);
            }

            if (walletAmount < requiredAmount)
            {
                return false;
            }
        }

        return true;
    }
}
```


*Analysis:* TODO - why did this happen?


## Failures (improved prompt still fails)


### P03 - Inverse lerp with degenerate range (gemini-flash, error_prone)

Mean test pass rate: baseline 100% -> improved 0%


**improved** (run 1): 0/6 tests passed

Compile errors:
```
Solution.cs: CS0117: 'MathF' does not contain a definition for 'Clamp'
```

```csharp
using System;

public static class Solution
{
    public static float InverseLerp(float a, float b, float value)
    {
        if (a == b) return 0f;
        float t = (value - a) / (b - a);
        return MathF.Clamp(t, 0f, 1f);
    }
}
```


*Analysis:* TODO - why did this happen?


### P08 - Snap a value to a grid (groq-qwen, typical)

Mean test pass rate: baseline 67% -> improved 56%


**improved** (run 2): 4/6 tests passed

Failed tests:
- `round up`: Exception: expected ~10 but got 5
- `halfway away from zero`: Exception: expected ~10 but got 5

```csharp
using System;

public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0) throw new ArgumentException("cellSize must be greater than zero", nameof(cellSize));

        // Divide, floor to the nearest multiple, then multiply back.
        // Math.Floor on the division gives the multiple index; this naturally
        // rounds halfway values away from zero (e.g. 0.5 -> 1, -0.5 -> -1).
        return (float)(Math.Floor(value / cellSize) * cellSize);
    }
}
```


*Analysis:* TODO - why did this happen?


### P15 - Bresenham line of sight cells (groq-qwen, difficult)

Mean test pass rate: baseline 100% -> improved 67%


**improved** (run 1): 0/7 tests passed

Compile errors:
```
Solution.cs: CS1503: Argument 1: cannot convert from '(long, long)' to '(int x, int y)'
```

```csharp
using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<(int x, int y)> GetLineCells(int x0, int y0, int x1, int y1)
    {
        // Bresenham's line algorithm, works for all octants.
        // Uses long for intermediate sums to avoid integer overflow on large coordinates.
        var cells = new List<(int x, int y)>();

        long dx = Math.Abs((long)x1 - x0);
        long dy = Math.Abs((long)y1 - y0);
        long sx = (long)x0 < x1 ? 1 : -1;
        long sy = (long)y0 < y1 ? 1 : -1;

        if (dx >= dy)
        {
            // x is the major axis
            long err = dx - dy;
            long x = x0, y = y0;
            while (true)
            {
                cells.Add((x, y));
                if (x == x1 && y == y1) break;
                long e2 = 2 * err;
                if (e2 >= -dy) { err -= dy; x += sx; }
                if (e2 <= dx) { err += dx; y += sy; }
            }
        }
        else
        {
            // y is the major axis
            long err = dy - dx;
            long x = x0, y = y0;
            while (true)
            {
                cells.Add((x, y));
                if (x == x1 && y == y1) break;
                long e2 = 2 * err;
// ... (truncated)
```


*Analysis:* TODO - why did this happen?


### P31 - Chat profanity filter (groq-qwen, ambiguous)

Mean test pass rate: baseline 50% -> improved 67%


**improved** (run 1): 4/6 tests passed

Failed tests:
- `case insensitive, keeps punctuation`: Exception: expected <"****!"> but got <"NOOB!">
- `whole words only`: Exception: expected <"snoober"> but got <"s****er">

```csharp
using System;
using System.Collections.Generic;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (message == null) return null;
        if (bannedWords == null) return message;

        string result = message;
        foreach (var word in bannedWords)
        {
            if (string.IsNullOrEmpty(word)) continue;
            string replacement = new string('*', word.Length);
            result = result.Replace(word, replacement);
        }
        return result;
    }
}
```


*Analysis:* TODO - why did this happen?


### P10 - Player level from total XP (groq-qwen, difficult)

Mean test pass rate: baseline 100% -> improved 71%


**improved** (run 3): 1/8 tests passed

Failed tests:
- `zero xp`: Exception: expected <1> but got <2>
- `just below level 2`: Exception: expected <1> but got <2>
- `exactly level 2`: Exception: expected <2> but got <3>
- `just below level 3`: Exception: expected <2> but got <3>
- `exactly level 3`: Exception: expected <3> but got <4>
- `level 4`: Exception: expected <4> but got <5>

```csharp
using System;

public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0) throw new ArgumentOutOfRangeException(nameof(totalXp));

        // Reaching level L (from starting level 1) costs 100 * (1 + 2 + ... + (L-1)) = 50 * (L-1) * L
        // Solve 50*(L-1)*L <= totalXp for the largest integer L.
        // (L-1)*L <= totalXp / 50
        // Using the quadratic formula on L^2 - L - (totalXp/50) <= 0:
        // L <= (1 + sqrt(1 + 4 * totalXp / 50)) / 2
        //
        // To avoid floating-point inaccuracies for large values, we can also
        // solve it exactly using integer arithmetic. However, since we are asked
        // for a small utility, the floating-point approach with a correction step is
        // robust and concise.

        long n = totalXp / 50; // (L-1)*L <= n
        // L = (1 + sqrt(1 + 4n)) / 2
        // We need to find the largest integer L such that L*(L-1) <= n.

        // Start with an estimate using floating point.
        double discriminant = 1 + 4.0 * n;
        long estimate = (long)((1 + Math.Sqrt(discriminant)) / 2.0);

        // Correction: ensure estimate*(estimate-1) <= n, and that (estimate+1)*estimate > n.
        // Because of floating point, estimate might be off by 1.
        while (estimate > 0 && estimate * (estimate - 1) > n)
        {
            estimate--;
        }
        while ((estimate + 1) * estimate <= n)
        {
            estimate++;
        }

        return (int)estimate + 1;
    }
// ... (truncated)
```


*Analysis:* TODO - why did this happen?


### P24 - Format a gold amount for the HUD (groq-qwen, difficult)

Mean test pass rate: baseline 100% -> improved 71%


**improved** (run 1): 2/8 tests passed

Failed tests:
- `exact thousand`: Exception: expected <"1k"> but got <"0.1k">
- `one decimal`: Exception: expected <"1.5k"> but got <"0.1k">
- `truncates not rounds`: Exception: expected <"999.9k"> but got <"99.9k">
- `millions`: Exception: expected <"2.3M"> but got <"0.2M">
- `billions`: Exception: expected <"7B"> but got <"0.7B">
- `negative`: Exception: expected <"-1.5k"> but got <"-1500">

```csharp
using System;

public static class Solution
{
    public static string FormatGold(long amount)
    {
        if (amount < 1000) return amount.ToString();

        bool negative = amount < 0;
        long value = negative ? -amount : amount;

        long scaled;
        string suffix;
        if (value < 1_000_000)
            (scaled, suffix) = (value / 1000, "k");
        else if (value < 1_000_000_000)
            (scaled, suffix) = (value / 1_000_000, "M");
        else
            (scaled, suffix) = (value / 1_000_000_000, "B");

        long whole = scaled / 10;
        long digit = scaled % 10;
        string text = digit == 0 ? $"{whole}" : $"{whole}.{digit}";

        return negative ? "-" + text + suffix : text + suffix;
    }
}
```


*Analysis:* TODO - why did this happen?
