using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolController : Singleton<PoolController>
{
    public Dictionary<string, ObjectPooling<BaseBullet>> bulletPool = new Dictionary<string, ObjectPooling<BaseBullet>>();
    private Dictionary<string, ObjectPooling<BaseBullet>> enemyBulletPool = new Dictionary<string, ObjectPooling<BaseBullet>>();

    public void RegisterBulletPool(BaseBullet bullet)
    {
        if (bullet == null)
            return;

        ObjectPooling<BaseBullet> pool = new ObjectPooling<BaseBullet>();
        bulletPool[bullet.GetType().Name] = pool;
    }

    public void RegisterEnemyBulletPool(BaseBullet bullet)
    {
        if (bullet == null)
            return;

        ObjectPooling<BaseBullet> pool = new ObjectPooling<BaseBullet>();
        enemyBulletPool[bullet.GetType().Name] = pool;
    }


    public void StoreEnemyBullet(string bulletName, BaseBullet bullet)
    {
        string bName = bullet.GetType().Name;

        if (!enemyBulletPool.ContainsKey(bName))
        {
            ObjectPooling<BaseBullet> pool = new ObjectPooling<BaseBullet>();
            enemyBulletPool[bName] = pool;
        }

        enemyBulletPool[bName].Store(bullet);
    }

    public BaseBullet GetEnemyBullet(string bulletName)
    {
        if (enemyBulletPool.ContainsKey(bulletName))
        {
            return enemyBulletPool[bulletName].New();
        }
        else
        {
            return null;
        }
    }
}