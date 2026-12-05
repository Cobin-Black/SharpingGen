public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalXp), "XP cannot be negative.");
        }

        // To reach level L, the total XP needed is:
        // 100 * (1 + 2 + ... + (L-1)) = 100 * (L-1) * L / 2
        // We need to find the largest L such that 100 * (L-1) * L / 2 <= totalXp
        
        // Solve: 100 * (L-1) * L / 2 <= totalXp
        // => (L-1) * L <= 2 * totalXp / 100 = totalXp / 50
        // L^2 - L - totalXp/50 <= 0
        
        // Using binary search to avoid floating point issues
        long xp = totalXp;
        
        // The level grows roughly as sqrt(xp * 2 / 100) = sqrt(xp/50)
        // For very large xp, level could be large. Let's use binary search.
        
        // Find the maximum level such that the required XP to reach that level is <= totalXp
        // Required XP to reach level L is: 100 * (L-1) * L / 2
        
        // Lower bound: level 1 (requires 0 XP)
        // Upper bound: we can estimate. If L is large, 100 * L^2 / 2 <= xp => L <= sqrt(2*xp/100)
        // To be safe, let's use a generous upper bound.
        
        long low = 1;
        long high = 1;
        
        // Find a suitable upper bound
        // We know that for level L, required XP = 50 * L * (L - 1)
        // So 50 * L * (L-1) <= xp
        // For xp = 0, level = 1
        // For large xp, L is approximately sqrt(xp/50) + 0.5
        
        if (xp == 0)
        {
            return 1;
        }
        
        // Compute an upper bound
        // L^2 * 50 <= xp + 25*L (approximately)
        // L <= sqrt(xp/50 + something)
        // Let's just double high until we're past the answer
        high = 1;
        while (RequiredXpForLevel(high) <= xp)
        {
            if (high > long.MaxValue / 2)
            {
                break;
            }
            high *= 2;
        }
        
        // Now binary search between low and high
        // We want the largest L such that RequiredXpForLevel(L) <= xp
        // Note: RequiredXpForLevel(1) = 0
        // We're looking for the level the player is at, which means they have enough XP for that level but not the next.
        // Actually, let me re-read: "Given the player's total XP, return their current level."
        // If totalXp = 0, level = 1
        // If totalXp = 99, level = 1 (not enough for level 2 which costs 100)
        // If totalXp = 100, level = 2 (enough for level 2)
        // If totalXp = 299, level = 2 (not enough for level 3 which needs 300 total)
        // If totalXp = 300, level = 3
        
        // So the level is the largest L such that TotalXpToReachLevel(L) <= totalXp
        // where TotalXpToReachLevel(L) = 100 * (L-1) * L / 2
        
        long left = 1;
        long right = high;
        long result = 1;
        
        while (left <= right)
        {
            long mid = left + (right - left) / 2;
            long required = RequiredXpForLevel(mid);
            if (required <= xp)
            {
                result = mid;
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }
        
        return (int)result;
    }
    
    private static long RequiredXpForLevel(long level)
    {
        // Total XP needed to reach 'level' from level 1
        // = 100 * (1 + 2 + ... + (level-1))
        // = 100 * (level-1) * level / 2
        // = 50 * (level-1) * level
        if (level <= 1)
        {
            return 0;
        }
        // 50 * (level-1) * level
        // Be careful with overflow, but since we're using long and the input is long,
        // we should be fine for reasonable values.
        return 50L * (level - 1) * level;
    }
}