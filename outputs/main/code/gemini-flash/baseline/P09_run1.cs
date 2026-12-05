using System;

public static class Solution
{
    public static bool CircleRectOverlap(float cx, float cy, float radius, float rx, float ry, float rw, float rh)
    {
        // Find the closest point on/inside the rectangle to the circle's center
        float closestX = cx < rx ? rx : (cx > rx + rw ? rx + rw : cx);
        float closestY = cy < ry ? ry : (cy > ry + rh ? ry + rh : cy);

        // Calculate the vector from the circle's center to this closest point
        float dx = cx - closestX;
        float dy = cy - closestY;

        // Check if the squared distance to the closest point is less than or equal to the squared radius
        return (dx * dx + dy * dy) <= (radius * radius);
    }
}