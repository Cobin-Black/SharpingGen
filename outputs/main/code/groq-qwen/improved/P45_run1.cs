using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool ComboTriggered(List<string> inputs, List<string> combo)
    {
        if (inputs == null || combo == null || combo.Count == 0) return false;
        if (inputs.Count < combo.Count) return false;

        int offset = inputs.Count - combo.Count;
        for (int i = 0; i < combo.Count; i++)
        {
            if (string.Equals(inputs[offset + i], combo[i], StringComparison.OrdinalIgnoreCase) == false)
                return false;
        }
        return true;
    }
}