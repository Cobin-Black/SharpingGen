public static class Solution
{
    public static int WrapIndex(int index, int length)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than 0.");
        }

        // Handle negative index: add length until it's in range
        // Use modulo to wrap into [0, length)
        int result = index % length;
        if (result < 0)
        {
            result += length;
        }
        return result;
    }
}