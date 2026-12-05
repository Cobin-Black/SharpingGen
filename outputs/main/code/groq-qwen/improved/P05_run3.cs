using System;

public static class Solution
{
    public static float DeltaAngle(float current, float target)
    {
        // Normalize the difference into (-180, 180]
        float diff = (target - current) % 360f;

        if (diff > 180f)
            diff -= 360f;
        else if (diff <= -180f)
            diff += 360f;

        return diff;
    }
}