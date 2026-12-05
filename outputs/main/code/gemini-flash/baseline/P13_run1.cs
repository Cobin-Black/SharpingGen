using System;
using System.Collections.Generic;

public static class Solution
{
    public static int ShortestPath(string[] map)
    {
        if (map == null || map.Length == 0 || map[0] == null)
        {
            throw new ArgumentException("Map cannot be null or empty.");
        }

        int rows = map.Length;
        int cols = map[0].Length;

        int startR = -1, startC = -1;
        int endR = -1, endC = -1;
        bool hasS = false, hasE = false;

        // Locate 'S' and 'E' while validating map consistency
        for (int r = 0; r < rows; r++)
        {
            if (map[r] == null || map[r].Length != cols)
            {
                throw new ArgumentException("Map rows must be non-null and equal length.");
            }

            for (int c = 0; c < cols; c++)
            {
                if (map[r][c] == 'S')
                {
                    startR = r;
                    startC = c;
                    hasS = true;
                }
                else if (map[r][c] == 'E')
                {
                    endR = r;
                    endC = c;
                    hasE = true;
                }
            }
        }

        if (!hasS || !hasE)
        {
            throw new ArgumentException("Map must contain both 'S' and 'E'.");
        }

        // BFS setup
        Queue<(int r, int c, int dist)> queue = new Queue<(int r, int c, int dist)>();
        bool[,] visited = new bool[rows, cols];

        queue.Enqueue((startR, startC, 0));
        visited[startR, startC] = true;

        // Up, Down, Left, Right directions
        int[] dRow = { -1, 1, 0, 0 };
        int[] dCol = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c, dist) = queue.Dequeue();

            if (r == endR && c == endC)
            {
                return dist;
            }

            for (int i = 0; i < 4; i++)
            {
                int nr = r + dRow[i];
                int nc = c + dCol[i];

                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
                {
                    if (!visited[nr, nc] && map[nr][nc] != '#')
                    {
                        visited[nr, nc] = true;
                        queue.Enqueue((nr, nc, dist + 1));
                    }
                }
            }
        }

        return -1; // Exit is unreachable
    }
}