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

        bool[,] visited = new bool[rows, cols];
        int count = 0;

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
        var stack = new Stack<(int row, int col)>();
        stack.Push((r, c));
        visited[r, c] = true;

        while (stack.Count > 0)
        {
            var (curR, curC) = stack.Pop();

            int[] dr = { -1, 1, 0, 0 };
            int[] dc = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int nr = curR + dr[i];
                int nc = curC + dc[i];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr, nc] == 1 && !visited[nr, nc])
                {
                    visited[nr, nc] = true;
                    stack.Push((nr, nc));
                }
            }
        }
    }
}