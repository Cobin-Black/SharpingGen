using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool ComboTriggered(List<string> inputs, List<string> combo)
    {
        // Edge cases: null/empty combo, null inputs, or inputs shorter than combo
        if (combo == null || combo.Count == 0) return false;
        if (inputs == null || inputs.Count < combo.Count) return false;

        int offset = inputs.Count - combo.Count;

        for (int i = 0; i < combo.Count; i++)
        {
            if (!string.Equals(inputs[offset + i], combo[i], StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }
}