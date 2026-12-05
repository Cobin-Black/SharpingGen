public static class Solution
{
    public static int HexDistance(int q1, int r1, int q2, int r2)
    {
        int dq = q2 - q1;
        int dr = r2 - r1;
        int da = -dq - dr;
        return (Math.Abs(dq) + Math.Abs(dr) + Math.Abs(da)) / 2;
    }
}