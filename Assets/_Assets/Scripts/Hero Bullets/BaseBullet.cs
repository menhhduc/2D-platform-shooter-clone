using UnityEngine;
using System.Collections.Generic;
using System;

public class BaseBullet : MonoBehaviour
{
    public static float lifeTime = 3f;
    public static float moveSpeed;

    public AttackData attackData;

    public int autoTargetCount;
    public int piercingCount;
    public int bouncingCount;
    public int tBulletCount;
    public bool explosionDeath;
    public BulletEffect efxType;
    public ParticleSystem effect;

    private float originalDamage;
    private bool activated;
    private float timerLifeTime;
    private int lastHitTarget = Int32.MinValue;
    private List<int> hitTargets = new List<int>(0);

    protected void Update()
    {
        Move();
        TrackingDeactivate();
    }

    protected void OnCollisionEnter2D(Collision2D other)
    {
        if (bouncingCount > 0)
        {
            attackData.damage = originalDamage* 0.7f;
            bouncingCount--;
            transform.right = Vector2.Reflect(transform.right, other.contacts[0].normal);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        var hitObj = other.transform.root.gameObject;
        int hitID = hitObj.GetInstanceID();
        if (activated == false || lastHitTarget == hitID)
        {
            return;
        }

        if (hitObj.CompareTag(StaticValue.enemyTag))
        {
            BaseUnit enemy = GameController.Instance.GetEnemyByInstanceId(hitID);
            if (enemy != null && enemy.isDead)
            {
                return;
            }
            EventDispatcher.Instance.PostEvent(EventID.HitTheEnemy);
            HitEffect();

            if (enemy != null)
            {
                enemy.TakeDamage(attackData);
                Vector2 f = Vector2.one * 2f;
                f.x *= transform.right.x;
                enemy.KnockBack(f);
            }

            if (explosionDeath && (enemy == null || enemy.isDead))
            {
                ExplosionOnDeath(hitID);
            }

            if (tBulletCount > 0)
            {
                tBulletCount--;
                TBullet(hitID);
            }

            if (autoTargetCount > 0)
            {
                autoTargetCount--;
                lastHitTarget = hitID;
                hitTargets.Add(hitID);
                
                attackData.damage = originalDamage * (1f - hitTargets.Count * 0.3f);
                NextTarget();
            }
            else if (piercingCount > 0)
            {
                piercingCount--;
            }
            else
            {
                Deactivate();
            }
        }
        else if (bouncingCount <= 0)
        {
            HitEffect();
            Deactivate();
        }
    }

    public virtual void Active(Vector2 pos, Quaternion rot, float speed)
    {
        originalDamage = attackData.damage;
        moveSpeed = speed;
        transform.position = pos;
        transform.rotation = rot;
        gameObject.SetActive(true);
        activated = true;

        if (effect != null)
        {
            effect.Play();
        }
    }

    public virtual void HitEffect()
    {
        EffectController.Instance.PlayEffect(GetType().Name, transform.position);
    }

    protected virtual void Move()
    {
        transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
    }

    public virtual void Deactivate()
    {
        activated = false;
        timerLifeTime = 0f;
        lastHitTarget = Int32.MinValue;
        hitTargets.Clear();

        autoTargetCount = 0;
        piercingCount = 0;
        bouncingCount = 0;
        tBulletCount = 0;
        explosionDeath = false;

        if (effect != null)
        {
            effect.Stop(true);
            effect.Clear(true);
            effect.transform.parent = null;
            EffectController.Instance.StoreBulletEffect(efxType, effect);
            effect = null;
        }
        attackData.Reset();
        gameObject.SetActive(false);
        PoolController.Instance.bulletPool[GetType().Name].Store(this);
    }

    protected virtual void TrackingDeactivate()
    {
        timerLifeTime += Time.deltaTime;

        if (timerLifeTime >= lifeTime)
        {
            timerLifeTime = 0f;
            Deactivate();
        }
    }

    protected virtual void NextTarget()
    {
        Transform nearest = null;
        float sqrtDis = 9f; // double of 3 = 300px

        for (int i = 0; i < GameController.Instance.map.enemies.Count; i++)
        {
            if (!GameController.Instance.map.enemies[i].isDead && !hitTargets.Contains(IG_GameController.Instance.map.enemies[i].instanceId))
            {
                Vector2 v = GameController.Instance.map.enemies[i].transform.position - transform.position;

                if (v.sqrMagnitude < sqrtDis)
                {
                    sqrtDis = v.sqrMagnitude;
                    nearest = GameController.Instance.map.enemies[i].transform;
                    break;
                }
            }
        }

        if (nearest != null)
        {
            Vector3 dir = nearest.position - transform.position;
            Quaternion rot = Quaternion.FromToRotation(Vector3.right, dir);
            transform.rotation = rot;
        }
    }

    protected virtual void TBullet(int id)
    {
        var bulletUp = GameController.Instance.player.gun.CreateBullet();
        var bulletDown = GameController.Instance.player.gun.CreateBullet();
        Vector3 euler = transform.eulerAngles;

        bulletUp.attackData.damage *= 0.5f;
        bulletUp.lastHitTarget = id;
        bulletUp.Active(transform.position, Quaternion.Euler(euler.x, euler.y, euler.z + 90f), moveSpeed);
        
        bulletDown.attackData.damage *= 0.5f;
        bulletDown.lastHitTarget = id;
        bulletDown.Active(transform.position, Quaternion.Euler(euler.x, euler.y, euler.z - 90f), moveSpeed);
    }

    protected virtual void ExplosionOnDeath(int id)
    {
        for (int i = 0; i < 8; i++)
        {
            var bullet = GameController.Instance.player.gun.CreateBullet();
        }
    }
}