using System;

public static class Solution
{
    public static bool CircleRectOverlap(float cx, float cy, float radius, float rx, float ry, float rw, float rh)
    {
        // Clamp circle center to the rectangle to find the closest point.
        float closestX = Math.Max(rx, Math.Min(cx, rx + rw));
        float closestY = Math.Max(ry, Math.Min(cy, ry + rh));

        float dx = cx - closestX;
        float dy = cy - closestY;

        // Squared distance to the closest point compared to squared radius (inclusive: touching counts).
        return dx * dx + dy * dy <= radius * radius;
    }
}