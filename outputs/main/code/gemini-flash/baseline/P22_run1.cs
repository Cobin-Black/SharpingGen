using System;
using System.Collections.Generic;

public static class Solution
{
    public static int MaxCraftable(Dictionary<string, int> inventory, Dictionary<string, int> recipe)
    {
        if (recipe == null || recipe.Count == 0)
        {
            throw new ArgumentException("Recipe cannot be empty or null.", nameof(recipe));
        }

        int minCrafts = int.MaxValue;

        foreach (var ingredient in recipe)
        {
            string item = ingredient.Key;
            int needed = ingredient.Value;

            // Missing items in inventory default to 0
            int available = (inventory != null && inventory.TryGetValue(item, out int count)) ? count : 0;

            // Calculate how many times this specific ingredient allows crafting
            int crafts = available / needed;

            if (crafts < minCrafts)
            {
                minCrafts = crafts;
            }
        }

        // Return minCrafts, ensuring it doesn't return negative if inventory had negative counts
        return Math.Max(0, minCrafts);
    }
}