public static class Solution
{
    public static int WrapIndex(int index, int length)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
        }

        // Handle negative index wrapping
        // We want to compute index % length, but ensure the result is in [0, length)
        // In C#, the % operator can return negative values for negative operands.
        // So we adjust: ((index % length) + length) % length
        // But we can also do: index %= length; if (index < 0) index += length;
        
        index %= length;
        if (index < 0)
        {
            index += length;
        }
        
        return index;
    }
}