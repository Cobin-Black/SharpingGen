using System;

public static class Solution
{
    public static float DeltaAngle(float current, float target)
    {
        // Normalize the difference to (-180, 180]
        float d = target - current;
        d = ((d % 360f) + 540f) % 360f - 180f;
        return d;
    }
}