public static class Solution
{
    public static float Lerp(float a, float b, float t)
    {
        // Clamp t to [0, 1]
        if (t < 0f)
            t = 0f;
        else if (t > 1f)
            t = 1f;

        return a + (b - a) * t;
    }
}