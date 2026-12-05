public static class Solution
{
    public static int WrapIndex(int index, int length)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than 0.");
        }

        // Normalize index into [0, length)
        // For negative indices: -1 should map to length - 1
        // We can use modulo, but need to handle negative values correctly.
        // In C#, the % operator can return negative results for negative operands.
        // So we do: ((index % length) + length) % length
        // This ensures the result is in [0, length).
        
        int result = index % length;
        if (result < 0)
        {
            result += length;
        }
        
        return result;
    }
}