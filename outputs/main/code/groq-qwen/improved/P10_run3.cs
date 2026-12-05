using System;

public static class Solution
{
    public static int LevelFromXp(long totalXp)
    {
        if (totalXp < 0) throw new ArgumentOutOfRangeException(nameof(totalXp));

        // Reaching level L (from starting level 1) costs 100 * (1 + 2 + ... + (L-1)) = 50 * (L-1) * L
        // Solve 50*(L-1)*L <= totalXp for the largest integer L.
        // (L-1)*L <= totalXp / 50
        // Using the quadratic formula on L^2 - L - (totalXp/50) <= 0:
        // L <= (1 + sqrt(1 + 4 * totalXp / 50)) / 2
        //
        // To avoid floating-point inaccuracies for large values, we can also
        // solve it exactly using integer arithmetic. However, since we are asked
        // for a small utility, the floating-point approach with a correction step is
        // robust and concise.

        long n = totalXp / 50; // (L-1)*L <= n
        // L = (1 + sqrt(1 + 4n)) / 2
        // We need to find the largest integer L such that L*(L-1) <= n.

        // Start with an estimate using floating point.
        double discriminant = 1 + 4.0 * n;
        long estimate = (long)((1 + Math.Sqrt(discriminant)) / 2.0);

        // Correction: ensure estimate*(estimate-1) <= n, and that (estimate+1)*estimate > n.
        // Because of floating point, estimate might be off by 1.
        while (estimate > 0 && estimate * (estimate - 1) > n)
        {
            estimate--;
        }
        while ((estimate + 1) * estimate <= n)
        {
            estimate++;
        }

        return (int)estimate + 1;
    }
}