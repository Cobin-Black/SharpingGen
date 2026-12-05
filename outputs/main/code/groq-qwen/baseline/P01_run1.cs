public static class Solution
{
    public static int ClampHealth(int current, int delta, int max)
    {
        int newHealth = current + delta;
        if (newHealth < 0)
            return 0;
        if (newHealth > max)
            return max;
        return newHealth;
    }
}