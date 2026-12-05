using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (string.IsNullOrEmpty(message)) return message ?? "";
        if (bannedWords == null || bannedWords.Count == 0) return message;

        var wordsToCensor = bannedWords
            .Where(w => !string.IsNullOrEmpty(w))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(w => w.Length);

        string result = message;
        foreach (var word in wordsToCensor)
        {
            string mask = new string('*', word.Length);
            result = result.Replace(word, mask, StringComparison.OrdinalIgnoreCase);
        }

        return result;
    }
}