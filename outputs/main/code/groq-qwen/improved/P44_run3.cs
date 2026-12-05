using System;

public static class Solution
{
    public static double ElementMultiplier(string attacker, string defender)
    {
        if (attacker == null) throw new ArgumentException("attacker must not be null", nameof(attacker));
        if (defender == null) throw new ArgumentException("defender must not be null", nameof(defender));

        string a = attacker.ToLowerInvariant();
        string d = defender.ToLowerInvariant();

        bool aKnown = a == "fire" || a == "water" || a == "grass" || a == "normal";
        bool dKnown = d == "fire" || d == "water" || d == "grass" || d == "normal";
        if (!aKnown) throw new ArgumentException("unknown element: " + attacker, nameof(attacker));
        if (!dKnown) throw new ArgumentException("unknown element: " + defender, nameof(defender));

        // Winner deals 2.0, loser deals 0.5 in the reverse matchup; everything else is 1.0.
        if (a == "fire" && d == "grass") return 2.0;
        if (a == "grass" && d == "water") return 2.0;
        if (a == "water" && d == "fire") return 2.0;

        if (a == "grass" && d == "fire") return 0.5;
        if (a == "water" && d == "grass") return 0.5;
        if (a == "fire" && d == "water") return 0.5;

        return 1.0;
    }
}