using System;

public static class Solution
{
    public static int FindInsertIndex(int[] scoresDescending, int newScore)
    {
        if (scoresDescending == null || scoresDescending.Length == 0) return 0;

        int lo = 0, hi = scoresDescending.Length;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (scoresDescending[mid] > newScore)
                lo = mid + 1;   // newScore belongs below this element
            else
                hi = mid;       // equal or lower: keep searching left, but stop at the first non-greater
        }
        return lo;
    }
}