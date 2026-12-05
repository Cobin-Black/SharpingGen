public static class Solution
{
    public static int ClampHealth(int current, int delta, int max)
    {
        long sum = (long)current + (long)delta;   // long avoids int overflow
        if (sum < 0) return 0;
        if (sum > max) return max;
        return (int)sum;
    }
}