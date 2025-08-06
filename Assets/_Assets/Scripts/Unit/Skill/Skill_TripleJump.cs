public class Skill_TripleJump : UnitSkill
{
    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        hero.stats.jumpStep = 3;
    }
}