using UnityEngine;

public class Skill_ExtraShot : UnitSkill
{
    public override int maxStack { get; protected set; } = 3;

    public override void Apply()
    {
        if (stack <= 0)
            return;

        if (stack > 3)
            stack = 3;

        base.Apply();

        int bullet = hero.gun.stats.BaseStats.shotPerAttack + stack;
        hero.gun.stats.shotPerAttack = bullet > 3 ? 3 : bullet;
        hero.gun.stats.delayEachBullet = 0.06f;
    }
}