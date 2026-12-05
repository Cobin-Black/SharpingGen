using System;

public static class Solution
{
    public static int AddScore(int score, int points)
    {
        // Check for overflow
        if (points > 0)
        {
            // If adding a positive number would exceed int.MaxValue
            if (score > int.MaxValue - points)
            {
                return int.MaxValue;
            }
        }
        else if (points < 0)
        {
            // If adding a negative number would go below int.MinValue
            if (score < int.MinValue - points)
            {
                return int.MinValue;
            }
        }
        
        return score + points;
    }
}