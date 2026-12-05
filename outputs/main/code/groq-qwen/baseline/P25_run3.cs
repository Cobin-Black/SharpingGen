public static class Solution
{
    public static int FindInsertIndex(int[] scoresDescending, int newScore)
    {
        if (scoresDescending == null || scoresDescending.Length == 0)
            return 0;

        int left = 0;
        int right = scoresDescending.Length;

        // We want to find the first index where score <= newScore is violated,
        // i.e., the first index where score < newScore, because equal scores
        // should come before the new score.
        // 
        // scoresDescending is sorted from highest to lowest.
        // We need to insert newScore such that the array remains sorted descending.
        // Equal scores keep their rank, so newScore goes after all equal scores.
        //
        // So we're looking for the first index i such that scoresDescending[i] < newScore.
        // All elements before that index are >= newScore.
        //
        // Let's binary search for the first index where the value is strictly less than newScore.

        while (left < right)
        {
            int mid = left + (right - left) / 2;
            if (scoresDescending[mid] >= newScore)
            {
                // This element is >= newScore, so the insertion point is after this element
                left = mid + 1;
            }
            else
            {
                // This element is < newScore, so the insertion point is at or before this index
                right = mid;
            }
        }

        return left;
    }
}