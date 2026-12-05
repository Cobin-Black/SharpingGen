using System;
using System.Collections.Generic;

public static class Solution
{
    public static int MaxCraftable(Dictionary<string, int> inventory, Dictionary<string, int> recipe)
    {
        if (recipe == null || recipe.Count == 0)
        {
            throw new ArgumentException("Recipe cannot be empty");
        }

        int maxCrafts = int.MaxValue;

        foreach (var kvp in recipe)
        {
            string ingredient = kvp.Key;
            int amountNeeded = kvp.Value; // positive

            int available = 0;
            if (inventory != null && inventory.ContainsKey(ingredient))
            {
                available = inventory[ingredient];
            }

            // How many times can we craft based on this ingredient?
            int count = available / amountNeeded;

            if (count < maxCrafts)
            {
                maxCrafts = count;
            }
        }

        return maxCrafts;
    }
}