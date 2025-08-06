using UnityEngine;

public class Skill_TinyTransformation : UnitSkill
{
    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        hero.transform.localScale = Vector3.one * 0.85f;
        hero.stats.evasion += 0.05f;
    }
}