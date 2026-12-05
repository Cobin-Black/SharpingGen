using System;

public static class Solution
{
    public static int CalculateDamage(int attack, int defense, bool critical)
    {
        if (attack <= 0)
        {
            return 0;
        }

        int effectiveDefense = Math.Max(0, defense);
        int damage = Math.Max(1, attack - effectiveDefense);

        if (critical)
        {
            damage *= 2;
        }

        return damage;
    }
}