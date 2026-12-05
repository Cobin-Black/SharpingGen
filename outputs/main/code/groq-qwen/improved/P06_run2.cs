using System;

public static class Solution
{
    public static float MoveTowards(float current, float target, float maxDelta)
    {
        float delta = target - current;
        if (delta > maxDelta) delta = maxDelta;
        else if (delta < -maxDelta) delta = -maxDelta;
        return current + delta;
    }
}