using System;

public static class Solution
{
    public static int[,] RotateClockwise(int[,] grid)
    {
        if (grid == null)
        {
            throw new ArgumentNullException(nameof(grid));
        }

        int rCount = grid.GetLength(0);
        int cCount = grid.GetLength(1);

        // The new grid has C rows and R columns
        int[,] result = new int[cCount, rCount];

        for (int r = 0; r < rCount; r++)
        {
            for (int c = 0; c < cCount; c++)
            {
                // In a 90-degree clockwise rotation:
                // Old column 'c' becomes the new row
                // Old row 'r' becomes the new column (inverted from the right)
                result[c, rCount - 1 - r] = grid[r, c];
            }
        }

        return result;
    }
}