using System.Collections.Generic;
using UnityEngine;

public class UnitSkillGroup : MonoBehaviour
{
    public UnitSkill ExtraShot; //

    public UnitSkill AutoTargetBullet; //
    public UnitSkill ParallelShot; //
    public UnitSkill PiercingBullet; //
    public UnitSkill WallBounceBullet; //
    public UnitSkill SpreadBullet; //

    public UnitSkill LightningBullet;
    public UnitSkill IceBullet;
    public UnitSkill PoisonBullet;

    public UnitSkill DamageUpLv1; //
    public UnitSkill DamageUpLv2; //
    public UnitSkill AttackSpeedUpLv1; //
    public UnitSkill AttackSpeedUpLv2; //
    public UnitSkill AttackSpeedUpLowHP; //
    public UnitSkill DamageUpLowHP; //
    public UnitSkill HpUp; //
    public UnitSkill CriticalUp; //
    public UnitSkill RecoveryUp; //

    public UnitSkill ExtraLife; //
    public UnitSkill Invisibility; //
    public UnitSkill Shield;

    public UnitSkill StageFinishRecoveryUp; //
    public UnitSkill StageFinishHpRegen; //
    public UnitSkill EvasionUp; //

    public UnitSkill DefenseUp;
    public UnitSkill ExperienceUp;
    public UnitSkill ExtraGold;

    public UnitSkill TBullet; //
    public UnitSkill ExplosionOnDeath; //
    public UnitSkill SuperEvasion; //

    public UnitSkill EnenmyBulletSlow;

    public UnitSkill CloneSummon; //
    public UnitSkill TripleJump; //
    public UnitSkill GiantTransformation; //
    public UnitSkill TinyTransformation; //

    private List<UnitSkill> arrSkill = null;

    public readonly SkillName[] arrSkillName = new[]
    {
        SkillName.ExtraShot,
        SkillName.AutoTargetBullet,
        SkillName.ParallelShot,
        SkillName.PiercingBullet,
        SkillName.WallBounceBullet,
        SkillName.SpreadBullet,
        SkillName.LightningBullet,
        SkillName.IceBullet,
        SkillName.PoisonBullet,
        SkillName.DamageUpLv1,
        SkillName.DamageUpLv2,
        SkillName.AttackSpeedUpLv1,
        SkillName.AttackSpeedUpLv2,
        SkillName.AttackSpeedUpLowHP,
        SkillName.DamageUpLowHP,
        SkillName.HpUp,
        SkillName.CriticalUp,
        SkillName.RecoveryUp,
        SkillName.ExtraLife,
        SkillName.Invisibility,
        SkillName.Shield,
        SkillName.StageFinishRecoveryUp,
        SkillName.StageFinishHpRegen,
        SkillName.EvasionUp,
        SkillName.DefenseUp,
        SkillName.ExperienceUp,
        SkillName.ExtraGold,
        SkillName.TBullet,
        SkillName.ExplosionOnDeath,
        SkillName.SuperEvasion,
        SkillName.EnenmyBulletSlow,
        SkillName.CloneSummon,
        SkillName.TripleJump,
        SkillName.GiantTransformation,
        SkillName.TinyTransformation
    };

    public List<UnitSkill> GetListSkill()
    {
        if (true)
        {
            arrSkill = new List<UnitSkill>()
            {
                ExtraShot,
                AutoTargetBullet,
                ParallelShot,
                PiercingBullet,
                WallBounceBullet,
                SpreadBullet,
                LightningBullet,
                IceBullet,
                PoisonBullet,
                DamageUpLv1,
                DamageUpLv2,
                AttackSpeedUpLv1,
                AttackSpeedUpLv2,
                AttackSpeedUpLowHP,
                DamageUpLowHP,
                HpUp,
                CriticalUp,
                RecoveryUp,
                ExtraLife,
                Invisibility,
                Shield,
                StageFinishRecoveryUp,
                StageFinishHpRegen,
                EvasionUp,
                DefenseUp,
                ExperienceUp,
                ExtraGold,
                TBullet,
                ExplosionOnDeath,
                SuperEvasion,
                EnenmyBulletSlow,
                CloneSummon,
                TripleJump,
                GiantTransformation,
                TinyTransformation
            };
        }

        return arrSkill;
    }

