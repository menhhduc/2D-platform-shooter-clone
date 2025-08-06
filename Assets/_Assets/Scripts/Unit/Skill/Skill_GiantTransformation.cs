using UnityEngine;

public class Skill_GiantTransformation : UnitSkill
{
    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        hero.transform.localScale = Vector3.one * 1.25f;
        hero.stats.attack += hero.stats.attack * 0.15f;
        hero.stats.maxHp += 20;
        hero.RecoverHP(20);
    }
}