using System;

public static class Solution
{
    public static float Lerp(float a, float b, float t)
    {
        float clampedT = Math.Clamp(t, 0f, 1f);
        return a + (b - a) * clampedT;
    }
}