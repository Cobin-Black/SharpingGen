using System;
using System.Collections.Generic;

public static class Solution
{
    public static int MaxCraftable(Dictionary<string, int> inventory, Dictionary<string, int> recipe)
    {
        if (recipe == null || recipe.Count == 0) throw new ArgumentException("recipe must not be null or empty", nameof(recipe));

        int max = int.MaxValue;
        foreach (var (ingredient, needed) in recipe)
        {
            int have = (inventory != null && inventory.TryGetValue(ingredient, out int c)) ? c : 0;
            int canMake = have / needed;   // needed > 0, so safe
            if (canMake < max) max = canMake;
        }
        return max;
    }
}