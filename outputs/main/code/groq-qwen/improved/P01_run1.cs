using System;

public static class Solution
{
    public static int ClampHealth(int current, int delta, int max)
    {
        long result = (long)current + delta;   // long avoids int overflow on add/subtract
        if (result < 0) return 0;
        if (result > max) return max;
        return (int)result;
    }
}