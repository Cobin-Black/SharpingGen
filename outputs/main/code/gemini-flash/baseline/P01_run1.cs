using System;

public static class Solution
{
    public static int ClampHealth(int current, int delta, int max)
    {
        return Math.Clamp(current + delta, 0, max);
    }
}