using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<(int x, int y)> GetNeighbors4(int x, int y, int width, int height)
    {
        var result = new List<(int x, int y)>();
        if (x < 0 || x >= width || y < 0 || y >= height) return result;

        // up
        if (y - 1 >= 0) result.Add((x, y - 1));
        // right
        if (x + 1 < width) result.Add((x + 1, y));
        // down
        if (y + 1 < height) result.Add((x, y + 1));
        // left
        if (x - 1 >= 0) result.Add((x - 1, y));

        return result;
    }
}