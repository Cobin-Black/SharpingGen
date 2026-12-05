using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<T> Shuffle<T>(List<T> deck, int seed)
    {
        if (deck == null) return null;

        var list = new List<T>(deck);
        var rng = new Random(seed);
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);   // 0..i inclusive
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }
}