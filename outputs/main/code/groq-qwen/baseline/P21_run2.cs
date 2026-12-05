using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool CanAfford(Dictionary<string, int> wallet, Dictionary<string, int> cost)
    {
        // A null or empty cost is always affordable
        if (cost == null || cost.Count == 0)
            return true;

        // A null wallet counts as empty
        if (wallet == null)
            wallet = new Dictionary<string, int>();

        // Check each currency in cost
        foreach (var kvp in cost)
        {
            string currency = kvp.Key;
            int required = kvp.Value;

            int available = 0;
            if (wallet.TryGetValue(currency, out int amount))
            {
                available = amount;
            }

            if (available < required)
                return false;
        }

        return true;
    }
}