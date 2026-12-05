using System;

public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0) throw new ArgumentOutOfRangeException(nameof(totalXp));

        // Total XP to reach level N (from level 1) = 100 * (N-1) * N / 2.
        // Find the largest N such that 100 * (N-1) * N / 2 <= totalXp.
        // Use a binary search over N to avoid overflow and floating-point issues.
        long xp = totalXp;

        // Upper bound: solve 100 * (N-1) * N / 2 <= xp  =>  N^2 ~ 2*xp/100.
        // Start with a generous upper bound using sqrt.
        long lo = 1;
        long hi = 1;
        while (Cost(hi) <= xp)
        {
            hi *= 2;
        }

        while (lo < hi)
        {
            long mid = lo + (hi - lo + 1) / 2;
            if (Cost(mid) <= xp)
            {
                lo = mid;
            }
            else
            {
                hi = mid - 1;
            }
        }
        return (int)lo;
    }

    // Total XP needed to reach level n (i.e., to be at level n), starting from level 1.
    // Sum_{L=1}^{n-1} 100*L = 100 * (n-1) * n / 2.
    private static long Cost(long n)
    {
        // 100 * (n-1) * n / 2 = 50 * (n-1) * n
        return 50L * (n - 1) * n;
    }
}