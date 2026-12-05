public static class Solution
{
    public static int HealthPercent(int current, int max)
    {
        if (max <= 0)
            return 0;
        
        if (current <= 0)
            return 0;
        
        if (current >= max)
            return 100;
        
        return (int)(current * 100.0 / max);
    }
}