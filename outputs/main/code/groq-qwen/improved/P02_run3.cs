using System;

public static class Solution
{
    public static float Lerp(float a, float b, float t)
    {
        if (float.IsNaN(t)) t = 0f;   // clamp NaN to 0 to avoid propagation
        if (float.IsNaN(a)) a = 0f;
        if (float.IsNaN(b)) b = 0f;

        if (t < 0f) t = 0f;
        else if (t > 1f) t = 1f;

        return a + (b - a) * t;
    }
}