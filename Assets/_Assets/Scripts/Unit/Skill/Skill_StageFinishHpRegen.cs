using System;
using UnityEngine;

public class Skill_StageFinishHpRegen : UnitSkill
{
    public override int maxStack { get; protected set; } = 10;

    private void Start()
    {
        EventDispatcher.Instance.RegisterListener(EventID.StageFinish, OnStageFinished);
    }

    public override void Apply()
    {
        if (stack > 10)
            stack = 10;
    }

    // private void OnDestroy()
    // {
    //     EventDispatcher.Instance.RemoveListener(EventID.StageFinish, OnStageFinished);
    // }

    private void OnStageFinished(Component sender, object param)
    {
        if (stack > 0)
        {
            // Recover 4% of max HP
            hero.RecoverHP(hero.stats.maxHp * 0.04f * stack);
        }
    }
}