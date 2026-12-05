public static class Solution
{
    public static List<int> TopScores(List<int> scores, int n)
    {
        if (n <= 0 || scores == null || scores.Count == 0)
        {
            return new List<int>();
        }

        // Sort scores in descending order and take the top n
        var sorted = scores.OrderByDescending(s => s).Take(n).ToList();
        return sorted;
    }
}