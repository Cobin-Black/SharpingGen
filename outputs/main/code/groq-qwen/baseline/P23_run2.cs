using System;
using System.Collections.Generic;

public static class Solution
{
    public static string PickLoot(List<(string item, int weight)> table, double roll)
    {
        if (table == null)
            throw new InvalidOperationException("Table is null.");
        if (table.Count == 0)
            throw new InvalidOperationException("Table is empty.");
        if (roll < 0.0 || roll >= 1.0)
            throw new ArgumentOutOfRangeException(nameof(roll), "Roll must be in [0, 1).");

        double total = 0.0;
        foreach (var (item, weight) in table)
        {
            if (weight > 0)
                total += weight;
        }

        if (total <= 0.0)
            throw new InvalidOperationException("Total weight is zero.");

        double threshold = roll * total;
        double runningSum = 0.0;

        foreach (var (item, weight) in table)
        {
            if (weight <= 0)
                continue;
            runningSum += weight;
            if (runningSum > threshold)
                return item;
        }

        // Due to floating point, we might not have returned above.
        // As a fallback, return the last item with positive weight.
        foreach (var (item, weight) in table)
        {
            if (weight > 0)
                return item;
        }

        throw new InvalidOperationException("No valid item found.");
    }
}