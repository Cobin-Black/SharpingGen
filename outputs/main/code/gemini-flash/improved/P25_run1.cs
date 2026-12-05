using System;

public static class Solution
{
    public static int FindInsertIndex(int[] scoresDescending, int newScore)
    {
        if (scoresDescending == null || scoresDescending.Length == 0)
        {
            return 0;
        }

        int low = 0;
        int high = scoresDescending.Length;

        while (low < high)
        {
            int mid = low + (high - low) / 2;
            if (scoresDescending[mid] >= newScore)
            {
                low = mid + 1;
            }
            else
            {
                high = mid;
            }
        }

        return low;
    }
}