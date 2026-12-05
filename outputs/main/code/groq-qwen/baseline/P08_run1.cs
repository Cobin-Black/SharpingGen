public static class Solution
{
    public static float SnapToGrid(float value, float cellSize)
    {
        if (cellSize <= 0)
        {
            throw new ArgumentException("cellSize must be greater than 0");
        }

        // Calculate the nearest multiple of cellSize
        // value / cellSize gives the number of cells
        // We need to round to the nearest integer, with halfway values rounding away from zero

        float scaled = value / cellSize;

        // Round away from zero for halfway cases
        // Math.Floor(x + 0.5) rounds halfway up (away from zero for positive, but for negative it's tricky)
        // Actually, "round away from zero" means:
        //   0.5 -> 1, -0.5 -> -1, 1.5 -> 2, -1.5 -> -2, etc.
        // This is equivalent to: sign(x) * floor(|x| + 0.5)

        float sign = scaled >= 0 ? 1f : -1f;
        float absScaled = Math.Abs(scaled);
        float rounded = sign * Math.Floor(absScaled + 0.5f);

        return rounded * cellSize;
    }
}