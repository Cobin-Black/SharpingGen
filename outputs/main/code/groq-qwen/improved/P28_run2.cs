using System;

public static class Solution
{
    public static string FormatTime(double seconds)
    {
        // Negative values and NaN display as "00:00"
        if (double.IsNaN(seconds) || seconds < 0)
            return "00:00";

        // Drop fractional seconds (floor)
        long totalSeconds = (long)Math.Floor(seconds);

        int hours = (int)(totalSeconds / 3600);
        int minutes = (int)((totalSeconds % 3600) / 60);
        int secs = (int)(totalSeconds % 60);

        if (hours >= 1)
            return $"{hours}:{minutes:D2}:{secs:D2}";
        else
            return $"{minutes:D2}:{secs:D2}";
    }
}