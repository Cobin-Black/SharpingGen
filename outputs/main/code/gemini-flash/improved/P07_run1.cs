using System;

public static class Solution
{
    public static int WrapIndex(int index, int length)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
        }

        int remainder = index % length;
        return remainder < 0 ? remainder + length : remainder;
    }
}