using System;
using UnityEngine;

[Serializable]
public class UnitStats
{
    [SerializeField]
    private BaseUnitStats baseStats;

    public BaseUnitStats BaseStats => baseStats;

    public float hp;
    public float maxHp;
    public float hpRecoverStageFinish;
    public float hpRecoverLevelUp;
    public float attackRange = 100f;
    public float attackTime = 2f;
    public float critical;
    public float jumpForce = 1000f;
    public byte jumpStep = 1;
    public float moveSpeed;
    public float moveForce;

    public float blockDamage;
    public float evasion;

    public float bulletSpeed;
    public float fireRate;
    public float accuracy;

    public void SetBaseStats(BaseUnitStats loadedBaseStats)
    {
        baseStats = loadedBaseStats;
    }

    public void Reset()
    {
        maxHp = baseStats.maxHp;
        hpRecoverStageFinish = baseStats.hpRecoverFinish;
        hpRecoverLevelUp = baseStats.hpRecoverLevelUp;

        attackRange = baseStats.attackRange;
        attackTime = baseStats.attackTime;
        critical = baseStats.critical;
        jumpForce = baseStats.jumpForce;
        jumpStep = baseStats.jumpStep;
        moveSpeed = baseStats.moveSpeed;
        moveForce = baseStats.moveForce;
        bulletSpeed = baseStats.bulletSpeed;
        fireRate = baseStats.fireRate; // Only use in enemy, Player use firerate of Gun
        accuracy = baseStats.accuracy;
    }
}