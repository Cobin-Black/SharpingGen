public static class Solution
{
    public static float MoveTowards(float current, float target, float maxDelta)
    {
        float delta = target - current;
        if (delta > maxDelta)
        {
            current += maxDelta;
        }
        else if (delta < -maxDelta)
        {
            current -= maxDelta;
        }
        else
        {
            current = target;
        }
        return current;
    }
}