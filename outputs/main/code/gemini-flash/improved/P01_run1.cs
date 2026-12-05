using System;

public static class Solution
{
    public static int ClampHealth(int current, int delta, int max)
    {
        long newHealth = (long)current + delta;
        if (newHealth <= 0) return 0;
        if (max < 0) return 0;
        if (newHealth >= max) return max;
        return (int)newHealth;
    }
}