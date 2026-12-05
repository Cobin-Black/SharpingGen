using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool ComboTriggered(List<string> inputs, List<string> combo)
    {
        if (inputs == null || combo == null) return false;
        if (combo.Count == 0) return false;
        if (inputs.Count < combo.Count) return false;

        int start = inputs.Count - combo.Count;
        for (int i = 0; i < combo.Count; i++)
        {
            string a = inputs[start + i];
            string b = combo[i];
            if (!string.Equals(a, b, StringComparison.OrdinalIgnoreCase)) return false;
        }
        return true;
    }
}