using System;
using System.Collections.Generic;

public static class Solution
{
    public static int MaxCraftable(Dictionary<string, int> inventory, Dictionary<string, int> recipe)
    {
        if (recipe == null || recipe.Count == 0)
        {
            throw new ArgumentException("Recipe cannot be null or empty.", nameof(recipe));
        }

        int maxCrafts = int.MaxValue;

        foreach (var (ingredient, amountNeeded) in recipe)
        {
            int available = 0;
            if (inventory != null && inventory.TryGetValue(ingredient, out int count))
            {
                available = Math.Max(0, count);
            }

            int crafts = available / amountNeeded;
            if (crafts < maxCrafts)
            {
                maxCrafts = crafts;
            }
        }

        return maxCrafts;
    }
}