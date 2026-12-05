public static class Solution
{
    public static List<int> TopScores(List<int> scores, int n)
    {
        if (scores == null || scores.Count == 0 || n <= 0)
            return new List<int>();

        // Sort in descending order and take top n
        var sorted = scores.OrderByDescending(x => x).Take(n).ToList();
        return sorted;
    }
}