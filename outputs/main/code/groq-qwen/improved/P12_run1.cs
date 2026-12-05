using System;

public static class Solution
{
    public static int CountIslands(int[,] grid)
    {
        if (grid == null) return 0;
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        if (rows == 0 || cols == 0) return 0;

        int count = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] == 1)
                {
                    count++;
                    FloodFill(grid, r, c, rows, cols);
                }
            }
        }
        return count;
    }

    private static void FloodFill(int[,] grid, int r, int c, int rows, int cols)
    {
        if (r < 0 || r >= rows || c < 0 || c >= cols) return;
        if (grid[r, c] != 1) return;
        grid[r, c] = 0; // mark visited
        FloodFill(grid, r - 1, c, rows, cols);
        FloodFill(grid, r + 1, c, rows, cols);
        FloodFill(grid, r, c - 1, rows, cols);
        FloodFill(grid, r, c + 1, rows, cols);
    }
}