using System;

public static class Solution
{
    public static double ElementMultiplier(string attacker, string defender)
    {
        if (attacker == null || defender == null)
        {
            throw new ArgumentException("Element cannot be null.");
        }

        string att = attacker.ToLowerInvariant();
        string def = defender.ToLowerInvariant();

        if (!IsValidElement(att) || !IsValidElement(def))
        {
            throw new ArgumentException("Element is invalid.");
        }

        // Same element or matchups involving "normal" result in 1.0
        if (att == def || att == "normal" || def == "normal")
        {
            return 1.0;
        }

        // Elemental weakness/advantage matchups
        if (att == "fire" && def == "grass") return 2.0;
        if (att == "grass" && def == "fire") return 0.5;

        if (att == "grass" && def == "water") return 2.0;
        if (att == "water" && def == "grass") return 0.5;

        if (att == "water" && def == "fire") return 2.0;
        if (att == "fire" && def == "water") return 0.5;

        return 1.0;
    }

    private static bool IsValidElement(string element)
    {
        return element == "fire" || element == "water" || element == "grass" || element == "normal";
    }
}