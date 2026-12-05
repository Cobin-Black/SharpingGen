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
        // For each currency in cost, check if wallet has at least the required amount
        foreach (var kvp in cost)
        {
            string currency = kvp.Key;
            int requiredAmount = kvp.Value;

            int availableAmount = 0;
            if (wallet != null && wallet.ContainsKey(currency))
            {
                availableAmount = wallet[currency];
            }

            if (availableAmount < requiredAmount)
                return false;
        }

        return true;
    }
}