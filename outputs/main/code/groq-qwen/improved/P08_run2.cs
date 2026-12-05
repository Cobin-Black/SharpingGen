using System;

public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0) throw new ArgumentException("cellSize must be greater than zero", nameof(cellSize));

        // Divide, floor to the nearest multiple, then multiply back.
        // Math.Floor on the division gives the multiple index; this naturally
        // rounds halfway values away from zero (e.g. 0.5 -> 1, -0.5 -> -1).
        return (float)(Math.Floor(value / cellSize) * cellSize);
    }
}