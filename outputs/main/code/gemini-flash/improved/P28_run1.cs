using System;

public static class Solution
{
    public static string FormatTime(double seconds)
    {
        if (double.IsNaN(seconds) || seconds < 0)
        {
            return "00:00";
        }

        long totalSeconds = (long)Math.Floor(seconds);
        if (totalSeconds < 0)
        {
            return "00:00";
        }

        long hours = totalSeconds / 3600;
        long minutes = (totalSeconds % 3600) / 60;
        long secs = totalSeconds % 60;

        if (hours > 0)
        {
            return $"{hours}:{minutes:D2}:{secs:D2}";
        }

        return $"{minutes:D2}:{secs:D2}";
    }
}