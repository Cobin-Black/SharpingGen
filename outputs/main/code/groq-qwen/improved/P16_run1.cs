using System;

public static class Solution
{
    public static int HexDistance(int q1, int r1, int q2, int r2)
    {
        // Axial distance: convert to cube coordinates (x, y, z) with x + y + z = 0.
        // In axial (q, r): x = q, z = r, y = -q - r.
        // Distance = max(|dx|, |dy|, |dz|).
        int dx = q1 - q2;
        int dz = r1 - r2;
        int dy = -dx - dz;
        return Math.Max(Math.Abs(dx), Math.Max(Math.Abs(dy), Math.Abs(dz)));
    }
}