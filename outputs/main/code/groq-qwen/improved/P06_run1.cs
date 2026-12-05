using System;

public static class Solution
{
    public static float MoveTowards(float current, float target, float maxDelta)
    {
        if (maxDelta < 0) throw new ArgumentOutOfRangeException(nameof(maxDelta));
        float delta = target - current;
        if (delta > maxDelta) return current + maxDelta;
        if (delta < -maxDelta) return current - maxDelta;
        return target;
    }
}