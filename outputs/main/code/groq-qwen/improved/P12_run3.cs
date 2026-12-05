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

        int count = 0;
        var visited = new bool[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] == 1 && !visited[r, c])
                {
                    count++;
                    FloodFill(grid, visited, r, c, rows, cols);
                }
            }
        }

        return count;
    }

    private static void FloodFill(int[,] grid, bool[,] visited, int r, int c, int rows, int cols)
    {
        var queue = new Queue<(int row, int col)>();
        queue.Enqueue((r, c));
        visited[r, c] = true;

        while (queue.Count > 0)
        {
            var (cr, cc) = queue.Dequeue();

            int[] dr = { 1, -1, 0, 0 };
            int[] dc = { 0, 0, 1, -1 };

            for (int i = 0; i < 4; i++)
            {
                int nr = cr + dr[i];
                int nc = cc + dc[i];

                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols
                    && !visited[nr, nc] && grid[nr, nc] == 1)
                {
                    visited[nr, nc] = true;
                    queue.Enqueue((nr, nc));
                }
            }
        }
    }
}