using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static List<int> TopScores(List<int> scores, int n)
    {
        // Handle edge cases where input list is null/empty or n is invalid
        if (scores == null || n <= 0)
        {
            return new List<int>();
        }

        // Sort descending to get highest scores first, take top N, and convert to List
        return scores
            .OrderByDescending(score => score)
            .Take(n)
            .ToList();
    }
}