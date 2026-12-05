using System;

public static class Solution
{
    public static int CalculateDamage(int attack, int defense, bool critical)
    {
        if (attack <= 0) return 0;

        int effDefense = defense < 0 ? 0 : defense;
        int damage = attack - effDefense;
        if (damage < 1) damage = 1;
        if (critical) damage *= 2;
        return damage;
    }
}