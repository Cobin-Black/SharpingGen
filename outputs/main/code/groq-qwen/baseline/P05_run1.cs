public static class Solution
{
    public static float DeltaAngle(float current, float target)
    {
        // Compute the difference
        float diff = target - current;
        
        // Normalize to range (-360, 360]
        // We want the result in (-180, 180]
        
        // First, bring diff into a manageable range by adding/subtracting multiples of 360
        // We can use fmod or manual calculation
        
        // Normalize diff to [0, 360) first? Or directly to (-180, 180]
        
        // Let's normalize diff modulo 360
        // C# fmod: fmod(a, b) has the same sign as a
        // We want to map diff to (-180, 180]
        
        // Approach:
        // 1. Compute diff
        // 2. Normalize so that diff is in (-360, 360]
        // 3. If diff > 180, subtract 360
        // 4. If diff <= -180, add 360
        
        // Actually, let's do it more carefully.
        
        // Normalize diff to the range (-360, 360]
        float normalized = diff;
        
        // We need to handle the case where diff could be any value
        // Use a loop or math to normalize
        
        // A clean way:
        // normalized = diff % 360.0f, but C#'s % for floats can be tricky with negatives
        
        // Let's use a standard approach:
        // Bring into [0, 360) first, then adjust
        // Or bring into (-360, 360]
        
        // Method:
        // 1. Add 180 to shift the range
        // 2. Take modulo 360
        // 3. Subtract 180
        // This gives range (-180, 180]
        
        // But we need to be careful with the exact boundaries.
        
        // Let's do:
        // diff = target - current
        // We want the shortest signed rotation.
        
        // Step 1: Normalize diff to [0, 360)
        // diffMod = ((diff % 360.0f) + 360.0f) % 360.0f
        // Then if diffMod > 180, result = diffMod - 360, else result = diffMod
        
        // But this gives range (-180, 180). We need (-180, 180].
        // Exactly opposite angles (diff = 180 or -180) should return 180.
        
        // Let's think:
        // If diffMod is exactly 180, we return 180.
        // If diffMod is > 180, we return diffMod - 360 (which is in (-180, 0)).
        // If diffMod is < 180, we return diffMod (which is in [0, 180)).
        
        // So the result is in (-180, 180]. When diffMod == 180, result = 180. Good.
        
        float diffMod = ((diff % 360.0f) + 360.0f) % 360.0f;
        
        // Now diffMod is in [0, 360)
        // But due to floating point, we might get values very close to 360 or 0.
        
        if (diffMod > 180.0f)
        {
            return diffMod - 360.0f;
        }
        else
        {
            return diffMod;
        }
    }
}