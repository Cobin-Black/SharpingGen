using System;

public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0)
            throw new ArgumentException("cellSize must be greater than 0");

        // Divide value by cellSize, round to nearest integer, and multiply back
        float scaled = value / cellSize;
        
        // Round half away from zero
        float rounded;
        if (scaled >= 0)
        {
            rounded = MathF.Round(scaled, MidpointRounding.AwayFromZero);
        }
        else
        {
            // For negative values, we need to round away from zero
            // MathF.Round with MidpointRounding.AwayFromZero already handles this correctly
            rounded = MathF.Round(scaled, MidpointRounding.AwayFromZero);
        }

        return rounded * cellSize;
    }
}