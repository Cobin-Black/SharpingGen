using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<(int x, int y)> GetLineCells(int x0, int y0, int x1, int y1)
    {
        var result = new List<(int x, int y)>();

        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;

        long dx = Math.Abs((long)x1 - x0);
        long dy = Math.Abs((long)y1 - y0);
        long err = dx - dy;

        int currentX = x0;
        int currentY = y0;

        while (true)
        {
            result.Add((currentX, currentY));

            if (currentX == x1 && currentY == y1)
                break;

            long e2 = 2 * err;

            if (e2 > -dy)
            {
                err -= dy;
                currentX += sx;
            }

            if (e2 < dx)
            {
                err += dx;
                currentY += sy;
            }
        }

        return result;
    }
}