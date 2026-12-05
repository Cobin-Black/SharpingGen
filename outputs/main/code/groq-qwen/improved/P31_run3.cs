using System;
using System.Collections.Generic;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (message == null) return null;
        if (bannedWords == null || bannedWords.Count == 0) return message;

        string result = message;

        // Replace longer words first so that longer banned words are matched
        // before shorter substrings that they contain.
        var sorted = new List<string>(bannedWords);
        sorted.Sort((a, b) => b.Length.CompareTo(a.Length));

        foreach (string word in sorted)
        {
            if (string.IsNullOrEmpty(word)) continue;
            string replacement = new string('*', word.Length);
            result = result.Replace(word, replacement);
        }

        return result;
    }
}