using System;

public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0) throw new ArgumentOutOfRangeException(nameof(totalXp));

        long low = 1;
        long high = 429496730;
        long level = 1;

        while (low <= high)
        {
            long mid = low + (high - low) / 2;
            ulong midU = (ulong)mid;
            ulong xpRequired = 50UL * midU * (midU - 1UL);

            if (xpRequired <= (ulong)totalXp)
            {
                level = mid;
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }

        return (int)level;
    }
}