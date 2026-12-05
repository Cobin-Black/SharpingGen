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