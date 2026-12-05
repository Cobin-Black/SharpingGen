public static class Solution
{
    public static float MoveTowards(float current, float target, float maxDelta)
    {
        float delta = target - current;
        
        if (delta > maxDelta)
        {
            return current + maxDelta;
        }
        else if (delta < -maxDelta)
        {
            return current - maxDelta;
        }
        else
        {
            return target;
        }
    }
}