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
                    // Mark all connected land tiles as visited (set to 0)
                    MarkIsland(grid, i, j, rows, cols);
                }
            }
        }
        
        return count;
    }
    
    private static void MarkIsland(int[,] grid, int row, int col, int rows, int cols)
    {
        // Base case: out of bounds or not land
        if (row < 0 || row >= rows || col < 0 || col >= cols || grid[row, col] != 1)
            return;
        
        // Mark as visited
        grid[row, col] = 0;
        
        // Explore all 4-directional neighbors
        MarkIsland(grid, row - 1, col, rows, cols); // up
        MarkIsland(grid, row + 1, col, rows, cols); // down
        MarkIsland(grid, row, col - 1, rows, cols); // left
        MarkIsland(grid, row, col + 1, rows, cols); // right
    }
}