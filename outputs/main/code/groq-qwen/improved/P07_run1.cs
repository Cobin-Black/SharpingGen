using System;

public static class Solution
{
    public static int WrapIndex(int index, int length)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length));

        // Map any index (including negatives) into [0, length).
        // (index % length) has the same sign as index in C#, so add length
        // first to guarantee a non-negative dividend.
        int result = ((index % length) + length) % length;
        return result;
    }
}