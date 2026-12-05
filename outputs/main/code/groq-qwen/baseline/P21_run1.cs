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
            return false; // Wait, no: if wallet is null, it counts as empty, so amounts are 0.
                          // But we need to check if cost requires any currency. If cost has entries,
                          // and wallet is empty (null), then all amounts are 0, so we can only afford
                          // if all required amounts are <= 0. But typically costs are positive.
                          // Let me re-read: "Currencies missing from the wallet count as 0."
                          // "A null wallet counts as empty." So if wallet is null, it's like an empty dictionary.
                          // So for each currency in cost, we check if wallet has it with amount >= cost.
                          // If wallet is null, then for every currency in cost, the amount is 0.
                          // So we return true only if all cost values are <= 0.
                          // But let's handle it uniformly: treat null wallet as empty dict.

        // Actually, let me restructure:
        // If cost is null or empty, return true.
        // For each entry in cost, check if wallet has that currency with amount >= cost value.
        // If wallet is null, treat as empty (all lookups return 0).

        foreach (var kvp in cost)
        {
            int required = kvp.Value;
            int available = 0;
            if (wallet != null && wallet.ContainsKey(kvp.Key))
            {
                available = wallet[kvp.Key];
            }
            if (available < required)
                return false;
        }
        return true;
    }
}