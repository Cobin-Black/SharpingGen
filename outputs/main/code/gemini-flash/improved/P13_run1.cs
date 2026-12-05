using System;
using System.Collections.Generic;

public static class Solution
{
    public static int ShortestPath(string[] map)
    {
        if (map == null || map.Length == 0)
        {
            throw new ArgumentException("Map cannot be null or empty.");
        }

        int rows = map.Length;
        int startR = -1, startC = -1;
        int exitR = -1, exitC = -1;
        bool foundStart = false;
        bool foundExit = false;

        for (int r = 0; r < rows; r++)
        {
            if (map[r] == null) continue;
            for (int c = 0; c < map[r].Length; c++)
            {
                char ch = map[r][c];
                if (ch == 'S')
                {
                    startR = r;
                    startC = c;
                    foundStart = true;
                }
                else if (ch == 'E')
                {
                    exitR = r;
                    exitC = c;
                    foundExit = true;
                }
            }
        }

        if (!foundStart || !foundExit)
        {
            throw new ArgumentException("Map must contain both 'S' and 'E'.");
        }

        var queue = new Queue<(int r, int c, int dist)>();
        var visited = new HashSet<(int r, int c)>();

        queue.Enqueue((startR, startC, 0));
        visited.Add((startR, startC));

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c, dist) = queue.Dequeue();

            if (r == exitR && c == exitC)
            {
                return dist;
            }

            for (int i = 0; i < 4; i++)
            {
                int nr = r + dr[i];
                int nc = c + dc[i];

                if (nr >= 0 && nr < rows && nc >= 0 && nc < map[nr].Length)
                {
                    if (map[nr][nc] != '#' && visited.Add((nr, nc)))
                    {
                        queue.Enqueue((nr, nc, dist + 1));
                    }
                }
            }
        }

        return -1;
    }
}