public static class Solution
{
    public static int FindInsertIndex(int[] scoresDescending, int newScore)
    {
        if (scoresDescending == null || scoresDescending.Length == 0)
        {
            return 0;
        }

        int left = 0;
        int right = scoresDescending.Length;

        // Binary search to find the index of the first element strictly smaller than newScore
        while (left < right)
        {
            int mid = left + (right - left) / 2;

            if (scoresDescending[mid] >= newScore)
            {
                // Equal or higher scores come before newScore
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left;
    }
}