    public UnitSkill AddSkill(SkillName skillName)
    {
        switch (skillName)
        {
            case SkillName.ExtraShot:
                InitializeSkill<Skill_ExtraShot>(ref ExtraShot, SkillName.ExtraShot);
                return ExtraShot;
            case SkillName.AutoTargetBullet:
                InitializeSkill<Skill_AutoTargetBullet>(ref AutoTargetBullet, SkillName.AutoTargetBullet);
                return AutoTargetBullet;
            case SkillName.ParallelShot:
                InitializeSkill<Skill_ParallelShot>(ref ParallelShot, SkillName.ParallelShot);
                return ParallelShot;
            case SkillName.PiercingBullet:
                InitializeSkill<Skill_PiercingBullet>(ref PiercingBullet, SkillName.PiercingBullet);
                return PiercingBullet;
            case SkillName.WallBounceBullet:
                InitializeSkill<Skill_WallBounceBullet>(ref WallBounceBullet, SkillName.WallBounceBullet);
                return WallBounceBullet;
            case SkillName.SpreadBullet:
                InitializeSkill<Skill_SpreadBullet>(ref SpreadBullet, SkillName.SpreadBullet);
                return SpreadBullet;
            case SkillName.LightningBullet:
                InitializeSkill<Skill_LightningBullet>(ref LightningBullet, SkillName.LightningBullet);
                return LightningBullet;
            case SkillName.IceBullet:
                InitializeSkill<Skill_IceBullet>(ref IceBullet, SkillName.IceBullet);
                return IceBullet;
            case SkillName.PoisonBullet:
                InitializeSkill<Skill_PoisonBullet>(ref PoisonBullet, SkillName.PoisonBullet);
                return PoisonBullet;
            case SkillName.DamageUpLv1:
                InitializeSkill<Skill_DamageUpLv1>(ref DamageUpLv1, SkillName.DamageUpLv1);
                return DamageUpLv1;
            case SkillName.DamageUpLv2:
                InitializeSkill<Skill_DamageUpLv2>(ref DamageUpLv2, SkillName.DamageUpLv2);
                return DamageUpLv2;
            case SkillName.AttackSpeedUpLv1:
                InitializeSkill<Skill_AttackSpeedUpLv1>(ref AttackSpeedUpLv1, SkillName.AttackSpeedUpLv1);
                return AttackSpeedUpLv1;
            case SkillName.AttackSpeedUpLv2:
                InitializeSkill<Skill_AttackSpeedUpLv2>(ref AttackSpeedUpLv2, SkillName.AttackSpeedUpLv2);
                return AttackSpeedUpLv2;
            case SkillName.AttackSpeedUpLowHP:
                InitializeSkill<Skill_AttackSpeedUpLowHP>(ref AttackSpeedUpLowHP, SkillName.AttackSpeedUpLowHP);
                return AttackSpeedUpLowHP;
            case SkillName.DamageUpLowHP:
                InitializeSkill<Skill_DamageUpLowHP>(ref DamageUpLowHP, SkillName.DamageUpLowHP);
                return DamageUpLowHP;
            case SkillName.HpUp:
                InitializeSkill<Skill_HpUp>(ref HpUp, SkillName.HpUp);
                return HpUp;
            case SkillName.CriticalUp:
                InitializeSkill<Skill_CriticalUp>(ref CriticalUp, SkillName.CriticalUp);
                return CriticalUp;
            case SkillName.RecoveryUp:
                InitializeSkill<Skill_RecoveryUp>(ref RecoveryUp, SkillName.RecoveryUp);
                return RecoveryUp;
            case SkillName.ExtraLife:
                InitializeSkill<Skill_ExtraLife>(ref ExtraLife, SkillName.ExtraLife);
                return ExtraLife;
            case SkillName.Invisibility:
                InitializeSkill<Skill_Invisibility>(ref Invisibility, SkillName.Invisibility);
                return Invisibility;
            case SkillName.Shield:
                InitializeSkill<Skill_Shield>(ref Shield, SkillName.Shield);
                return Shield;
            case SkillName.StageFinishRecoveryUp:
                InitializeSkill<Skill_StageFinishRecoveryUp>(ref StageFinishRecoveryUp, SkillName.StageFinishRecoveryUp);
                return StageFinishRecoveryUp;
            case SkillName.StageFinishHpRegen:
                InitializeSkill<Skill_StageFinishHpRegen>(ref StageFinishHpRegen, SkillName.StageFinishHpRegen);
                return StageFinishHpRegen;
            case SkillName.EvasionUp:
                InitializeSkill<Skill_EvasionUp>(ref EvasionUp, SkillName.EvasionUp);
                return EvasionUp;
            case SkillName.DefenseUp:
                InitializeSkill<Skill_DefenseUp>(ref DefenseUp, SkillName.DefenseUp);
                return DefenseUp;
            case SkillName.ExperienceUp:
                InitializeSkill<Skill_ExperienceUp>(ref ExperienceUp, SkillName.ExperienceUp);
                return ExperienceUp;
            case SkillName.ExtraGold:
                InitializeSkill<Skill_ExtraGold>(ref ExtraGold, SkillName.ExtraGold);
                return ExtraGold;
            case SkillName.TBullet:
                InitializeSkill<Skill_TBullet>(ref TBullet, SkillName.TBullet);
                return TBullet;
            case SkillName.ExplosionOnDeath:
                InitializeSkill<Skill_ExplosionOnDeath>(ref ExplosionOnDeath, SkillName.ExplosionOnDeath);
                return ExplosionOnDeath;
            case SkillName.SuperEvasion:
                InitializeSkill<Skill_SuperEvasion>(ref SuperEvasion, SkillName.SuperEvasion);
                return SuperEvasion;
            case SkillName.EnenmyBulletSlow:
                InitializeSkill<Skill_EnenmyBulletSlow>(ref EnenmyBulletSlow, SkillName.EnenmyBulletSlow);
                return EnenmyBulletSlow;
            case SkillName.CloneSummon:
                InitializeSkill<Skill_CloneSummon>(ref CloneSummon, SkillName.CloneSummon);
                return CloneSummon;
            case SkillName.TripleJump:
                InitializeSkill<Skill_TripleJump>(ref TripleJump, SkillName.TripleJump);
                return TripleJump;
            case SkillName.GiantTransformation:
                InitializeSkill<Skill_GiantTransformation>(ref GiantTransformation, SkillName.GiantTransformation);
                return GiantTransformation;
            case SkillName.TinyTransformation:
                InitializeSkill<Skill_TinyTransformation>(ref TinyTransformation, SkillName.TinyTransformation);
                return TinyTransformation;
            default:
                return null;
        }
    }

