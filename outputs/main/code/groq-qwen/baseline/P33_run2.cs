using System;
using System.Text.RegularExpressions;

public static class Solution
{
    public static (int count, int sides, int modifier) ParseDice(string notation)
    {
        if (string.IsNullOrWhiteSpace(notation))
            throw new FormatException("Invalid dice notation.");

        notation = notation.Trim();

        // Regex pattern:
        // Optional count: (\d*)
        // 'd' or 'D': [dD]
        // Sides: (\d+)
        // Optional modifier: ([+-]\d+)?
        // No spaces inside, so we match the entire string.
        
        // Let's build a regex that matches the whole string:
        // ^(\d*)[dD](\d+)([+-]\d+)?$
        
        var match = Regex.Match(notation, @"^(\d*)[dD](\d+)([+-]\d+)?$");
        
        if (!match.Success)
            throw new FormatException("Invalid dice notation.");

        // Group 1: count (may be empty)
        // Group 2: sides
        // Group 3: modifier (may be empty)

        int count;
        if (string.IsNullOrEmpty(match.Groups[1].Value))
        {
            count = 1;
        }
        else
        {
            if (!int.TryParse(match.Groups[1].Value, out count))
                throw new FormatException("Invalid count.");
            
            if (count < 1 || count > 100)
                throw new FormatException("Count must be between 1 and 100.");
        }

        // Group 2: sides
        if (!int.TryParse(match.Groups[2].Value, out int sides))
            throw new FormatException("Invalid sides.");
        
        if (sides < 2 || sides > 1000)
            throw new FormatException("Sides must be between 2 and 1000.");

        // Group 3: modifier
        int modifier = 0;
        if (!string.IsNullOrEmpty(match.Groups[3].Value))
        {
            if (!int.TryParse(match.Groups[3].Value, out modifier))
                throw new FormatException("Invalid modifier.");
        }

        return (count, sides, modifier);
    }
}