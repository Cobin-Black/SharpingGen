using System;

public static class Solution
{
    public static float InverseLerp(float a, float b, float value)
    {
        if (a == b) return 0f;
        float t = (value - a) / (b - a);
        if (t < 0f) return 0f;
        if (t > 1f) return 1f;
        return t;
    }
}