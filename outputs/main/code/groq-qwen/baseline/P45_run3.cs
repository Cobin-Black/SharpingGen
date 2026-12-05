using System;
using System.Collections.Generic;
using System.Linq;

public static class Solution
{
    public static bool ComboTriggered(List<string> inputs, List<string> combo)
    {
        // Null or empty combo returns false
        if (combo == null || combo.Count == 0)
            return false;
        
        // Null input list returns false
        if (inputs == null)
            return false;
        
        // Input list shorter than combo returns false
        if (inputs.Count < combo.Count)
            return false;
        
        // Check if the last combo.Count elements of inputs match combo (case-insensitive)
        int start = inputs.Count - combo.Count;
        for (int i = 0; i < combo.Count; i++)
        {
            if (!string.Equals(inputs[start + i], combo[i], StringComparison.OrdinalIgnoreCase))
                return false;
        }
        
        return true;
    }
}