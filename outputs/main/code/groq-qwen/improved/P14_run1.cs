using System;

public static class Solution
{
    public static int[,] RotateClockwise(int[,] grid)
    {
        if (grid == null) throw new ArgumentNullException(nameof(grid));

        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        int[,] result = new int[cols, rows];

        // newGrid[col, rows - 1 - row] = grid[row, col]
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                result[c, rows - 1 - r] = grid[r, c];
            }
        }

        return result;
    }
}