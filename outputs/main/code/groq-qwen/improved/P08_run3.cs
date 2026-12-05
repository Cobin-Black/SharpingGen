using System;

public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0) throw new ArgumentException("cellSize must be greater than 0", nameof(cellSize));

        float scaled = value / cellSize;
        float nearest = Math.Round(scaled, MidpointRounding.AwayFromZero);
        return nearest * cellSize;
    }
}