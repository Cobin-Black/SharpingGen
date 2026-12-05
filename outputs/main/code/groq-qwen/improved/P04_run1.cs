using System;
using System.Collections.Generic;

public static class Solution
{
    public static double AverageDamage(List<int> hits)
    {
        if (hits == null || hits.Count == 0) return 0;

        double sum = 0.0;
        foreach (int h in hits) sum += h;   // accumulate in double to avoid int overflow
        return sum / hits.Count;
    }
}