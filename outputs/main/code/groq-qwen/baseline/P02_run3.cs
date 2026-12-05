using System;

public static class Solution
{
    public static float Lerp(float a, float b, float t)
    {
        // Clamp t to [0, 1]
        t = Math.Max(0f, Math.Min(1f, t));
        // Linear interpolation
        return a + (b - a) * t;
    }
}