public class Skill_SuperEvasion : UnitSkill
{
    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        // +10% of base evasion
        hero.stats.evasion += 0.1f;
    }
}