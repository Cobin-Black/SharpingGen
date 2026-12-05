public static class Solution
{
    public static int HealthPercent(int current, int max)
    {
        if (max <= 0)
            return 0;
        
        int percent = (current * 100) / max;
        
        // Clamp to 0-100 range
        if (percent < 0)
            percent = 0;
        if (percent > 100)
            percent = 100;
        
        return percent;
    }
}