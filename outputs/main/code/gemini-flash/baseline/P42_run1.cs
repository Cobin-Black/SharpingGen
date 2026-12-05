public static class Solution
{
    public static int AddScore(int score, int points)
    {
        // Cast score to long to prevent 32-bit overflow during addition
        long sum = (long)score + points;

        if (sum > int.MaxValue)
        {
            return int.MaxValue;
        }
        
        if (sum < int.MinValue)
        {
            return int.MinValue;
        }

        return (int)sum;
    }
}