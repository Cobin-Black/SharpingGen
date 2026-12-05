using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<T> Shuffle<T>(List<T> deck, int seed)
    {
        if (deck == null) return new List<T>();

        List<T> result = new List<T>(deck);
        Random rng = new Random(seed);

        for (int i = result.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            T temp = result[i];
            result[i] = result[j];
            result[j] = temp;
        }

        return result;
    }
}