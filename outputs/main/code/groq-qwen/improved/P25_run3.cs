using System;

public static class Solution
{
    public static int FindInsertIndex(int[] scoresDescending, int newScore)
    {
        if (scoresDescending == null || scoresDescending.Length == 0) return 0;

        int lo = 0, hi = scoresDescending.Length;   // invariant: answer in [lo, hi)
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (scoresDescending[mid] > newScore) lo = mid + 1;   // new score goes after strictly higher scores
            else hi = mid;                                        // equal or lower: insert at/ before mid
        }
        return lo;
    }
}