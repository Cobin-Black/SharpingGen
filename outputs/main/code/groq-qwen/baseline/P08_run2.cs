public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0)
        {
            throw new ArgumentException("cellSize must be greater than 0");
        }

        // Compute the nearest multiple of cellSize.
        // Using MathF.Round with MidpointRounding.AwayFromZero to handle exact halfway cases.
        float divisionResult = value / cellSize;
        float rounded = MathF.Round(divisionResult, MidpointRounding.AwayFromZero);
        return rounded * cellSize;
    }
}