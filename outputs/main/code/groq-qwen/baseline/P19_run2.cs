using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<int> SplitIntoStacks(int totalCount, int maxStackSize)
    {
        if (totalCount < 0)
            throw new ArgumentOutOfRangeException(nameof(totalCount), "totalCount must be non-negative.");
        if (maxStackSize < 1)
            throw new ArgumentOutOfRangeException(nameof(maxStackSize), "maxStackSize must be at least 1.");

        if (totalCount == 0)
            return new List<int>();

        int fullStacks = totalCount / maxStackSize;
        int remainder = totalCount % maxStackSize;

        var result = new List<int>(fullStacks + (remainder > 0 ? 1 : 0));

        for (int i = 0; i < fullStacks; i++)
        {
            result.Add(maxStackSize);
        }

        if (remainder > 0)
        {
            result.Add(remainder);
        }

        return result;
    }
}