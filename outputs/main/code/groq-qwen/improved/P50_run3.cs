using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<int> TopScores(List<int> scores, int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        if (scores == null || n == 0) return new List<int>();

        var result = new List<int>();
        foreach (var s in scores) result.Add(s);
        result.Sort();   // ascending

        int take = Math.Min(n, result.Count);
        var top = new List<int>(take);
        for (int i = result.Count - 1; i >= result.Count - take; i--)
            top.Add(result[i]);   // highest first
        return top;
    }
}