public static class Solution
{
    public static int FindInsertIndex(int[] scoresDescending, int newScore)
    {
        if (scoresDescending == null || scoresDescending.Length == 0)
            return 0;

        int left = 0;
        int right = scoresDescending.Length;

        // We want to find the first index where score <= newScore is NOT true
        // Actually, we want to insert after all elements that are >= newScore.
        // So we're looking for the first index where scoresDescending[i] < newScore.
        // That index is where newScore should be inserted.

        // Binary search: find the first position where scoresDescending[pos] < newScore
        // If no such position exists, return scoresDescending.Length.

        while (left < right)
        {
            int mid = left + (right - left) / 2;
            if (scoresDescending[mid] >= newScore)
            {
                // This element is >= newScore, so we can still insert after it
                left = mid + 1;
            }
            else
            {
                // scoresDescending[mid] < newScore, so newScore should be inserted before this
                right = mid;
            }
        }

        return left;
    }
}