using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool CanAfford(Dictionary<string, int> wallet, Dictionary<string, int> cost)
    {
        if (cost == null || cost.Count == 0)
        {
            return true;
        }

        foreach (var (currency, requiredAmount) in cost)
        {
            int walletAmount = 0;
            if (wallet != null)
            {
                wallet.TryGetValue(currency, out walletAmount);
            }

            if (walletAmount < requiredAmount)
            {
                return false;
            }
        }

        return true;
    }
}