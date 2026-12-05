using System;

public static class Solution
{
    public static int HealthPercent(int current, int max)
    {
        if (max <= 0) return 0;
        return (int)((long)current * 100 / max);
    }
}