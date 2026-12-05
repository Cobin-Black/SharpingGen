using System;
using System.Text;

public static class Solution
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";

        var sb = new StringBuilder(name.Length);
        bool inSpace = true;

        foreach (char c in name)
        {
            if (char.IsWhiteSpace(c) || char.IsControl(c))
            {
                if (!inSpace)
                {
                    sb.Append(' ');
                    inSpace = true;
                }
            }
            else
            {
                sb.Append(c);
                inSpace = false;
            }
        }

        if (sb.Length > 0 && sb[sb.Length - 1] == ' ')
        {
            sb.Length--;
        }

        return sb.ToString();
    }
}