public class Skill_AttackSpeedUpLv1 : UnitSkill
{
    public override int maxStack { get; protected set; } = 4;
    
    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        // +5% of base fireRate per each stack, max 20%
        stack = stack > 4 ? 4 : stack;
        hero.gun.stats.fireRate -= hero.gun.stats.BaseStats.fireRate * 0.05f * stack;
    }
}