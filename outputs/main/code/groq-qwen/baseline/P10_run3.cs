using System;

public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalXp), "XP cannot be negative.");
        }

        // Total XP needed to reach level L (from level 1) is:
        // sum_{i=1}^{L-1} 100 * i = 100 * (L-1) * L / 2
        // We need to find the largest L such that 100 * (L-1) * L / 2 <= totalXp

        // Let n = L - 1, so we need 100 * n * (n + 1) / 2 <= totalXp
        // => n * (n + 1) <= 2 * totalXp / 100 = totalXp / 50

        // Solve for n: n^2 + n - totalXp/50 <= 0
        // n = (-1 + sqrt(1 + 4 * totalXp / 50)) / 2

        // We need to be careful with integer arithmetic. Let's use a binary search or direct formula.

        // Using the quadratic formula with long arithmetic:
        // We need the largest integer n >= 0 such that n*(n+1) <= totalXp / 50
        // But totalXp / 50 might not be integer, so let's work with:
        // n*(n+1) * 50 <= totalXp * 1  =>  n*(n+1) <= totalXp / 50  (but we need exact comparison)

        // Better: n*(n+1) * 50 <= totalXp
        // Since 50 * n * (n+1) <= totalXp

        // Let's use binary search for robustness, or compute directly.

        // Direct approach:
        // 50n^2 + 50n <= totalXp
        // n^2 + n <= totalXp / 50
        // n = floor((-1 + sqrt(1 + 4*(totalXp/50))) / 2)

        // To avoid floating point issues, let's use binary search.

        long target = totalXp;
        // We want the largest n such that 50 * n * (n + 1) <= target
        // n can be at most around sqrt(target/50) which for long max is about sqrt(9.2e18/50) ~ 4.3e8

        long low = 0;
        long high = 1000000000; // safe upper bound

        while (low < high)
        {
            long mid = (low + high + 1) / 2;
            // Check if 50 * mid * (mid + 1) <= target
            // To avoid overflow, we can check: mid * (mid + 1) <= target / 50
            // But target / 50 might lose precision. Let's check: 50 * mid * (mid+1) <= target
            // mid is at most 1e9, so mid*(mid+1) is at most ~1e18, times 50 is 5e19 which overflows long.
            // So we need to be careful.

            // Check: mid * (mid + 1) <= target / 50
            // But target / 50 is integer division. Let's use:
            // 50 * mid * (mid + 1) <= target
            // Equivalent to: mid * (mid + 1) <= target / 50  (if target is divisible by 50)
            // More precisely: mid * (mid + 1) * 50 <= target

            // To avoid overflow, we can check:
            // mid <= target / (50 * (mid + 1))  but this is also tricky.

            // Alternative: use double for the check, given the range.
            // Or: since mid <= 1e9, mid*(mid+1) <= ~1e18, and 50 * 1e18 = 5e19 > long.MaxValue (~9.2e18)
            // So we need to check without overflow.

            // Check: mid * (mid + 1) <= target / 50
            // target / 50 is at most 9.2e18 / 50 = 1.84e17
            // mid*(mid+1) for mid=1e9 is ~1e18, which is less than 1.84e17? No, 1e18 > 1.84e17.
            // So for large mid, mid*(mid+1) might exceed target/50.

            // Let's just check: if mid > 0 and mid > target / (50 * (mid + 1)) then it's too big.
            // Actually: 50 * mid * (mid + 1) <= target
            // => mid * (mid + 1) <= target / 50

            // Compute target / 50 as a long.
            long threshold = target / 50;
            if (mid == 0 || mid <= threshold / (mid + 1))
            {
                low = mid;
            }
            else
            {
                high = mid - 1;
            }
        }

        // n = low, level = n + 1
        return (int)(low + 1);
    }
}