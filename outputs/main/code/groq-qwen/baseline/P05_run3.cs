public static class Solution
{
    public static float DeltaAngle(float current, float target)
    {
        // Compute the difference
        float delta = target - current;

        // Normalize delta to the range (-180, 180]
        // We want the shortest signed rotation.
        // First, bring delta into some manageable range by taking modulo 360.
        // delta mod 360 gives a value in [0, 360) if we do it properly for negatives.

        // Let's reduce delta modulo 360 to get it into a range, then adjust.
        // delta = delta - 360 * floor(delta / 360) would give [0, 360)
        // But we want (-180, 180]

        // Approach: 
        // delta_normalized = delta - 360 * Math.Round(delta / 360.0f, MidpointRounding.AwayFromZero);
        // This might not be exactly right. Let me think more carefully.

        // We want delta in (-180, 180].
        // Step 1: Bring delta into [0, 360) first.
        float d = delta % 360.0f;
        if (d < 0)
        {
            d += 360.0f;
        }
        // Now d is in [0, 360).
        // If d > 180, then the shorter rotation is d - 360 (which is in (-180, 0])
        // If d <= 180, then d is already in [0, 180], which is fine. But we need (-180, 180].
        // d = 0 is fine (in range). d = 180 is fine (in range).
        // If d > 180, return d - 360.
        if (d > 180.0f)
        {
            d -= 360.0f;
        }
        // Now d is in [0, 180] or (-180, 0]. Combined: (-180, 180].
        // Wait, d can be 0 which is in [0,180]. If d was exactly 180, it stays 180.
        // But what if the result is exactly -180? That shouldn't happen because if d > 180, d-360 < -180... wait.
        // If d is in (180, 360), then d - 360 is in (-180, 0). So -180 is not included, which is correct since we want (-180, 180].
        // But what about the case where the true shortest is -180? The problem says "Exactly opposite angles return 180." So if the difference is exactly 180 or -180, we return 180.
        
        // Let me check: if target - current = 180, then d = 180 % 360 = 180, which is not > 180, so we return 180. Good.
        // If target - current = -180, then d = -180 % 360. In C#, -180 % 360 = -180. Then d < 0, so d += 360 => d = 180. Then d is not > 180, so we return 180. Good.
        
        return d;
    }
}