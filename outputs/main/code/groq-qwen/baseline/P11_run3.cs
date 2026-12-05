using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<(int x, int y)> GetNeighbors4(int x, int y, int width, int height)
    {
        var neighbors = new List<(int x, int y)>();
        
        // Up: (x, y-1)
        if (y - 1 >= 0)
        {
            neighbors.Add((x, y - 1));
        }
        
        // Right: (x+1, y)
        if (x + 1 < width)
        {
            neighbors.Add((x + 1, y));
        }
        
        // Down: (x, y+1)
        if (y + 1 < height)
        {
            neighbors.Add((x, y + 1));
        }
        
        // Left: (x-1, y)
        if (x - 1 >= 0)
        {
            neighbors.Add((x - 1, y));
        }
        
        return neighbors;
    }
}