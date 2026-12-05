public static class Solution
{
    public static int[,] RotateClockwise(int[,] grid)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        // New grid will have cols rows and rows columns
        int[,] result = new int[cols, rows];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // After rotating 90 degrees clockwise:
                // The element at (r, c) in the original goes to (c, rows - 1 - r) in the new grid
                result[c, rows - 1 - r] = grid[r, c];
            }
        }

        return result;
    }
}