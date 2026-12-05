using System;

public static class Solution
{
    public static int CalculateDamage(int attack, int defense, bool critical)
    {
        // If attack is 0 or less, damage is 0
        if (attack <= 0)
        {
            return 0;
        }

        // A negative defense counts as 0
        int effectiveDefense = Math.Max(0, defense);

        // Compute damage, ensuring it is at least 1
        int damage = Math.Max(1, attack - effectiveDefense);

        // Double the damage if it is a critical hit
        if (critical)
        {
            damage *= 2;
        }

        return damage;
    }
}