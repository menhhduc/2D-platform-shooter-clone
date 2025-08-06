using UnityEngine;

[CreateAssetMenu(fileName = "BaseUnitStats", menuName = "Scriptable Objects/BaseUnitStats")]
public class BaseUnitStats : ScriptableObject
{
    // Hp
    public float maxHp;
    public float hpRecoverFinish;
    public float hpRecoverLevelUp;

    // Attack
    public float attackRange;
    public float attackTime;

    // Critical
    public float critical;

    // Jump
    public float jumpForce;
    public byte jumpStep;

    // Move
    public float moveSpeed;
    public float moveForce;
    
    // Defense
    public float blockDamage;
    public float evasion;

    // Buff
    public float bulletSpeed;
    public float fireRate;
    public float accuracy;
}
