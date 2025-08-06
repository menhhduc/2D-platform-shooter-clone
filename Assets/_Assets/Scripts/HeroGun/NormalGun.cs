using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class NormalGun : BaseGun
{
    private int shootCount = 0;

    public override void Shoot()
    {
        if (!isInitialized) return;

        shootCount++;
        if (shootCount == 4)
        {
            if (owner.skillGroup.LightningBullet != null)
            {
                owner.skillGroup.LightningBullet.Trigger();
            }

            shootCount = 0;
        }

        if (stats.shotPerAttack <= 1)
        {
            DoTheShoot(0);
        }
        else
        {
            StartCoroutine(MultipleShot());
        }

        muzzleFlash.Play();
        if (Random.Range(0, 100) < 20 && owner.skillGroup.CloneSummon != null && owner.skillGroup.CloneSummon.stack > 0)
        {
            owner.skillGroup.CloneSummon.stack = 0;
        }
    }

    private IEnumerator MultipleShot()
    {
        int shootCount = 0;

        while (shootCount < stats.shotPerAttack)
        {
            DoTheShoot(shotCount);
            shotCount++;
            lastShootTime = Time.time;
            yield return Yielder.Get(stats.delayEachBullet);
        }
    }

    private void DoTheShoot(int bulletIndex)
    {
        if (spreadBullet == 0 && parallelBullet == 0)
        {
            SpawnSingleBullet(bulletIndex);
        }
        // else if (spreadBullet > 0)
        // {
        //     if (parallelBullet > 0)
        //     {
        //         SpawnParallelBullet(bulletIndex, parallelBullet);
        //         SpawnSpreadBullet(bulletIndex, spreadBullet);
        //     }
        //     else
        //     {
        //         SpawnSpreadBullet(bulletIndex, spreadBullet);
        //     }
        // }
        // else
        // {
        //     SpawnParallelBullet(bulletIndex, parallelBullet);       
        // }
        AddShake();
    }

    private void SpawnSingleBullet(int bulletIndex)
    {
        lastShootTime = Time.time;
        BaseBullet bullet = CreateBulletWithSKill();
        bullet.attackData.damage *= bulletIndex == 0 ? 1f : 0.3f;
        bullet.Active(shootPoint.position, shootPoint.rotation, stats.speed);
    }

    private void AddShake()
    {
        if (shakeForce > 0f)
        {
            CameraFollow.Instance.AddShake(shakeForce, 0.1f);
        }
    }
}
