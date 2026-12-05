public static class Solution
{
    public static double ElementMultiplier(string attacker, string defender)
    {
        // Validate inputs
        if (attacker == null || defender == null)
            throw new ArgumentException("Element cannot be null");

        attacker = attacker.ToLowerInvariant();
        defender = defender.ToLowerInvariant();

        // Define valid elements
        var validElements = new HashSet<string> { "fire", "water", "grass", "normal" };

        if (!validElements.Contains(attacker))
            throw new ArgumentException($"Unknown element: {attacker}");
        if (!validElements.Contains(defender))
            throw new ArgumentException($"Unknown element: {defender}");

        // If either is normal, multiplier is 1.0
        if (attacker == "normal" || defender == "normal")
            return 1.0;

        // If same element, multiplier is 1.0
        if (attacker == defender)
            return 1.0;

        // Fire beats grass, grass beats water, water beats fire
        // Winner deals 2.0, loser deals 0.5 in reverse matchup

        if (attacker == "fire" && defender == "grass")
            return 2.0;
        if (attacker == "grass" && defender == "water")
            return 2.0;
        if (attacker == "water" && defender == "fire")
            return 2.0;

        // Reverse matchups: loser deals 0.5
        if (attacker == "grass" && defender == "fire")
            return 0.5;
        if (attacker == "water" && defender == "grass")
            return 0.5;
        if (attacker == "fire" && defender == "water")
            return 0.5;

        // Any other matchup (shouldn't reach here for valid non-normal elements)
        return 1.0;
    }
}