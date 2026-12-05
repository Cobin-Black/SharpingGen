using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool CanAfford(Dictionary<string, int> wallet, Dictionary<string, int> cost)
    {
        if (cost == null || cost.Count == 0) return true;   // null or empty cost is always affordable

        foreach (var (currency, required) in cost)
        {
            int have = 0;
            if (wallet != null) wallet.TryGetValue(currency, out have);   // missing currency counts as 0
            if (have < required) return false;
        }
        return true;
    }
}