using System;

public static class Solution
{
    public static double ElementMultiplier(string attacker, string defender)
    {
        string att = ValidateAndNormalize(attacker, nameof(attacker));
        string def = ValidateAndNormalize(defender, nameof(defender));

        if (att == def || att == "normal" || def == "normal")
        {
            return 1.0;
        }

        if (att == "fire" && def == "grass") return 2.0;
        if (att == "grass" && def == "fire") return 0.5;

        if (att == "grass" && def == "water") return 2.0;
        if (att == "water" && def == "grass") return 0.5;

        if (att == "water" && def == "fire") return 2.0;
        if (att == "fire" && def == "water") return 0.5;

        return 1.0;
    }

    private static string ValidateAndNormalize(string element, string paramName)
    {
        if (element == null)
        {
            throw new ArgumentException("Element cannot be null.", paramName);
        }

        string normalized = element.ToLowerInvariant();
        if (normalized != "fire" && normalized != "water" && normalized != "grass" && normalized != "normal")
        {
            throw new ArgumentException($"Unknown element: '{element}'.", paramName);
        }

        return normalized;
    }
}