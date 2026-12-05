using System;

public static class Solution
{
    public static double ElementMultiplier(string attacker, string defender)
    {
        if (attacker == null || defender == null)
            throw new ArgumentException("attacker and defender must not be null");

        string a = attacker.ToLowerInvariant();
        string d = defender.ToLowerInvariant();

        // Validate both elements are known
        if (!IsValid(a) || !IsValid(d))
            throw new ArgumentException("unknown element");

        if (a == "normal" || d == "normal" || a == d)
            return 1.0;

        if (a == "fire" && d == "grass") return 2.0;
        if (a == "grass" && d == "water") return 2.0;
        if (a == "water" && d == "fire") return 2.0;

        if (a == "grass" && d == "fire") return 0.5;
        if (a == "water" && d == "grass") return 0.5;
        if (a == "fire" && d == "water") return 0.5;

        return 1.0;
    }

    private static bool IsValid(string e)
    {
        return e == "fire" || e == "water" || e == "grass" || e == "normal";
    }
}