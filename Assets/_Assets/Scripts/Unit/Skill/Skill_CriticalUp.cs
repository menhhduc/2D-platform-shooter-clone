public class Skill_CriticalUp : UnitSkill
{
    public override int maxStack { get; protected set; } = 3;

    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        // +5% of base critical (hero + gun) per each stack, max 15%
        stack = stack > 3 ? 3 : stack;
        hero.stats.critical += (hero.stats.BaseStats.critical + hero.gun.stats.BaseStats.critical) * 0.05f * stack;
    }
}