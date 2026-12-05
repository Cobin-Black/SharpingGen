using System;

public static class Solution
{
    public static float Lerp(float a, float b, float t)
    {
        // Clamp t to the range [0.0, 1.0]
        if (t < 0f)
        {
            t = 0f;
        }
        else if (t > 1f)
        {
            t = 1f;
        }

        // Linearly interpolate between a and b
        return a + (b - a) * t;
    }
}