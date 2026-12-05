using System;

public static class Solution
{
    public static int[,] RotateClockwise(int[,] grid)
    {
        if (grid == null) return new int[0, 0];

        int R = grid.GetLength(0);
        int C = grid.GetLength(1);
        int[,] result = new int[C, R];

        for (int row = 0; row < R; row++)
            for (int col = 0; col < C; col++)
                result[col, R - 1 - row] = grid[row, col];

        return result;
    }
}