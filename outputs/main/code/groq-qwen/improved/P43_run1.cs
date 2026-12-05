public static class Solution
{
    public static int CalculateDamage(int attack, int defense, bool critical)
    {
        if (attack <= 0) return 0;
        int def = defense < 0 ? 0 : defense;
        int dmg = attack - def;
        if (dmg < 1) dmg = 1;
        if (critical) dmg *= 2;
        return dmg;
    }
}