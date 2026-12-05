using System;
using System.Collections.Generic;

public static class Solution
{
    public static string PickLoot(List<(string item, int weight)> table, double roll)
    {
        if (table == null || table.Count == 0) throw new InvalidOperationException("table must not be null or empty");
        if (roll < 0.0 || roll >= 1.0) throw new ArgumentOutOfRangeException(nameof(roll));

        double total = 0.0;
        foreach (var (_, w) in table)
        {
            if (w > 0) total += w;
        }

        if (total <= 0.0) throw new InvalidOperationException("total weight must be greater than 0");

        double threshold = roll * total;
        double running = 0.0;
        foreach (var (item, w) in table)
        {
            if (w > 0)
            {
                running += w;
                if (running > threshold) return item;
            }
        }

        // Mathematically unreachable given roll < 1 and valid total, but keep a fallback.
        return table[table.Count - 1].item;
    }
}