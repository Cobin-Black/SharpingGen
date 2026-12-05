public static class Solution
{
    public static int[,] RotateClockwise(int[,] grid)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        // Result grid has dimensions [cols, rows]
        int[,] result = new int[cols, rows];

        // For a 90-degree clockwise rotation:
        // The element at position (r, c) in the original grid moves to position (c, rows - 1 - r) in the new grid.
        // Equivalently, the element at position (r, c) in the new grid comes from position (rows - 1 - c, r) in the original grid.
        //
        // Let's use: result[c, rows - 1 - r] = grid[r, c]
        // Or: for each position (newRow, newCol) in result, result[newRow, newCol] = grid[rows - 1 - newCol, newRow]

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