using System;

public static class Solution
{
    public static int HexDistance(int q1, int r1, int q2, int r2)
    {
        long dq = (long)q2 - q1;
        long dr = (long)r2 - r1;
        long ds = -dq - dr;

        long distance = (Math.Abs(dq) + Math.Abs(dr) + Math.Abs(ds)) / 2;
        return (int)distance;
    }
}