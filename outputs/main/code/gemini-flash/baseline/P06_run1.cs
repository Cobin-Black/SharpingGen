using System;

public static class Solution
{
    public static float MoveTowards(float current, float target, float maxDelta)
    {
        if (target > current)
        {
            float next = current + maxDelta;
            return next >= target ? target : next;
        }
        else
        {
            float next = current - maxDelta;
            return next <= target ? target : next;
        }
    }
}