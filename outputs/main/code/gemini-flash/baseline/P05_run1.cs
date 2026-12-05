public static class Solution
{
    public static float DeltaAngle(float current, float target)
    {
        // Use double precision for intermediate calculations to avoid floating-point loss
        double diff = ((double)target - (double)current) % 360.0;

        // Wrap the difference into the (-180, 180] range
        if (diff <= -180.0)
        {
            diff += 360.0;
        }
        else if (diff > 180.0)
        {
            diff -= 360.0;
        }

        return (float)diff;
    }
}