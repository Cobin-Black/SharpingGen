public static class Solution
{
    public static int HealthPercent(int current, int max)
    {
        // When max is not positive, there is no meaningful bar to display; treat as 0%.
        if (max <= 0) return 0;

        // Clamp current into [0, max] so the bar never goes below empty or above full.
        int clamped = current;
        if (clamped < 0) clamped = 0;
        if (clamped > max) clamped = max;

        // Use long for the intermediate product to avoid int overflow before dividing.
        long numerator = (long)clamped * 100L;
        return (int)(numerator / max);
    }
}