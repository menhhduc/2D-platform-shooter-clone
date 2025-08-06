using UnityEngine;

public class Skill_DamageUpLv1 : UnitSkill
{
    public override int maxStack { get; protected set; } = 4;

    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        // +5% of base damage (hero + gun) per each stack, max 20%
        stack = stack > 4 ? 4 : stack;
        hero.stats.attack += (hero.stats.BaseStats.attack + hero.gun.stats.BaseStats.damage) * 0.05f * stack;
    }
}