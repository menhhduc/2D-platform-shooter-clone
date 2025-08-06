using UnityEngine;

public class Skill_StageFinishRecoveryUp : UnitSkill
{
    // private void Start()
    // {
    //     EventDispatcher.Instance.RegisterListener(EventID.StageFinish, OnStageFinished);
    // }

    public override void Trigger()
    {
        float lossHp = hero.stats.maxHp - hero.stats.hp;
        hero.RecoverHP(lossHp * 0.1f + 5f);
    }

    // private void OnStageFinished(Component sender, object param)
    // {
    //     float lossHp = hero.stats.maxHp - hero.stats.hp;
    //     float recoverHp = 0f;
    //
    //     if (stack <= 0)
    //     {
    //         // Recover 10% hp loss + 1hp if dont have this skill (stack == 0)
    //         recoverHp = lossHp * 0.1f + 1f;
    //     }
    //     else
    //     {
    //         // Recover 20% hp loss + 5 per each stack
    //         recoverHp = lossHp * 0.2f + 5f;
    //     }
    //
    //     hero.RecoverHP(recoverHp);
    // }
}