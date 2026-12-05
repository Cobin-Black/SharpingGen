public static class Solution
{
    public static int HexDistance(int q1, int r1, int q2, int r2)
    {
        int dq = q2 - q1;
        int dr = r2 - r1;
        // In axial coordinates, the hex distance is (|dq| + |dr| + |dq + dr|) / 2
        int drz = -dq - dr;
        int dz = -drz;
        
        // Alternatively, the standard formula:
        // distance = (|dq| + |dr| + |dq + dr|) / 2
        return (Math.Abs(dq) + Math.Abs(dr) + Math.Abs(dq + dr)) / 2;
    }
}