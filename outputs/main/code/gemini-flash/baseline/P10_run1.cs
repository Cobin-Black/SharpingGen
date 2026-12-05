using System;

public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalXp), "Total XP cannot be negative.");
        }

        // The total XP required for level L is 50 * L * (L - 1).
        // To find L given totalXp:
        // 50 * (L^2 - L) <= totalXp
        // L^2 - L <= totalXp / 50
        // Multiplying by 4 and completing the square:
        // (2L - 1)^2 <= 4 * (totalXp / 50) + 1
        long y = totalXp / 50;
        long n = 4 * y + 1;
        long sqrtN = IntegerSqrt(n);

        long level = (1 + sqrtN) / 2;
        return (int)level;
    }

    private static long IntegerSqrt(long n)
    {
        if (n <= 0) return 0;
        long r = (long)Math.Sqrt(n);
        
        // Adjust for potential floating-point precision inaccuracies
        while ((r + 1) * (r + 1) <= n) r++;
        while (r * r > n) r--;
        
        return r;
    }
}