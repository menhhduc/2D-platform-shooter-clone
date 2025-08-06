using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill_EnenmyBulletSlow : UnitSkill
{
    public override void Apply()
    {
        BaseEnemyBullet.moveSpeedScale = 0.85f;
    }
}
