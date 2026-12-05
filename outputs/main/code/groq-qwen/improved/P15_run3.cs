using System;
using System.Collections.Generic;

public static class Solution
{
    public static List<(int x, int y)> GetLineCells(int x0, int y0, int x1, int y1)
    {
        var cells = new List<(int x, int y)>();

        int dx = Math.Abs(x1 - x0);
        int sx = x0 < x1 ? 1 : -1;
        int dy = -Math.Abs(y1 - y0);
        int sy = y0 < y1 ? 1 : -1;
        int error = dx + dy;

        while (true)
        {
            cells.Add((x0, y0));

            if (x0 == x1 && y0 == y1)
                break;

            int e2 = 2 * error;

            if (e2 >= dy)
            {
                error += dy;
                x0 += sx;
            }

            if (e2 <= dx)
            {
                error += dx;
                y0 += sy;
            }
        }

        return cells;
    }
}