using System;

public static class Solution
{
    public static int HexDistance(int q1, int r1, int q2, int r2)
    {
        int dq = q2 - q1, dr = r2 - r1;
        // axial distance = (|dq| + |dr| + |dq + dr|) / 2
        return (Math.Abs(dq) + Math.Abs(dr) + Math.Abs(dq + dr)) / 2;
    }
}