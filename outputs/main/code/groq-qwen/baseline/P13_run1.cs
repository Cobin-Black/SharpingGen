using System;
using System.Collections.Generic;

public static class Solution
{
    public static int ShortestPath(string[] map)
    {
        if (map == null || map.Length == 0)
            throw new ArgumentException("Map is empty or null");

        int rows = map.Length;
        int cols = map[0].Length;

        // Find start and end
        int sr = -1, sc = -1, er = -1, ec = -1;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                char ch = map[r][c];
                if (ch == 'S')
                {
                    sr = r;
                    sc = c;
                }
                else if (ch == 'E')
                {
                    er = r;
                    ec = c;
                }
            }
        }

        if (sr == -1 || er == -1)
            throw new ArgumentException("Map must contain both 'S' and 'E'");

        // BFS
        bool[,] visited = new bool[rows, cols];
        Queue<(int r, int c, int dist)> queue = new Queue<(int, int, int)>();
        queue.Enqueue((sr, sc, 0));
        visited[sr, sc] = true;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c, dist) = queue.Dequeue();

            if (r == er && c == ec)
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