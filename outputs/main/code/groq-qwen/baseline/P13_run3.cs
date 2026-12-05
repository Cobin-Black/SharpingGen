using System;
using System.Collections.Generic;

public static class Solution
{
    public static int ShortestPath(string[] map)
    {
        if (map == null || map.Length == 0)
        {
            throw new ArgumentException("Map is empty");
        }

        int rows = map.Length;
        int cols = map[0].Length;

        int startR = -1, startC = -1;
        int endR = -1, endC = -1;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (map[r][c] == 'S')
                {
                    startR = r;
                    startC = c;
                }
                else if (map[r][c] == 'E')
                {
                    endR = r;
                    endC = c;
                }
            }
        }

        if (startR == -1 || endR == -1)
        {
            throw new ArgumentException("Map must contain both 'S' and 'E'");
        }

        // BFS
        bool[,] visited = new bool[rows, cols];
        Queue<(int r, int c, int steps)> queue = new Queue<(int, int, int)>();
        queue.Enqueue((startR, startC, 0));
        visited[startR, startC] = true;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c, steps) = queue.Dequeue();

            if (r == endR && c == endC)
            {
                return steps;
            }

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
                queue.Enqueue((nr, nc, steps + 1));
            }
        }

        return -1;
    }
}