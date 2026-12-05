using System;

public static class Solution
{
    public static (double newA, double newB) UpdateElo(double ratingA, double ratingB, double scoreA, double k = 32)
    {
        // Validate scoreA (must be 0, 0.5, or 1)
        if (scoreA != 0.0 && scoreA != 0.5 && scoreA != 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(scoreA), "scoreA must be 0, 0.5, or 1.");
        }

        // Calculate expected score for A
        double expectedA = 1.0 / (1.0 + Math.Pow(10.0, (ratingB - ratingA) / 400.0));
        
        // B's actual score and expected score
        double scoreB = 1.0 - scoreA;
        double expectedB = 1.0 - expectedA;

        // Calculate new ratings
        double newA = ratingA + k * (scoreA - expectedA);
        double newB = ratingB + k * (scoreB - expectedB);

        return (newA, newB);
    }
}