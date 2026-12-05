using System;
using System.Collections.Generic;

public static class Solution
{
    public static int ShortestPath(string[] map)
    {
        if (map == null) throw new ArgumentException("map must not be null", nameof(map));

        int rows = map.Length;
        int cols = rows > 0 ? map[0].Length : 0;
        for (int r = 1; r < rows; r++)
            if (map[r].Length != cols) throw new ArgumentException("map rows must have equal length", nameof(map));

        int sr = -1, sc = -1, er = -1, ec = -1;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                char ch = map[r][c];
                if (ch == 'S') { sr = r; sc = c; }
                else if (ch == 'E') { er = r; ec = c; }
            }
        }

        if (sr < 0 || er < 0) throw new ArgumentException("map must contain both 'S' and 'E'", nameof(map));

        // BFS for shortest path on unweighted grid
        var visited = new bool[rows, cols];
        var queue = new Queue<(int r, int c, int dist)>();
        queue.Enqueue((sr, sc, 0));
        visited[sr, sc] = true;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c, dist) = queue.Dequeue();

            if (r == er && c == ec) return dist;

            for (int d = 0; d < 4; d++)
            {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                if (visited[nr, nc]) continue;
                if (map[nr][nc] == '#') continue;
                visited[nr, nc] = true;
                queue.Enqueue((nr, nc, dist + 1));
            }
        }

        return -1;
    }
}