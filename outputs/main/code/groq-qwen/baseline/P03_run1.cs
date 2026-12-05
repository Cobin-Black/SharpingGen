public static class Solution
{
    public static float InverseLerp(float a, float b, float value)
    {
        if (a == b)
        {
            return 0f;
        }

        float t = (value - a) / (b - a);
        return Math.Clamp(t, 0f, 1f);
    }
}