public static class Solution
{
    public static int[,] RotateClockwise(int[,] grid)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        int[,] result = new int[cols, rows];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // After 90-degree clockwise rotation:
                // original (r, c) -> new (c, rows - 1 - r)
                result[c, rows - 1 - r] = grid[r, c];
            }
        }

        return result;
    }
}