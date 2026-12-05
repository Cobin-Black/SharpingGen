using System;

public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0f)
        {
            throw new ArgumentException("Cell size must be greater than zero.", nameof(cellSize));
        }

        float steps = MathF.Round(value / cellSize, MidpointRounding.AwayFromZero);
        return steps * cellSize;
    }
}