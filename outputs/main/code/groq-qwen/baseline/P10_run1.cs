using System;

public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalXp), "XP cannot be negative.");
        }

        // Total XP to reach level L (starting from level 1 with 0 XP):
        // To go from level 1 to level 2: 100 * 1
        // To go from level 2 to level 3: 100 * 2
        // ...
        // To go from level (L-1) to level L: 100 * (L-1)
        // Total XP to reach level L = 100 * (1 + 2 + ... + (L-1)) = 100 * (L-1) * L / 2
        
        // We need to find the largest L such that 100 * (L-1) * L / 2 <= totalXp
        // i.e., (L-1) * L <= totalXp * 2 / 100 = totalXp / 50
        
        // Let's solve for L. Let n = L - 1, then n * (n + 1) <= totalXp / 50
        // But we need to be careful with integer division. Let's work with the inequality:
        // 100 * n * (n + 1) / 2 <= totalXp
        // 50 * n * (n + 1) <= totalXp
        // n * (n + 1) <= totalXp / 50
        
        // Since totalXp is a long, and we want to avoid floating point issues, let's use binary search.
        
        if (totalXp == 0)
        {
            return 1;
        }
        
        // Binary search for the level
        // We need to find the maximum L such that 50 * (L-1) * L <= totalXp
        // Let n = L - 1, so we need 50 * n * (n+1) <= totalXp
        // n is at least 0 (level 1), and can be large.
        
        // Upper bound: n * (n+1) <= totalXp / 50, so n is roughly sqrt(totalXp / 50)
        // Let's set a high enough upper bound.
        
        long low = 0; // n = 0 corresponds to level 1
        long high = 1;
        
        // Expand high until 50 * high * (high + 1) > totalXp
        while (50 * high * (high + 1) <= totalXp)
        {
            high *= 2;
        }
        
        // Now binary search in [low, high]
        long bestN = 0;
        while (low <= high)
        {
            long mid = low + (high - low) / 2;
            // Check if 50 * mid * (mid + 1) <= totalXp
            // Be careful of overflow: mid can be up to ~sqrt(totalXp/50), which for long totalXp
            // could be up to sqrt(9.2e18 / 50) ≈ sqrt(1.84e17) ≈ 4.3e8, so mid*(mid+1) is up to ~1.84e17,
            // times 50 is ~9.2e18, which fits in a long (max ~9.2e18). So it should be fine.
            long required = 50 * mid * (mid + 1);
            if (required <= totalXp)
            {
                bestN = mid;
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }
        
        return (int)(bestN + 1); // Level = n + 1
    }
}