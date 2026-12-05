public static class Solution
{
    public static float InverseLerp(float a, float b, float value)
    {
        if (a == b)
        {
            return 0f;
        }

        float t = (value - a) / (b - a);
        
        // Clamp to [0, 1]
        if (t < 0f)
        {
            t = 0f;
        }
        else if (t > 1f)
        {
            t = 1f;
        }

        return t;
    }
}