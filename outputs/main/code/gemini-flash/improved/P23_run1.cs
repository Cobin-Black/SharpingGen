using System;
using System.Collections.Generic;

public static class Solution
{
    public static string PickLoot(List<(string item, int weight)> table, double roll)
    {
        if (roll < 0.0 || roll >= 1.0 || double.IsNaN(roll))
        {
            throw new ArgumentOutOfRangeException(nameof(roll), "Roll must be in the range [0, 1).");
        }

        if (table == null || table.Count == 0)
        {
            throw new InvalidOperationException("Table cannot be null or empty.");
        }

        long total = 0;
        foreach (var entry in table)
        {
            if (entry.weight > 0)
            {
                total += entry.weight;
            }
        }

        if (total <= 0)
        {
            throw new InvalidOperationException("Total weight must be greater than zero.");
        }

        double threshold = roll * total;
        long runningSum = 0;
        string lastValidItem = null;

        foreach (var entry in table)
        {
            if (entry.weight <= 0) continue;

            lastValidItem = entry.item;
            runningSum += entry.weight;
            if (runningSum > threshold)
            {
                return entry.item;
            }
        }

        return lastValidItem;
    }
}