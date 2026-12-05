using System;

public static class Solution
{
    public static bool CircleRectOverlap(float cx, float cy, float radius, float rx, float ry, float rw, float rh)
    {
        // Degenerate cases: a zero/negative radius circle is a point; a
        // zero/negative width/height rectangle is degenerate (no area).
        // Treat any non-positive dimension as "no overlap" (except a point
        // inside a valid rectangle, which is handled naturally below).
        if (radius < 0) radius = 0;   // clamp just in case
        if (rw <= 0 || rh <= 0) return false;

        // Clamp the circle center to the rectangle to find the nearest point.
        float nearestX = Math.Max(rx, Math.Min(cx, rx + rw));
        float nearestY = Math.Max(ry, Math.Min(cy, ry + rh));

        float dx = cx - nearestX;
        float dy = cy - nearestY;

        // Touching exactly at the edge counts as overlapping (inclusive).
        return dx * dx + dy * dy <= radius * radius;
    }
}