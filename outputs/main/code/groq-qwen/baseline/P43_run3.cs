public static class Solution
{
    public static int CalculateDamage(int attack, int defense, bool critical)
    {
        if (attack <= 0)
            return 0;

        // Negative defense counts as 0
        int effectiveDefense = Math.Max(0, defense);

        // Damage is attack - effectiveDefense, but at least 1
        int damage = Math.Max(1, attack - effectiveDefense);

        // If critical, double the damage
        if (critical)
            damage *= 2;

        return damage;
    }
}