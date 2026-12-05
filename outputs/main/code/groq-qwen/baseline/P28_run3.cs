using System;

public static class Solution
{
    public static string FormatTime(double seconds)
    {
        // Handle NaN and negative values
        if (double.IsNaN(seconds) || seconds < 0)
        {
            return "00:00";
        }

        // Floor the value to get whole seconds
        long totalSeconds = (long)Math.Floor(seconds);

        long hours = totalSeconds / 3600;
        long minutes = (totalSeconds % 3600) / 60;
        long secs = totalSeconds % 60;

        if (totalSeconds < 3600)
        {
            // mm:ss format
            return $"{minutes:D2}:{secs:D2}";
        }
        else
        {
            // h:mm:ss format
            return $"{hours:D0}:{minutes:D2}:{secs:D2}";
        }
    }
}