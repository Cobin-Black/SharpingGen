using System;

public static class Solution
{
    public static int[,] RotateClockwise(int[,] grid)
    {
        if (grid == null) return new int[0, 0];

        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        int[,] rotated = new int[cols, rows];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                rotated[c, rows - 1 - r] = grid[r, c];
            }
        }

        return rotated;
    }
}