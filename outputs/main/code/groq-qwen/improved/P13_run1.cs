using System;
using System.Collections.Generic;

public static class Solution
{
    public static int ShortestPath(string[] map)
    {
        if (map == null) throw new ArgumentException("map must not be null", nameof(map));

        int rows = map.Length;
        int cols = rows > 0 ? map[0].Length : 0;

        int startR = -1, startC = -1, endR = -1, endC = -1;

        for (int r = 0; r < rows; r++)
        {
            if (map[r] == null || map[r].Length != cols)
                throw new ArgumentException("map rows must be equal-length strings", nameof(map));

            for (int c = 0; c < cols; c++)
            {
                char ch = map[r][c];
                if (ch == 'S') { startR = r; startC = c; }
                else if (ch == 'E') { endR = r; endC = c; }
            }
        }

        if (startR < 0 || endR < 0)
            throw new ArgumentException("map must contain both 'S' and 'E'", nameof(map));

        // BFS
        var queue = new Queue<(int r, int c, int dist)>();
        var visited = new bool[rows, cols];

        queue.Enqueue((startR, startC, 0));
        visited[startR, startC] = true;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c, dist) = queue.Dequeue();

            if (r == endR && c == endC)
                return dist;

            for (int d = 0; d < 4; d++)
            {
                int nr = r + dr[d];
                int nc = c + dc[d];

                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols)
                    continue;
                if (visited[nr, nc])
                    continue;
                if (map[nr][nc] == '#')
                    continue;

                visited[nr, nc] = true;
                queue.Enqueue((nr, nc, dist + 1));
            }
        }

        return -1;
    }
}