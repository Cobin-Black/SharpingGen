using System;
using System.Collections.Generic;

public static class Solution
{
    public static int MaxCraftable(Dictionary<string, int> inventory, Dictionary<string, int> recipe)
    {
        if (recipe == null || recipe.Count == 0)
        {
            throw new ArgumentException("Recipe cannot be null or empty.");
        }

        if (inventory == null)
        {
            inventory = new Dictionary<string, int>();
        }

        int maxCrafts = int.MaxValue;

        foreach (var kvp in recipe)
        {
            string ingredient = kvp.Key;
            int needed = kvp.Value;

            int available = 0;
            if (inventory.ContainsKey(ingredient))
            {
                available = inventory[ingredient];
            }

            // How many times can we craft with this ingredient alone?
            int craftableWithThis = available / needed;

            if (craftableWithThis < maxCrafts)
            {
                maxCrafts = craftableWithThis;
            }
        }

        return maxCrafts;
    }
}