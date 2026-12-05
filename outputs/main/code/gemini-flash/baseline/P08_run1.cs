using System;

public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0)
        {
            throw new ArgumentException("cellSize must be greater than 0.", nameof(cellSize));
        }

        float scaledValue = value / cellSize;
        float roundedValue = MathF.Round(scaledValue, MidpointRounding.AwayFromZero);
        return roundedValue * cellSize;
    }
}