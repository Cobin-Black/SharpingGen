using System;

public static class Solution
{
    public static double ElementMultiplier(string attacker, string defender)
    {
        if (attacker == null || defender == null)
            throw new ArgumentException("Element cannot be null");

        string a = attacker.ToLowerInvariant().Trim();
        string d = defender.ToLowerInvariant().Trim();

        // Validate elements
        if (!IsValidElement(a) || !IsValidElement(d))
            throw new ArgumentException("Invalid element");

        // Check for valid type matchups
        if (a == "fire" && d == "grass")
            return 2.0;
        if (a == "grass" && d == "water")
            return 2.0;
        if (a == "water" && d == "fire")
            return 2.0;

        // Reverse matchups (loser dealing 0.5)
        if (a == "grass" && d == "fire")
            return 0.5;
        if (a == "water" && d == "grass")
            return 0.5;
        if (a == "fire" && d == "water")
            return 0.5;

        // All other matchups: same element, normal involved, etc.
        return 1.0;
    }

    private static bool IsValidElement(string element)
    {
        return element == "fire" || element == "water" || element == "grass" || element == "normal";
    }
}