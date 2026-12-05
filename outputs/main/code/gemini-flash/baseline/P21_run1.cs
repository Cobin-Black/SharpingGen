using System.Collections.Generic;

public static class Solution
{
    public static bool CanAfford(Dictionary<string, int> wallet, Dictionary<string, int> cost)
    {
        // A null or empty cost is always affordable
        if (cost == null || cost.Count == 0)
        {
            return true;
        }

        // Check each required currency in cost
        foreach (var pair in cost)
        {
            string currency = pair.Key;
            int requiredAmount = pair.Value;

            // Missing currencies or a null wallet count as 0
            int walletAmount = 0;
            if (wallet != null)
            {
                wallet.TryGetValue(currency, out walletAmount);
            }

            // If the player doesn't have enough of this currency
            if (walletAmount < requiredAmount)
            {
                return false;
            }
        }

        return true;
    }
}