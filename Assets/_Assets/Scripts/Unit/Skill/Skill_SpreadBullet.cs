public class Skill_SpreadBullet : UnitSkill
{
    public override int maxStack { get; protected set; } = 3;

    //BulletAffect
    public override void Apply()
    {
        if (stack <= 0)
            stack = 1;

        if (stack > 3)
            stack = 3;

        hero.gun.stats.bulletSpreadAngle = 30;
        hero.gun.spreadBullet = stack * 2 + 1; // 3 5 7
    }
}