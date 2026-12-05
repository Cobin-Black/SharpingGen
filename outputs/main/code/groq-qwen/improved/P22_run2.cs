using System;
using System.Collections.Generic;

public static class Solution
{
    public static int MaxCraftable(Dictionary<string, int> inventory, Dictionary<string, int> recipe)
    {
        if (recipe == null || recipe.Count == 0)
            throw new ArgumentException("recipe must not be null or empty", nameof(recipe));

        int maxCrafts = int.MaxValue;

        foreach (var (ingredient, needed) in recipe)
        {
            // Missing ingredients count as 0; extra inventory items are ignored.
            int available = inventory != null && inventory.TryGetValue(ingredient, out int count) ? count : 0;

            int craftable = available / needed;   // needed is positive per spec
            if (craftable < maxCrafts)
                maxCrafts = craftable;

            if (maxCrafts == 0)
                break;
        }

        return maxCrafts;
    }
}