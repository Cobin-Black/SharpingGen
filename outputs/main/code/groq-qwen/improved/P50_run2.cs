using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<int> TopScores(List<int> scores, int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        if (scores == null || n == 0) return new List<int>();

        // Copy so we don't mutate the caller's list
        var copy = new List<int>(scores);
        copy.Sort(); // ascending

        int take = Math.Min(n, copy.Count);
        var result = new List<int>(take);
        for (int i = copy.Count - 1; i >= copy.Count - take; i--)
            result.Add(copy[i]); // highest first

        return result;
    }
}