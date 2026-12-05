public static class Solution
{
    public static float MoveTowards(float current, float target, float maxDelta)
    {
        float diff = target - current;
        float absDiff = Math.Abs(diff);
        
        if (absDiff <= maxDelta)
        {
            return target;
        }
        
        return current + Math.Sign(diff) * maxDelta;
    }
}