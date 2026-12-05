public static class Solution
{
    public static (double newA, double newB) UpdateElo(double ratingA, double ratingB, double scoreA, double k = 32)
    {
        // Validate scoreA: must be 0, 0.5, or 1
        if (scoreA != 0 && scoreA != 0.5 && scoreA != 1)
        {
            throw new ArgumentOutOfRangeException(nameof(scoreA), "scoreA must be 0, 0.5, or 1.");
        }

        // Calculate expected score for A
        double expectedA = 1.0 / (1.0 + Math.Pow(10.0, (ratingB - ratingA) / 400.0));
        double expectedB = 1.0 - expectedA;

        // Actual scores
        double actualA = scoreA;
        double actualB = 1.0 - scoreA;

        // Update ratings
        double newA = ratingA + k * (actualA - expectedA);
        double newB = ratingB + k * (actualB - expectedB);

        return (newA, newB);
    }
}