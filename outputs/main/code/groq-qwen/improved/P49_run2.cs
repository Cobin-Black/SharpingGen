using System;

public static class Solution
{
    public static int HealthPercent(int current, int max)
    {
        if (current <= 0) return 0;
        if (max <= 0) return 0;
        int pct = current * 100 / max;
        if (pct > 100) pct = 100;
        return pct;
    }
}