using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool CanAfford(Dictionary<string, int> wallet, Dictionary<string, int> cost)
    {
        if (cost == null || cost.Count == 0) return true;
        if (wallet == null) return false;

        foreach (var kv in cost)
        {
            int have = wallet.TryGetValue(kv.Key, out int amount) ? amount : 0;
            if (have < kv.Value) return false;
        }
        return true;
    }
}