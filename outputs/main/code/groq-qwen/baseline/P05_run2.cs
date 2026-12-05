public static class Solution
{
    public static float DeltaAngle(float current, float target)
    {
        // Compute the difference
        float diff = target - current;

        // Normalize diff to the range (-180, 180]
        // We want the shortest signed rotation.
        // Add or subtract multiples of 360 to bring diff into range.

        // First, normalize to [0, 360)
        diff = diff % 360.0f;
        if (diff < 0)
        {
            diff += 360.0f;
        }

        // Now diff is in [0, 360). If diff > 180, subtract 360 to get into (-180, 0]
        if (diff > 180.0f)
        {
            diff -= 360.0f;
        }

        // Now diff is in (-180, 180].
        // But we need to handle the case where diff is exactly -180? 
        // The spec says exactly opposite angles return 180.
        // If diff is -180, we should return 180.
        if (diff <= -180.0f)
        {
            diff = 180.0f;
        }

        return diff;
    }
}