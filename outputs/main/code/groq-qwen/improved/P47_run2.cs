using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<T> Shuffle<T>(List<T> deck, int seed)
    {
        if (deck == null) return null;

        List<T> result = new List<T>(deck);
        Random rng = new Random(seed);

        for (int i = result.Count - 1; i > 0; i--)
        {
            int j = rng.Next(0, i + 1);
            (result[i], result[j]) = (result[j], result[i]);
        }

        return result;
    }
}