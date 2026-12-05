public static class Solution
{
    public static double AverageDamage(List<int> hits)
    {
        if (hits == null || hits.Count == 0)
            return 0;

        double sum = 0;
        for (int i = 0; i < hits.Count; i++)
        {
            sum += hits[i];
        }
        return sum / hits.Count;
    }
}