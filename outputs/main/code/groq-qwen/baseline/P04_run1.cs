public static class Solution
{
    public static double AverageDamage(List<int> hits)
    {
        if (hits == null || hits.Count == 0)
            return 0.0;

        // Use double accumulation to avoid overflow with large int values
        double sum = 0.0;
        foreach (int hit in hits)
        {
            sum += (double)hit;
        }

        return sum / hits.Count;
    }
}