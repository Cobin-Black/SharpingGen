using System;
using System.Collections.Generic;

public static class Solution
{
    public static string PickLoot(List<(string item, int weight)> table, double roll)
    {
        if (table == null || table.Count == 0)
        {
            throw new InvalidOperationException("Table is null or empty.");
        }

        if (roll < 0.0 || roll >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(roll), "Roll must be in [0, 1).");
        }

        double total = 0.0;
        foreach (var (item, weight) in table)
        {
            if (weight > 0)
            {
                total += weight;
            }
        }

        if (total == 0.0)
        {
            throw new InvalidOperationException("Total weight is 0.");
        }

        double threshold = roll * total;
        double runningSum = 0.0;

        foreach (var (item, weight) in table)
        {
            if (weight > 0)
            {
                runningSum += weight;
                if (runningSum > threshold)
                {
                    return item;
                }
            }
        }

        // This should never be reached if total > 0 and roll is in [0,1),
        // but just in case due to floating-point issues, return the last positive-weight item.
        // Actually, let's handle it properly: if we get here, something went wrong.
        // But mathematically, since total > 0 and roll < 1, roll * total < total,
        // and the running sum will eventually equal total, which is > roll * total.
        // So we should always return inside the loop. But to be safe:
        throw new InvalidOperationException("Failed to pick an item.");
    }
}