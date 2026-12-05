using System;

public static class Solution
{
    public static int WrapIndex(int index, int length)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length));
        int result = index % length;
        if (result < 0) result += length;
        return result;
    }
}