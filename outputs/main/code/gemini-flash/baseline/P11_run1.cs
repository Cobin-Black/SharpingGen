using System.Collections.Generic;

public static class Solution
{
    public static List<(int x, int y)> GetNeighbors4(int x, int y, int width, int height)
    {
        var result = new List<(int x, int y)>();

        // Neighbor directions in order: Up, Right, Down, Left
        (int dx, int dy)[] directions = new[]
        {
            (0, -1), // Up
            (1, 0),  // Right
            (0, 1),  // Down
            (-1, 0)  // Left
        };

        foreach (var (dx, dy) in directions)
        {
            int nx = x + dx;
            int ny = y + dy;

            // Check if the neighbor is inside the grid boundaries
            if (nx >= 0 && nx < width && ny >= 0 && ny < height)
            {
                result.Add((nx, ny));
            }
        }

        return result;
    }
}