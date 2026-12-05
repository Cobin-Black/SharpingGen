using System;

public static class Solution
{
    public static int FindInsertIndex(int[] scoresDescending, int newScore)
    {
        if (scoresDescending == null || scoresDescending.Length == 0) return 0;

        int index = 0;
        while (index < scoresDescending.Length && scoresDescending[index] >= newScore)
        {
            index++;   // skip scores >= newScore so equal scores keep their (earlier) rank
        }
        return index;
    }
}