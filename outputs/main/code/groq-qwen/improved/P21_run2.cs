using System.Collections.Generic;

public static class Solution
{
    public static bool CanAfford(Dictionary<string, int> wallet, Dictionary<string, int> cost)
    {
        if (cost == null || cost.Count == 0) return true;
        if (wallet == null) wallet = new Dictionary<string, int>();

        foreach (var kvp in cost)
        {
            int required = kvp.Value;
            int have = wallet.TryGetValue(kvp.Key, out int amount) ? amount : 0;
            if (have < required) return false;
        }
        return true;
    }
}