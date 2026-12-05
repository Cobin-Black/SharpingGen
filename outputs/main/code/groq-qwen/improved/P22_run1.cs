using System;
using System.Collections.Generic;

public static class Solution
{
    public static int MaxCraftable(Dictionary<string, int> inventory, Dictionary<string, int> recipe)
    {
        if (recipe == null || recipe.Count == 0) throw new ArgumentException("recipe must be non-null and non-empty", nameof(recipe));
        if (inventory == null) inventory = new Dictionary<string, int>();

        int max = int.MaxValue;
        foreach (var (ing, needed) in recipe)
        {
            int have = inventory.TryGetValue(ing, out int count) ? count : 0;
            int canMake = needed > 0 ? have / needed : have;   // needed is always positive per spec
            if (canMake < max) max = canMake;
        }
        return max;
    }
}