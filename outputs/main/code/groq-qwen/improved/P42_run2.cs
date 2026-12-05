using System;

public static class Solution
{
    public static int AddScore(int score, int points)
    {
        long sum = (long)score + (long)points;
        if (sum > int.MaxValue) return int.MaxValue;
        if (sum < int.MinValue) return int.MinValue;
        return (int)sum;
    }
}