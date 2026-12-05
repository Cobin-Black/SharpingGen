using System;

public static class Solution
{
    public static bool CircleRectOverlap(float cx, float cy, float radius, float rx, float ry, float rw, float rh)
    {
        if (radius < 0) throw new ArgumentOutOfRangeException(nameof(radius));
        if (rw < 0) throw new ArgumentOutOfRangeException(nameof(rw));
        if (rh < 0) throw new ArgumentOutOfRangeException(nameof(rh));

        // Clamp circle center to the rectangle to find the nearest point.
        float nearestX = Math.Max(rx, Math.Min(cx, rx + rw));
        float nearestY = Math.Max(ry, Math.Min(cy, ry + rh));

        float dx = cx - nearestX;
        float dy = cy - nearestY;

        return dx * dx + dy * dy <= radius * radius;
    }
}