public static class Solution
{
    public static int CalculateDamage(int attack, int defense, bool critical)
    {
        if (attack <= 0) return 0;

        int effectiveDefense = Math.Max(defense, 0);
        int damage = attack - effectiveDefense;
        if (damage < 1) damage = 1;

        if (critical) damage *= 2;
        return damage;
    }
}