using System;
using System.Collections.Generic;

public static class Solution
{
    public static int MaxCraftable(Dictionary<string, int> inventory, Dictionary<string, int> recipe)
    {
        if (recipe == null || recipe.Count == 0)
        {
            throw new ArgumentException("Recipe must not be empty.");
        }

        int maxCrafts = int.MaxValue;

        foreach (var kvp in recipe)
        {
            string ingredient = kvp.Key;
            int neededPerCraft = kvp.Value;

            if (neededPerCraft <= 0)
            {
                throw new ArgumentException("Recipe amounts must be positive.");
            }

            int available = 0;
            if (inventory != null && inventory.ContainsKey(ingredient))
            {
                available = inventory[ingredient];
            }

            int canCraft = available / neededPerCraft;
            if (canCraft < maxCrafts)
            {
                maxCrafts = canCraft;
            }
        }

        return maxCrafts;
    }
}