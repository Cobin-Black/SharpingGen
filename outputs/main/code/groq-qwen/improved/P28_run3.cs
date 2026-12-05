using System;

public static class Solution
{
    public static string FormatTime(double seconds)
    {
        if (seconds < 0 || double.IsNaN(seconds))
            return "00:00";

        long totalSeconds = (long)Math.Floor(seconds);

        if (totalSeconds < 3600)
        {
            int minutes = (int)(totalSeconds / 60);
            int secs = (int)(totalSeconds % 60);
            return string.Format("{0:00}:{1:00}", minutes, secs);
        }
        else
        {
            long hours = totalSeconds / 3600;
            long minutes = (totalSeconds % 3600) / 60;
            long secs = totalSeconds % 60;
            return string.Format("{0}:{1:00}:{2:00}", hours, minutes, secs);
        }
    }
}