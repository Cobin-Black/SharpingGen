using System;

public static class Solution
{
    public static float InverseLerp(float a, float b, float value)
    {
        // Avoid division by zero when range is empty
        if (a == b)
        {
            return 0.0f;
        }

        // Calculate interpolation factor t
        float t = (value - a) / (b - a);

        // Clamp t to the range [0, 1]
        if (t < 0.0f)
        {
            return 0.0f;
        }
        if (t > 1.0f)
        {
            return 1.0f;
        }

        return t;
    }
}