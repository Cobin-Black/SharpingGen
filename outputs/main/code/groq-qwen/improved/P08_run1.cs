using System;

public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0) throw new ArgumentException("cellSize must be greater than 0", nameof(cellSize));

        // Scale value into "grid units", round away from zero on exact halves,
        // then scale back.
        float scaled = value / cellSize;
        float rounded = MathF.Round(scaled, MidpointRounding.AwayFromZero);
        return rounded * cellSize;
    }
}