using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<(int x, int y)> GetNeighbors4(int x, int y, int width, int height)
    {
        var result = new List<(int x, int y)>();

        (int nx, int ny)[] candidates = new (int, int)[]
        {
            (x, y - 1), // up
            (x + 1, y), // right
            (x, y + 1), // down
            (x - 1, y)  // left
        };

        foreach (var (nx, ny) in candidates)
        {
            if (nx >= 0 && nx < width && ny >= 0 && ny < height)
            {
                result.Add((nx, ny));
            }
        }

        return result;
    }
}