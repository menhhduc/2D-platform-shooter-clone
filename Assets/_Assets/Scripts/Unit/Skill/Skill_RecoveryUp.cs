using System;
using UnityEngine;

public class Skill_RecoveryUp : UnitSkill
{
    private void Start()
    {
        EventDispatcher.Instance.RegisterListener(EventID.EnemyDied, OnEnemyDied);
    }

    private void OnEnemyDied(Component sender, object param)
    {
        if (stack > 0)
        {
            // hero.RecoverHP(hero.stats.BaseStats.maxHp * 0.015f + 2f);
            hero.RecoverHP(hero.stats.hp * 0.007f + 0.5f);
        }
    }
}