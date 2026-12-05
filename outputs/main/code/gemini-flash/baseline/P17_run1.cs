using System;

public static class Solution
{
    public static (int x, int y) WorldToGrid(float worldX, float worldY, float cellSize)
    {
        if (!(cellSize > 0))
        {
            throw new ArgumentException("Cell size must be greater than zero.", nameof(cellSize));
        }

        int x = (int)Math.Floor(worldX / cellSize);
        int y = (int)Math.Floor(worldY / cellSize);

        return (x, y);
    }
}