public static class Solution
{
    public static bool CircleRectOverlap(float cx, float cy, float radius, float rx, float ry, float rw, float rh)
    {
        // Find the closest point on the rectangle to the circle's center
        float closestX = Math.Max(rx, Math.Min(cx, rx + rw));
        float closestY = Math.Max(ry, Math.Min(cy, ry + rh));

        float dx = cx - closestX;
        float dy = cy - closestY;

        // Check if the distance squared is less than or equal to radius squared
        return (dx * dx + dy * dy) <= (radius * radius);
    }
}