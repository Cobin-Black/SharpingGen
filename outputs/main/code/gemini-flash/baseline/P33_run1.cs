using System;
using System.Text.RegularExpressions;

public static class Solution
{
    private static readonly Regex DiceRegex = new Regex(
        @"^(?<count>\d+)?[dD](?<sides>\d+)(?<mod>[+-]\d+)?$",
        RegexOptions.Compiled
    );

    public static (int count, int sides, int modifier) ParseDice(string notation)
    {
        if (notation == null)
        {
            throw new FormatException("Notation cannot be null.");
        }

        string trimmed = notation.Trim();

        // Check for any internal whitespace
        foreach (char c in trimmed)
        {
            if (char.IsWhiteSpace(c))
            {
                throw new FormatException("Notation cannot contain internal whitespace.");
            }
        }

        Match match = DiceRegex.Match(trimmed);
        if (!match.Success)
        {
            throw new FormatException("Invalid dice notation format.");
        }

        int count = 1;
        if (match.Groups["count"].Success)
        {
            if (!int.TryParse(match.Groups["count"].Value, out count) || count < 1 || count > 100)
            {
                throw new FormatException("Dice count must be between 1 and 100.");
            }
        }

        if (!int.TryParse(match.Groups["sides"].Value, out int sides) || sides < 2 || sides > 1000)
        {
            throw new FormatException("Dice sides must be between 2 and 1000.");
        }

        int modifier = 0;
        if (match.Groups["mod"].Success)
        {
            if (!int.TryParse(match.Groups["mod"].Value, out modifier))
            {
                throw new FormatException("Invalid modifier format.");
            }
        }

        return (count, sides, modifier);
    }
}