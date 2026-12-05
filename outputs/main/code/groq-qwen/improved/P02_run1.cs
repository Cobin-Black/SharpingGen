using System;

public static class Solution
{
    public static float Lerp(float a, float b, float t)
    {
        float clamped = t;
        if (clamped < 0f) clamped = 0f;
        else if (clamped > 1f) clamped = 1f;
        return a + (b - a) * clamped;
    }
}