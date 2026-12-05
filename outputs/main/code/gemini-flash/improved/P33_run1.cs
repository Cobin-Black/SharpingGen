using System;
using System.Globalization;
using System.Text.RegularExpressions;

public static class Solution
{
    private static readonly Regex DiceRegex = new Regex(@"^(\d+)?[dD](\d+)([+-]\d+)?$", RegexOptions.Compiled);

    public static (int count, int sides, int modifier) ParseDice(string notation)
    {
        if (notation == null)
        {
            throw new FormatException("Dice notation cannot be null.");
        }

        string trimmed = notation.Trim();
        Match match = DiceRegex.Match(trimmed);

        if (!match.Success)
        {
            throw new FormatException($"Invalid dice notation format: '{notation}'.");
        }

        int count = 1;
        if (match.Groups[1].Success)
        {
            if (!int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out count) || count < 1 || count > 100)
            {
                throw new FormatException($"Dice count must be between 1 and 100 inclusive.");
            }
        }

        if (!int.TryParse(match.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int sides) || sides < 2 || sides > 1000)
        {
            throw new FormatException($"Dice sides must be between 2 and 1000 inclusive.");
        }

        int modifier = 0;
        if (match.Groups[3].Success)
        {
            if (!int.TryParse(match.Groups[3].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out modifier))
            {
                throw new FormatException($"Invalid modifier value in notation: '{notation}'.");
            }
        }

        return (count, sides, modifier);
    }
}