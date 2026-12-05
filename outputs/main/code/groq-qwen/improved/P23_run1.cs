using System;
using System.Collections.Generic;

public static class Solution
{
    public static string PickLoot(List<(string item, int weight)> table, double roll)
    {
        if (table == null || table.Count == 0) throw new InvalidOperationException("table is null or empty");
        if (roll < 0.0 || roll >= 1.0) throw new ArgumentOutOfRangeException(nameof(roll));

        // Sum all positive weights
        double total = 0.0;
        foreach (var (_, w) in table)
        {
            if (w > 0) total += w;
        }

        if (total == 0.0) throw new InvalidOperationException("total weight is 0");

        double target = roll * total;
        double runningSum = 0.0;

        foreach (var (item, w) in table)
        {
            if (w > 0)
            {
                runningSum += w;
                if (runningSum > target) return item;
            }
        }

        // Fallback: should not be reached if total > 0 and roll in [0,1), but be safe
        foreach (var (item, w) in table)
        {
            if (w > 0) return item;
        }

        throw new InvalidOperationException("no item could be selected");
    }
}