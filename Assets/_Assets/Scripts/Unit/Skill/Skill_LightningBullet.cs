using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill_LightningBullet : UnitSkill
{
    private AttackData atkData;

    public override void Apply()
    {
        atkData.Reset();
        atkData.damage = hero.stats.attackTime * 0.2f;
    }

    public override void Trigger()
    {
        StopAllCoroutines();
        StartCoroutine(LightingStrike());
    }

    IEnumerator LightingStrike()
    {
        var enemies = GameController.Instance.GetEnemiesInRange(hero.centerPoint.position, 5f);

        for (int i = 0; i < enemies.Count; i++)
        {
            EffectController.Instance.lightingEffect.startPoint = hero.gun.shootPoint;
            EffectController.Instance.lightingEffect.endPoint = enemies[i].centerPoint;
            EffectController.Instance.lightingEffect.Active(true);
            enemies[i].TakeDamage(atkData);
            
            yield return Yielder.Get(0.2f);
        }

        EffectController.Instance.lightingEffect.Active(false);
    }
}