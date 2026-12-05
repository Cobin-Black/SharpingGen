using System;
using System.Collections.Generic;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (message == null) return null;
        if (bannedWords == null || bannedWords.Count == 0) return message;

        string result = message;
        foreach (var word in bannedWords)
        {
            if (string.IsNullOrEmpty(word)) continue;
            result = result.Replace(word, new string('*', word.Length));
        }
        return result;
    }
}