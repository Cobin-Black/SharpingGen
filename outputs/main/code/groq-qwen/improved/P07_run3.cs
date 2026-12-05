using System;

public static class Solution
{
    public static int WrapIndex(int index, int length)
    {
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length));
        int r = index % length;
        if (r < 0) r += length;
        return r;
    }
}