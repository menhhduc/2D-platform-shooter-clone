public class Skill_ParallelShot : UnitSkill
{
    public override int maxStack { get; protected set; } = 4;

    //BulletAffect
    public override void Apply()
    {
        if (stack < 0)
            stack = 1;

        if (stack > 4)
            stack = 4;

        hero.gun.parallelBullet = stack + 1; //5 bullets
    }
}