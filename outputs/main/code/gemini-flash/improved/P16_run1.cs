using System;

public static class Solution
{
    public static int HexDistance(int q1, int r1, int q2, int r2)
    {
        long dq = (long)q1 - q2;
        long dr = (long)r1 - r2;
        long ds = -dq - dr;
        return (int)((Math.Abs(dq) + Math.Abs(dr) + Math.Abs(ds)) / 2);
    }
}