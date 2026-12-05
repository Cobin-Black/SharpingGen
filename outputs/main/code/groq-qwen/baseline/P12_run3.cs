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

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] == 1)
                {
                    count++;
                    // Mark all connected land as visited (set to 0)
                    Dfs(grid, r, c, rows, cols);
                }
            }
        }

        return count;
    }

    private static void Dfs(int[,] grid, int r, int c, int rows, int cols)
    {
        // Boundary check and check if it's land
        if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r, c] != 1)
            return;

        // Mark as visited
        grid[r, c] = 0;

        // Explore 4 directions: up, down, left, right
        Dfs(grid, r - 1, c, rows, cols);
        Dfs(grid, r + 1, c, rows, cols);
        Dfs(grid, r, c - 1, rows, cols);
        Dfs(grid, r, c + 1, rows, cols);
    }
}