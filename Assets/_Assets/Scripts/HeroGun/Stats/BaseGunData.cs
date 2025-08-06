using UnityEngine;
using UnityEditor;
using Unity.VisualScripting;


[CreateAssetMenu(fileName = "SO_BaseGunData", menuName = "Scriptable Objects/SO_BaseGunData")]
public class BaseGunData : ScriptableObject
{
    public int shotPerAttack;
    public int bulletPerShot;
    public float delay;
    public float speed;
    public float critical;
    public float damage;
    public float fireRate;
    public float spreadAngle;
}
