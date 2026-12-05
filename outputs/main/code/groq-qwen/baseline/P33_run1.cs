using System;
using System.Text.RegularExpressions;

public static class Solution
{
    public static (int count, int sides, int modifier) ParseDice(string notation)
    {
        if (notation == null)
            throw new FormatException("Notation cannot be null.");

        string trimmed = notation.Trim();
        if (trimmed.Length == 0)
            throw new FormatException("Notation cannot be empty.");

        // Pattern: optional count (1-3 digits), 'd' or 'D', sides (1-4 digits), optional modifier (+/- followed by 1-4 digits)
        // No spaces inside the notation (after trimming)
        if (trimmed.Contains(" "))
            throw new FormatException("Notation contains spaces.");

        var match = Regex.Match(trimmed, @"^(\d{1,3})?[dD](\d{1,4})([+-]\d{1,4})?$");
        if (!match.Success)
            throw new FormatException($"Invalid dice notation: {notation}");

        int count;
        int sides;
        int modifier;

        // Parse count
        if (match.Groups[1].Success)
        {
            count = int.Parse(match.Groups[1].Value);
        }
        else
        {
            count = 1;
        }

        // Parse sides
        sides = int.Parse(match.Groups[2].Value);

        // Parse modifier
        if (match.Groups[3].Success)
        {
            modifier = int.Parse(match.Groups[3].Value);
        }
        else
        {
            modifier = 0;
        }

        // Validate ranges
        if (count < 1 || count > 100)
            throw new FormatException($"Count must be between 1 and 100, got {count}.");

        if (sides < 2 || sides > 1000)
            throw new FormatException($"Sides must be between 2 and 1000, got {sides}.");

        return (count, sides, modifier);
    }
}