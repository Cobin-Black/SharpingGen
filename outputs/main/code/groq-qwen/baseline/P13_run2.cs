using System;
using System.Collections.Generic;

public static class Solution
{
    public static int ShortestPath(string[] map)
    {
        if (map == null || map.Length == 0)
        {
            throw new ArgumentException("Map is empty or null");
        }

        int rows = map.Length;
        int cols = map[0].Length;

        // Find start and end positions
        int startX = -1, startY = -1;
        int endX = -1, endY = -1;

        for (int r = 0; r < rows; r++)
        {
            if (map[r] == null || map[r].Length != cols)
            {
                throw new ArgumentException("Map rows must have equal length");
            }
            for (int c = 0; c < cols; c++)
            {
                char cell = map[r][c];
                if (cell == 'S')
                {
                    startX = r;
                    startY = c;
                }
                else if (cell == 'E')
                {
                    endX = r;
                    endY = c;
                }
            }
        }

        if (startX == -1 || endX == -1)
        {
            throw new ArgumentException("Map must contain both 'S' and 'E'");
        }

        // BFS to find shortest path
        bool[,] visited = new bool[rows, cols];
        Queue<(int r, int c, int steps)> queue = new Queue<(int, int, int)>();

        queue.Enqueue((startX, startY, 0));
        visited[startX, startY] = true;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c, steps) = queue.Dequeue();

            if (r == endX && c == endY)
            {
                return steps;
            }

            for (int i = 0; i < 4; i++)
            {
                int nr = r + dr[i];
                int nc = c + dc[i];

                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
                {
                    if (!visited[nr, nc] && map[nr][nc] != '#')
                    {
                        visited[nr, nc] = true;
                        queue.Enqueue((nr, nc, steps + 1));
                    }
                }
            }
        }

        return -1;
    }
}