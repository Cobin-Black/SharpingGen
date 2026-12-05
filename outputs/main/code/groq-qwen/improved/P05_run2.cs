using System;

public static class Solution
{
    public static float DeltaAngle(float current, float target)
    {
        // Compute the signed difference and wrap it into the range (-180, 180].
        float diff = target - current;

        // Reduce diff modulo 360 into (-360, 360].
        // We want a value d such that d ≡ diff (mod 360) and -360 < d <= 360.
        // Using fmod-like behavior:
        float d = diff % 360f;

        // C# % keeps the sign of the dividend, so d is in (-360, 360).
        // If d <= -180, add 360 to bring it into (-180, 180].
        // If d > 180, subtract 360 to bring it into (-180, 180].
        if (d > 180f)
        {
            d -= 360f;
        }
        else if (d <= -180f)
        {
            d += 360f;
        }

        return d;
    }
}