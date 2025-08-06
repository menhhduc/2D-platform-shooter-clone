public class Skill_HpUp : UnitSkill
{
    public override int maxStack { get; protected set; } = 10;
    
    public override void Apply()
    {
        if (stack <= 0)
            return;

        if (stack > 10)
            stack = 10;

        base.Apply();

        // +2% of base max HP then +3hp
        // hero.stats.maxHp += hero.stats.BaseStats.maxHp * 0.02f * stack + 3f;
        hero.stats.maxHp += 10f;
    }
}