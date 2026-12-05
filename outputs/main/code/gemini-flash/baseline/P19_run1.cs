using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<int> SplitIntoStacks(int totalCount, int maxStackSize)
    {
        if (totalCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalCount), "totalCount cannot be negative.");
        }

        if (maxStackSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxStackSize), "maxStackSize must be at least 1.");
        }

        int fullStacks = totalCount / maxStackSize;
        int remainder = totalCount % maxStackSize;
        int capacity = fullStacks + (remainder > 0 ? 1 : 0);

        List<int> stacks = new List<int>(capacity);

        for (int i = 0; i < fullStacks; i++)
        {
            stacks.Add(maxStackSize);
        }

        if (remainder > 0)
        {
            stacks.Add(remainder);
        }

        return stacks;
    }
}