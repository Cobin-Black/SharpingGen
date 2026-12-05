public static class Solution
{
    public static int FindInsertIndex(int[] scoresDescending, int newScore)
    {
        if (scoresDescending == null || scoresDescending.Length == 0)
            return 0;

        // We need to find the first index where scoresDescending[i] < newScore
        // Because if scores are equal, the new score goes AFTER them.
        // So we want the position where the new score would be inserted
        // such that all elements before it are >= newScore, and all elements after it are < newScore.
        
        // Binary search for the first element that is strictly less than newScore.
        // If no such element exists, return the length of the array.
        
        int left = 0;
        int right = scoresDescending.Length;
        
        while (left < right)
        {
            int mid = left + (right - left) / 2;
            if (scoresDescending[mid] >= newScore)
            {
                // This element is >= newScore, so the insertion point is after this.
                left = mid + 1;
            }
            else
            {
                // This element is < newScore, so the insertion point is at or before this.
                right = mid;
            }
        }
        
        return left;
    }
}