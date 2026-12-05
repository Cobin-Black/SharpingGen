using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Solution
{
    public static string Censor(string message, List<string> bannedWords)
    {
        // Edge case: if message is null/empty or bannedWords list is null/empty
        if (string.IsNullOrEmpty(message) || bannedWords == null || bannedWords.Count == 0)
        {
            return message;
        }

        // Filter out null/empty entries and sort by length descending 
        // (so longer words take priority over shorter sub-words)
        var validBannedWords = bannedWords
            .Where(w => !string.IsNullOrEmpty(w))
            .OrderByDescending(w => w.Length)
            .Select(Regex.Escape);

        if (!validBannedWords.Any())
        {
            return message;
        }

        // Construct a regex pattern matching any of the banned words at word boundaries (\b)
        string pattern = $@"\b({string.Join("|", validBannedWords)})\b";

        // Replace matched words with asterisks of the same length
        return Regex.Replace(
            message, 
            pattern, 
            match => new string('*', match.Length), 
            RegexOptions.IgnoreCase
        );
    }
}