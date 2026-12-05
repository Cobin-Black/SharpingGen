public static class Solution
{
    public static int AddScore(int score, int points)
    {
        long result = (long)score + (long)points;
        if (result > int.MaxValue)
            return int.MaxValue;
        if (result < int.MinValue)
            return int.MinValue;
        return (int)result;
    }
}