using System;

public static class Solution
{
    public static double ElementMultiplier(string attacker, string defender)
    {
        if (attacker == null || defender == null) throw new ArgumentException("attacker and defender must not be null");

        // Normalize to lowercase and validate
        string a = attacker.ToLowerInvariant();
        string d = defender.ToLowerInvariant();

        bool aValid = a == "fire" || a == "water" || a == "grass" || a == "normal";
        bool dValid = d == "fire" || d == "water" || d == "grass" || d == "normal";

        if (!aValid || !dValid) throw new ArgumentException("Unknown element");

        // Same element or anything involving normal -> 1.0
        if (a == d) return 1.0;
        if (a == "normal" || d == "normal") return 1.0;

        // Fire beats grass, grass beats water, water beats fire
        if (a == "fire" && d == "grass") return 2.0;
        if (a == "grass" && d == "water") return 2.0;
        if (a == "water" && d == "fire") return 2.0;

        // Reverse matchups
        if (a == "grass" && d == "fire") return 0.5;
        if (a == "water" && d == "grass") return 0.5;
        if (a == "fire" && d == "water") return 0.5;

        return 1.0;
    }
}