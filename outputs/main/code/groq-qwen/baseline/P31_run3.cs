using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        if (message == null || string.IsNullOrEmpty(message))
            return message ?? "";

        if (bannedWords == null || bannedWords.Count == 0)
            return message;

        // Build a list of banned words sorted by length (longest first) to handle overlapping cases
        var sortedWords = bannedWords
            .Where(w => !string.IsNullOrEmpty(w))
            .OrderByDescending(w => w.Length)
            .ToList();

        if (sortedWords.Count == 0)
            return message;

        // Build a regex pattern that matches any of the banned words as whole words
        var pattern = string.Join("|", sortedWords.Select(w => Regex.Escape(w)));
        
        // Use word boundaries to match whole words only
        var regex = new Regex($@"\b(?={pattern})\b", RegexOptions.IgnoreCase);

        // Replace each match with asterisks of the same length
        var result = regex.Replace(message, match => new string('*', match.Length));

        return result;
    }
}