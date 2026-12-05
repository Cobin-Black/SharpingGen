public static class Solution
{
    public static double ElementMultiplier(string attacker, string defender)
    {
        // Validate inputs
        if (attacker == null || defender == null)
            throw new ArgumentException("Element cannot be null.");
        
        string a = attacker.ToLowerInvariant();
        string d = defender.ToLowerInvariant();

        // Check for valid elements
        if (!IsValidElement(a) || !IsValidElement(d))
            throw new ArgumentException("Unknown element.");

        // Determine the multiplier
        if (a == d)
            return 1.0;

        // Fire beats grass
        if (a == "fire" && d == "grass")
            return 2.0;
        if (a == "grass" && d == "fire")
            return 0.5;

        // Grass beats water
        if (a == "grass" && d == "water")
            return 2.0;
        if (a == "water" && d == "grass")
            return 0.5;

        // Water beats fire
        if (a == "water" && d == "fire")
            return 2.0;
        if (a == "fire" && d == "water")
            return 0.5;

        // Everything else (involving normal or same element) is 1.0
        return 1.0;
    }

    private static bool IsValidElement(string element)
    {
        return element == "fire" || element == "water" || element == "grass" || element == "normal";
    }
}