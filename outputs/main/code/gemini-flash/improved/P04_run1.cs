using System;
using System.Collections.Generic;

public static class Solution
{
    public static double AverageDamage(List<int> hits)
    {
        if (hits == null || hits.Count == 0)
        {
            return 0;
        }

        long sum = 0;
        foreach (int hit in hits)
        {
            sum += hit;
        }

        return (double)sum / hits.Count;
    }
}