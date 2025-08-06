public enum BulletEffect
{
    Poison,
    Ice,
    Lighting
}

public enum UnitState
{
    Standing,
    Moving,
    Jumping,
    Dead
}

public enum PathShape
{
    A,
    B,
    C,
    D,
    E,
}


public enum SkillName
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
}


public enum TextDamageType
{
    Normal,
    Warning,
    Danger
}

public enum Talent
{
    HP = 0,
    Attack,
    Recover,
    Block,
    AttackSpeed,
    HpRecoverLvlUp,
    MoveSpeed,
    JumpRange
}

public enum AIMoveBehavior
{
    Chasing,
    PatrolRandom
}
