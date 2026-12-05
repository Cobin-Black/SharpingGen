using System;

public static class Solution
{
    public static string FormatTime(double seconds)
    {
        if (seconds < 0 || double.IsNaN(seconds)) return "00:00";

        long total = (long)Math.Floor(seconds); // fractional seconds dropped

        if (total < 3600)
        {
            int mm = (int)(total / 60);
            int ss = (int)(total % 60);
            return mm.ToString("00") + ":" + ss.ToString("00");
        }
        else
        {
            long h = total / 3600;
            long mm = (total % 3600) / 60;
            long ss = total % 60;
            return h.ToString() + ":" + mm.ToString("00") + ":" + ss.ToString("00");
        }
    }
}