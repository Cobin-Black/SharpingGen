using System;

public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0) throw new ArgumentOutOfRangeException(nameof(totalXp));

        // Let n = level - 1 (number of level-ups completed).
        // Total XP to reach level (n+1) is 100 * (1 + 2 + ... + n) = 50 * n * (n + 1).
        // Find the largest n >= 0 such that 50 * n * (n + 1) <= totalXp.
        // Solve n^2 + n - 2*totalXp/50 <= 0  =>  n <= (-1 + sqrt(1 + 4*totalXp/50)) / 2.

        double t = (double)totalXp / 50.0;
        double n = (-1.0 + Math.Sqrt(1.0 + 4.0 * t)) / 2.0;

        long level = (long)Math.Floor(n) + 1;

        // Guard against floating-point edge cases: ensure we don't over-count.
        while (50L * (level - 1) * level > totalXp)
            level--;
        while (50L * level * (level + 1) <= totalXp)
            level++;

        return (int)level;
    }
}