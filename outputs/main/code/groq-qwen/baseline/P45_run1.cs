using System;
using System.Collections.Generic;

public static class Solution
{
    public static bool ComboTriggered(List<string> inputs, List<string> combo)
    {
        // Null or empty combo returns false
        if (combo == null || combo.Count == 0)
            return false;

        // Null input list or one shorter than the combo returns false
        if (inputs == null || inputs.Count < combo.Count)
            return false;

        int comboLen = combo.Count;
        int inputsLen = inputs.Count;
        int start = inputsLen - comboLen;

        // Compare the last comboLen elements of inputs with combo, case-insensitively
        for (int i = 0; i < comboLen; i++)
        {
            string inputStr = inputs[start + i];
            string comboStr = combo[i];

            if (inputStr == null && comboStr == null)
                continue;
            if (inputStr == null || comboStr == null)
                return false;

            if (!string.Equals(inputStr, comboStr, StringComparison.OrdinalIgnoreCase))
                return false;
        }

        return true;
    }
}