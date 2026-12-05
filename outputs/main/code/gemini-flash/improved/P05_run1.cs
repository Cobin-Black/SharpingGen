using System;

public static class Solution
{
    public static float DeltaAngle(float current, float target)
    {
        float diff = (target - current) % 360f;
        if (diff < 0f)
        {
            diff += 360f;
        }
        if (diff > 180f)
        {
            diff -= 360f;
        }
        return diff;
    }
}