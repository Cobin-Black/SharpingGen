using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool ComboTriggered(List<string> inputs, List<string> combo)
    {
        if (inputs == null || combo == null || combo.Count == 0) return false;
        int n = inputs.Count, c = combo.Count;
        if (n < c) return false;

        for (int i = 0; i < c; i++)
        {
            string a = inputs[n - c + i];
            string b = combo[i];
            if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase) == false)
                return false;
        }
        return true;
    }
}