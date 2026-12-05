public static class Solution
{
    public static bool CircleRectOverlap(float cx, float cy, float radius, float rx, float ry, float rw, float rh)
    {
        // Find the closest point on the rectangle to the circle's center
        float closestX = Math.Max(rx, Math.Min(cx, rx + rw));
        float closestY = Math.Max(ry, Math.Min(cy, ry + rh));

        // Calculate the distance between the circle's center and the closest point
        float dx = cx - closestX;
        float dy = cy - closestY;
        float distanceSquared = dx * dx + dy * dy;

        // Check if the distance is less than or equal to the radius (touching counts as overlapping)
        return distanceSquared <= radius * radius;
    }
}