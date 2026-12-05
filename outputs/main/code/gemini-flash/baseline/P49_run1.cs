using System;

public static class Solution
{
    public static int HealthPercent(int current, int max)
    {
        if (max <= 0)
        {
            return 0;
        }

        return (int)Math.Round((double)current / max * 100, MidpointRounding.AwayFromZero);
    }
}