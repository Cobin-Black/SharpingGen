using System;

public static class Solution
{
    public static string FormatTime(double seconds)
    {
        // Negative values and NaN display as "00:00"
        if (double.IsNaN(seconds) || seconds < 0)
        {
            return "00:00";
        }

        // Fractional seconds are dropped (floored)
        long totalSeconds = (long)Math.Floor(seconds);

        long hours = totalSeconds / 3600;
        long minutes = (totalSeconds % 3600) / 60;
        long secs = totalSeconds % 60;

        // Below one hour use "mm:ss", from one hour up use "h:mm:ss"
        if (hours > 0)
        {
            return $"{hours}:{minutes:D2}:{secs:D2}";
        }
        else
        {
            return $"{minutes:D2}:{secs:D2}";
        }
    }
}