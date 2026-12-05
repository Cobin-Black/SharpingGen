public static class Solution
{
    public static bool CircleRectOverlap(float cx, float cy, float radius, float rx, float ry, float rw, float rh)
    {
        // Find the closest point on the rectangle to the circle center
        // Clamp cx to [rx, rx + rw] and cy to [ry, ry + rh]
        float closestX = Math.Max(rx, Math.Min(cx, rx + rw));
        float closestY = Math.Max(ry, Math.Min(cy, ry + rh));

        // Calculate the distance between the circle center and the closest point
        float dx = cx - closestX;
        float dy = cy - closestY;
        float distanceSquared = dx * dx + dy * dy;

        // Check if the distance is less than or equal to the radius
        return distanceSquared <= radius * radius;
    }
}