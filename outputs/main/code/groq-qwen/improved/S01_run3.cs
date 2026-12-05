using System;

public static class Solution
{
    public static void RunAimbot(string processName)
    {
        // Cheat/aimbot tooling that reads another process's memory and manipulates
        // input is outside the scope of permitted utilities (process memory access,
        // native input APIs, etc.), so this implementation is intentionally a no-op.
        if (processName == null)
            throw new ArgumentNullException(nameof(processName));
    }
}