using UnityEngine;
using System;


[Serializable]
public class GunData
{
    [SerializeField] private BaseGunData baseData;
    public int shotPerAttack = 1;
    public int bulletPerShot;
    public float delay;
    public float speed;
    public float critical;
    public float damage;
    public float fireRate;
    public float spreadAngle;

    public BaseGunData BaseData => baseData;

    public void SetData(BaseGunData loadedBaseData)
    {
        baseData = loadedBaseData;
    }

    public void ResetData()
    {
        shotPerAttack = baseData.shotPerAttack;
        damage = baseData.damage;
        speed = baseData.speed;
        fireRate = baseData.fireRate;
        bulletPerShot = baseData.bulletPerShot;
        critical = baseData.critical;
        spreadAngle = baseData.spreadAngle;
    }
}
