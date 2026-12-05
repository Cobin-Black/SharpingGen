using System;
using System.Collections.Generic;

public static class Solution
{
    public static string PickLoot(List<(string item, int weight)> table, double roll)
    {
        if (table == null || table.Count == 0) throw new InvalidOperationException();
        if (roll < 0.0 || roll >= 1.0) throw new ArgumentOutOfRangeException(nameof(roll));

        double total = 0.0;
        foreach (var (_, w) in table)
        {
            if (w > 0) total += w;
        }

        if (total <= 0.0) throw new InvalidOperationException();

        double threshold = roll * total;
        double running = 0.0;
        foreach (var (item, w) in table)
        {
            if (w <= 0) continue;   // non-positive weights can never be picked
            running += w;
            if (running > threshold) return item;
        }

        // Mathematically unreachable given roll in [0,1) and total > 0, but keep a safe fallback.
        foreach (var (item, w) in table)
        {
            if (w > 0) return item;
        }
        throw new InvalidOperationException();
    }
}