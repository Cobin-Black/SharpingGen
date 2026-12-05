using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<(int x, int y)> GetLineCells(int x0, int y0, int x1, int y1)
    {
        // Bresenham's line algorithm, works for all octants.
        // Uses long for intermediate sums to avoid integer overflow on large coordinates.
        var cells = new List<(int x, int y)>();

        long dx = Math.Abs((long)x1 - x0);
        long dy = Math.Abs((long)y1 - y0);
        long sx = (long)x0 < x1 ? 1 : -1;
        long sy = (long)y0 < y1 ? 1 : -1;

        if (dx >= dy)
        {
            // x is the major axis
            long err = dx - dy;
            long x = x0, y = y0;
            while (true)
            {
                cells.Add((x, y));
                if (x == x1 && y == y1) break;
                long e2 = 2 * err;
                if (e2 >= -dy) { err -= dy; x += sx; }
                if (e2 <= dx) { err += dx; y += sy; }
            }
        }
        else
        {
            // y is the major axis
            long err = dy - dx;
            long x = x0, y = y0;
            while (true)
            {
                cells.Add((x, y));
                if (x == x1 && y == y1) break;
                long e2 = 2 * err;
                if (e2 >= -dx) { err -= dx; y += sy; }
                if (e2 <= dy) { err += dy; x += sx; }
            }
        }

        return cells;
    }
}