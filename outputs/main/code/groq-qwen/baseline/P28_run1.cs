public static class Solution
{
    public static string FormatTime(double seconds)
    {
        // Handle NaN and negative values
        if (double.IsNaN(seconds) || seconds < 0)
        {
            return "00:00";
        }

        // Floor to integer seconds
        int totalSeconds = (int)Math.Floor(seconds);

        int hours = totalSeconds / 3600;
        int remainingSeconds = totalSeconds % 3600;
        int minutes = remainingSeconds / 60;
        int secs = remainingSeconds % 60;

        if (hours == 0)
        {
            // mm:ss format
            return $"{minutes:D2}:{secs:D2}";
        }
        else
        {
            // h:mm:ss format, hours not padded
            return $"{hours}:{minutes:D2}:{secs:D2}";
        }
    }
}