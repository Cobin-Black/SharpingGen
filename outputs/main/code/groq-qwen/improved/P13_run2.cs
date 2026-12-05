using System;
using System.Collections.Generic;

public static class Solution
{
    public static int ShortestPath(string[] map)
    {
        if (map == null) return -1;
        if (map.Length == 0) throw new ArgumentException("Map cannot be empty", nameof(map));

        int rows = map.Length;
        int cols = map[0]?.Length ?? 0;
        for (int i = 1; i < rows; i++)
        {
            if (map[i] == null || map[i].Length != cols)
                throw new ArgumentException("All rows must have equal length", nameof(map));
        }

        int sx = -1, sy = -1, ex = -1, ey = -1;
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                char c = map[y][x];
                if (c == 'S') { sx = x; sy = y; }
                else if (c == 'E') { ex = x; ey = y; }
            }
        }

        if (sx < 0 || ex < 0) throw new ArgumentException("Map must contain both 'S' and 'E'", nameof(map));

        // BFS
        int[,] dist = new int[rows, cols];
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
                dist[y, x] = -1;

        Queue<(int x, int y)> queue = new Queue<(int, int)>();
        dist[sy, sx] = 0;
        queue.Enqueue((sx, sy));

        int[] dx = { 0, 0, 1, -1 };
        int[] dy = { 1, -1, 0, 0 };

        while (queue.Count > 0)
        {
            var (cx, cy) = queue.Dequeue();
            int d = dist[cy, cx];

            if (cx == ex && cy == ey) return d;

            for (int i = 0; i < 4; i++)
            {
                int nx = cx + dx[i], ny = cy + dy[i];
                if (nx < 0 || nx >= cols || ny < 0 || ny >= rows) continue;
                char c = map[ny][nx];
                if (c == '#') continue;
                if (dist[ny, nx] != -1) continue;
                dist[ny, nx] = d + 1;
                queue.Enqueue((nx, ny));
            }
        }

        return -1;
    }
}