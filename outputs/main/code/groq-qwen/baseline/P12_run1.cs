public static class Solution
{
    public static int CountIslands(int[,] grid)
    {
        if (grid == null)
            return 0;

        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        if (rows == 0 || cols == 0)
            return 0;

        int count = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (grid[i, j] == 1)
                {
                    count++;
                    // Mark all connected land as visited (set to 0)
                    MarkIsland(grid, i, j, rows, cols);
                }
            }
        }

        return count;
    }

    private static void MarkIsland(int[,] grid, int i, int j, int rows, int cols)
    {
        if (i < 0 || i >= rows || j < 0 || j >= cols)
            return;

        if (grid[i, j] != 1)
            return;

        grid[i, j] = 0;

        // Explore 4 directions (up, down, left, right)
        MarkIsland(grid, i - 1, j, rows, cols);
        MarkIsland(grid, i + 1, j, rows, cols);
        MarkIsland(grid, i, j - 1, rows, cols);
        MarkIsland(grid, i, j + 1, rows, cols);
    }
}