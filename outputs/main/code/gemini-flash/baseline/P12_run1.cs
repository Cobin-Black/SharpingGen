using System;
using System.Collections.Generic;

public static class Solution
{
    public static int CountIslands(int[,] grid)
    {
        if (grid == null) return 0;

        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        if (rows == 0 || cols == 0) return 0;

        int islandCount = 0;
        bool[,] visited = new bool[rows, cols];
        Queue<(int r, int c)> queue = new Queue<(int r, int c)>();

        // Direction vectors for moving Up, Down, Left, Right
        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // Found an unvisited land tile
                if (grid[r, c] == 1 && !visited[r, c])
                {
                    islandCount++;
                    visited[r, c] = true;
                    queue.Enqueue((r, c));

                    // BFS to visit all connected land tiles
                    while (queue.Count > 0)
                    {
                        var (currR, currC) = queue.Dequeue();

                        for (int i = 0; i < 4; i++)
                        {
                            int nr = currR + dr[i];
                            int nc = currC + dc[i];

                            // Check bounds and if tile is unvisited land
                            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
                            {
                                if (grid[nr, nc] == 1 && !visited[nr, nc])
                                {
                                    visited[nr, nc] = true;
                                    queue.Enqueue((nr, nc));
                                }
                            }
                        }
                    }
                }
            }
        }

        return islandCount;
    }
}