    public UnitSkill SetSkill(SkillName skillName, int stack)
    {
        switch (skillName)
        {
            case SkillName.ExtraShot:
                InitializeSkill<Skill_ExtraShot>(ref ExtraShot, SkillName.ExtraShot, stack);
                return ExtraShot;
            case SkillName.AutoTargetBullet:
                InitializeSkill<Skill_AutoTargetBullet>(ref AutoTargetBullet, SkillName.AutoTargetBullet, stack);
                return AutoTargetBullet;
            case SkillName.ParallelShot:
                InitializeSkill<Skill_ParallelShot>(ref ParallelShot, SkillName.ParallelShot, stack);
                return ParallelShot;
            case SkillName.PiercingBullet:
                InitializeSkill<Skill_PiercingBullet>(ref PiercingBullet, SkillName.PiercingBullet, stack);
                return PiercingBullet;
            case SkillName.WallBounceBullet:
                InitializeSkill<Skill_WallBounceBullet>(ref WallBounceBullet, SkillName.WallBounceBullet, stack);
                return WallBounceBullet;
            case SkillName.SpreadBullet:
                InitializeSkill<Skill_SpreadBullet>(ref SpreadBullet, SkillName.SpreadBullet, stack);
                return SpreadBullet;
            case SkillName.LightningBullet:
                InitializeSkill<Skill_LightningBullet>(ref LightningBullet, SkillName.LightningBullet, stack);
                return LightningBullet;
            case SkillName.IceBullet:
                InitializeSkill<Skill_IceBullet>(ref IceBullet, SkillName.IceBullet, stack);
                return IceBullet;
            case SkillName.PoisonBullet:
                InitializeSkill<Skill_PoisonBullet>(ref PoisonBullet, SkillName.PoisonBullet, stack);
                return PoisonBullet;
            case SkillName.DamageUpLv1:
                InitializeSkill<Skill_DamageUpLv1>(ref DamageUpLv1, SkillName.DamageUpLv1, stack);
                return DamageUpLv1;
            case SkillName.DamageUpLv2:
                InitializeSkill<Skill_DamageUpLv2>(ref DamageUpLv2, SkillName.DamageUpLv2, stack);
                return DamageUpLv2;
            case SkillName.AttackSpeedUpLv1:
                InitializeSkill<Skill_AttackSpeedUpLv1>(ref AttackSpeedUpLv1, SkillName.AttackSpeedUpLv1, stack);
                return AttackSpeedUpLv1;
            case SkillName.AttackSpeedUpLv2:
                InitializeSkill<Skill_AttackSpeedUpLv2>(ref AttackSpeedUpLv2, SkillName.AttackSpeedUpLv2, stack);
                return AttackSpeedUpLv2;
            case SkillName.AttackSpeedUpLowHP:
                InitializeSkill<Skill_AttackSpeedUpLowHP>(ref AttackSpeedUpLowHP, SkillName.AttackSpeedUpLowHP, stack);
                return AttackSpeedUpLowHP;
            case SkillName.DamageUpLowHP:
                InitializeSkill<Skill_DamageUpLowHP>(ref DamageUpLowHP, SkillName.DamageUpLowHP, stack);
                return DamageUpLowHP;
            case SkillName.HpUp:
                InitializeSkill<Skill_HpUp>(ref HpUp, SkillName.HpUp, stack);
                return HpUp;
            case SkillName.CriticalUp:
                InitializeSkill<Skill_CriticalUp>(ref CriticalUp, SkillName.CriticalUp, stack);
                return CriticalUp;
            case SkillName.RecoveryUp:
                InitializeSkill<Skill_RecoveryUp>(ref RecoveryUp, SkillName.RecoveryUp, stack);
                return RecoveryUp;
            case SkillName.ExtraLife:
                InitializeSkill<Skill_ExtraLife>(ref ExtraLife, SkillName.ExtraLife, stack);
                return ExtraLife;
            case SkillName.Invisibility:
                InitializeSkill<Skill_Invisibility>(ref Invisibility, SkillName.Invisibility, stack);
                return Invisibility;
            case SkillName.Shield:
                InitializeSkill<Skill_Shield>(ref Shield, SkillName.Shield, stack);
                return Shield;
            case SkillName.StageFinishRecoveryUp:
                InitializeSkill<Skill_StageFinishRecoveryUp>(ref StageFinishRecoveryUp, SkillName.StageFinishRecoveryUp, stack);
                return StageFinishRecoveryUp;
            case SkillName.StageFinishHpRegen:
                InitializeSkill<Skill_StageFinishHpRegen>(ref StageFinishHpRegen, SkillName.StageFinishHpRegen, stack);
                return StageFinishHpRegen;
            case SkillName.EvasionUp:
                InitializeSkill<Skill_EvasionUp>(ref EvasionUp, SkillName.EvasionUp, stack);
                return EvasionUp;
            case SkillName.DefenseUp:
                InitializeSkill<Skill_DefenseUp>(ref DefenseUp, SkillName.DefenseUp, stack);
                return DefenseUp;
            case SkillName.ExperienceUp:
                InitializeSkill<Skill_ExperienceUp>(ref ExperienceUp, SkillName.ExperienceUp, stack);
                return ExperienceUp;
            case SkillName.ExtraGold:
                InitializeSkill<Skill_ExtraGold>(ref ExtraGold, SkillName.ExtraGold, stack);
                return ExtraGold;
            case SkillName.TBullet:
                InitializeSkill<Skill_TBullet>(ref TBullet, SkillName.TBullet, stack);
                return TBullet;
            case SkillName.ExplosionOnDeath:
                InitializeSkill<Skill_ExplosionOnDeath>(ref ExplosionOnDeath, SkillName.ExplosionOnDeath, stack);
                return ExplosionOnDeath;
            case SkillName.SuperEvasion:
                InitializeSkill<Skill_SuperEvasion>(ref SuperEvasion, SkillName.SuperEvasion, stack);
                return SuperEvasion;
            case SkillName.EnenmyBulletSlow:
                InitializeSkill<Skill_EnenmyBulletSlow>(ref EnenmyBulletSlow, SkillName.EnenmyBulletSlow, stack);
                return EnenmyBulletSlow;
            case SkillName.CloneSummon:
                InitializeSkill<Skill_CloneSummon>(ref CloneSummon, SkillName.CloneSummon, stack);
                return CloneSummon;
            case SkillName.TripleJump:
                InitializeSkill<Skill_TripleJump>(ref TripleJump, SkillName.TripleJump, stack);
                return TripleJump;
            case SkillName.GiantTransformation:
                InitializeSkill<Skill_GiantTransformation>(ref GiantTransformation, SkillName.GiantTransformation, stack);
                return GiantTransformation;
            case SkillName.TinyTransformation:
                InitializeSkill<Skill_TinyTransformation>(ref TinyTransformation, SkillName.TinyTransformation, stack);
                return TinyTransformation;
            default:
                return null;
        }
    }

    public void InitializeSkill<T>(ref UnitSkill currentSkillRef, SkillName skillName) where T : UnitSkill
    {
        if (currentSkillRef == null)
        {
            currentSkillRef = gameObject.AddComponent<T>();
            currentSkillRef.skillName = skillName;
        }

        currentSkillRef.stack += 1;
    }

    public void InitializeSkill<T>(ref UnitSkill currentSkillRef, SkillName skillName, int stack) where T : UnitSkill
    {
        if (currentSkillRef == null)
        {
            currentSkillRef = gameObject.AddComponent<T>();
            currentSkillRef.skillName = skillName;
        }

        currentSkillRef.stack = stack;
    }
}