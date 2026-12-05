using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<int> TopScores(List<int> scores, int n)
    {
        if (scores == null || n <= 0)
        {
            return new List<int>();
        }

        return scores
            .OrderByDescending(score => score)
            .Take(n)
            .ToList();
    }
}