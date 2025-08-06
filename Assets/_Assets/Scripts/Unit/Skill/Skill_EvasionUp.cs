public class Skill_EvasionUp : UnitSkill
{
    public override int maxStack { get; protected set; } = 4;

    public override void Apply()
    {
        if (stack <= 0)
            return;

        stack = stack > 4 ? 4 : stack;

        // +4% of base evasion per each stack, max 16%
        // hero.stats.evasion += hero.stats.BaseStats.evasion * 0.04f * stack;

        // +5% evasion max 20%
        hero.stats.evasion += 0.05f * stack;
    }
}