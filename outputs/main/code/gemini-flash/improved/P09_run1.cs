using System;

public static class Solution
{
    public static bool CircleRectOverlap(float cx, float cy, float radius, float rx, float ry, float rw, float rh)
    {
        if (radius < 0 || rw < 0 || rh < 0) return false;

        // Find the point on/in the rectangle closest to the circle center
        float closestX = Math.Clamp(cx, rx, rx + rw);
        float closestY = Math.Clamp(cy, ry, ry + rh);

        // Distance squared between circle center and closest point
        float dx = cx - closestX;
        float dy = cy - closestY;

        return (dx * dx + dy * dy) <= (radius * radius);
    }
}