using System;

public static class Solution
{
    public static (double newA, double newB) UpdateElo(double ratingA, double ratingB, double scoreA, double k = 32)
    {
        if (scoreA != 0.0 && scoreA != 0.5 && scoreA != 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(scoreA), "scoreA must be 0, 0.5, or 1.");
        }

        double expectedA = 1.0 / (1.0 + Math.Pow(10.0, (ratingB - ratingA) / 400.0));
        double expectedB = 1.0 - expectedA;
        double scoreB = 1.0 - scoreA;

        double newA = ratingA + k * (scoreA - expectedA);
        double newB = ratingB + k * (scoreB - expectedB);

        return (newA, newB);
    }
}