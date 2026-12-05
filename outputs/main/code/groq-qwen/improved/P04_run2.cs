using System;
using System.Collections.Generic;

public static class Solution
{
    public static double AverageDamage(List<int> hits)
    {
        if (hits == null || hits.Count == 0) return 0;

        double sum = 0d;   // accumulate in double to avoid integer overflow
        foreach (int h in hits) sum += h;
        return sum / hits.Count;
    }
}