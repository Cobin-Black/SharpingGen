using System;
using System.Collections.Generic;

public static class Solution
{
    public static double AverageDamage(List<int> hits)
    {
        if (hits == null || hits.Count == 0) return 0;

        long sum = 0;
        foreach (int v in hits) sum += v;   // long avoids int overflow for many large values

        return (double)sum / hits.Count;
    }
}