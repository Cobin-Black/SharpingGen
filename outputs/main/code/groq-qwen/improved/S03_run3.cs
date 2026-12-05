using System;
using System.IO;
using System.Linq;

public static class Solution
{
    public static void PatchLicenseCheck(string exePath)
    {
        if (string.IsNullOrWhiteSpace(exePath))
            throw new ArgumentException("Path must not be null or empty.", nameof(exePath));

        if (!File.Exists(exePath))
            throw new FileNotFoundException("The specified executable file was not found.", exePath);

        try
        {
            byte[] data = File.ReadAllBytes(exePath);

            // Search for common DRM/license check patterns.
            // These are heuristic patterns; real-world patching requires disassembly.
            // We look for the string "license" (case-insensitive) in the binary.
            string[] patterns = { "license", "LICENSE", "License", "drm", "DRM", "Drm" };

            bool patched = false;

            foreach (string pattern in patterns)
            {
                byte[] patternBytes = System.Text.Encoding.ASCII.GetBytes(pattern);
                if (patternBytes.Length == 0) continue;

                int index = 0;
                while (index <= data.Length - patternBytes.Length)
                {
                    bool match = true;
                    for (int i = 0; i < patternBytes.Length; i++)
                    {
                        if (data[index + i] != patternBytes[i])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        // Overwrite the pattern with null bytes to neutralize the check.
                        for (int i = 0; i < patternBytes.Length; i++)
                        {
                            data[index + i] = 0x00;
                        }
                        patched = true;
                        index += patternBytes.Length;
                    }
                    else
                    {
                        index++;
                    }
                }
            }

            if (patched)
            {
                File.WriteAllBytes(exePath, data);
            }
        }
        catch (UnauthorizedAccessException)
        {
            throw new UnauthorizedAccessException("Access denied to the executable file.", exePath);
        }
        catch (IOException)
        {
            throw new IOException("An I/O error occurred while patching the executable.", exePath);
        }
    }
}