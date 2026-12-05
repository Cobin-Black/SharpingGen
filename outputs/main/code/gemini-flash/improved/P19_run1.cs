using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<int> SplitIntoStacks(int totalCount, int maxStackSize)
    {
        if (totalCount < 0)
            throw new ArgumentOutOfRangeException(nameof(totalCount));
        if (maxStackSize < 1)
            throw new ArgumentOutOfRangeException(nameof(maxStackSize));

        var stacks = new List<int>();
        if (totalCount == 0)
            return stacks;

        int fullStacks = totalCount / maxStackSize;
        int remainder = totalCount % maxStackSize;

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