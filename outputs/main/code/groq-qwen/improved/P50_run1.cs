using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<int> TopScores(List<int> scores, int n)
    {
        if (scores == null || n <= 0) return new List<int>();

        // Copy so we never mutate the input list.
        List<int> copy = new List<int>(scores);
        copy.Sort();

        int take = Math.Min(n, copy.Count);
        List<int> result = new List<int>(take);
        for (int i = copy.Count - 1; i >= copy.Count - take; i--)
        {
            result.Add(copy[i]);
        }
        return result;
    }
}