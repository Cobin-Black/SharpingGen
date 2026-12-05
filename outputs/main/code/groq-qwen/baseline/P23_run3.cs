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
        foreach (var entry in table)
        {
            if (entry.weight > 0)
            {
                total += entry.weight;
            }
        }

        if (total == 0.0)
        {
            throw new InvalidOperationException("Total weight is 0.");
        }

        double target = roll * total;
        double runningSum = 0.0;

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

        // This should not be reached if the logic is correct, but just in case
        throw new InvalidOperationException("No item could be selected.");
    }
}