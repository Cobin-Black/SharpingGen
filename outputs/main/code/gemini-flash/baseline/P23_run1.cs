using System;
using System.Collections.Generic;

public static class Solution
{
    public static string PickLoot(List<(string item, int weight)> table, double roll)
    {
        // Validate roll parameter range [0, 1)
        if (roll < 0.0 || roll >= 1.0 || double.IsNaN(roll))
        {
            throw new ArgumentOutOfRangeException(nameof(roll), "roll must be in the range [0, 1).");
        }

        // Validate table existence
        if (table == null || table.Count == 0)
        {
            throw new InvalidOperationException("Table cannot be null or empty.");
        }

        // Calculate total sum of positive weights
        long total = 0;
        foreach (var entry in table)
        {
            if (entry.weight > 0)
            {
                total += entry.weight;
            }
        }

        // Validate total positive weight
        if (total == 0)
        {
            throw new InvalidOperationException("Table has a total positive weight of 0.");
        }

        double target = roll * total;
        long runningSum = 0;

        // Find the first item whose running sum exceeds the target
        foreach (var entry in table)
        {
            if (entry.weight > 0)
            {
                runningSum += entry.weight;
                if (runningSum > target)
                {
                    return entry.item;
                }
            }
        }

        throw new InvalidOperationException("Failed to pick an item from the loot table.");
    }
}