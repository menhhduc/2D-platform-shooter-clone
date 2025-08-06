using UnityEngine;

public abstract class BaseGun : MonoBehaviour
{
    [Header("Prefab Obj")]
    public BaseBullet bulletPrefab;
    public ParticleSystem bulletImpactPrefab;

    [Header("Gun Properties")] public int id;
    public int level;
    public float shakeForce;
    public BaseUnit owner;
    public Transform shootPoint;
    public SpriteRenderer spriteRenderer;
    public ParticleSystem muzzleFlash;
    public GunData stats;

    [Header("Skill")]
    public int spreadBullet;
    public int parallelBullet;

    [Header("Stats Path")]
    [SerializeField] protected string STATS_PATH;
    protected bool isInitialized;
    protected float lastShootTime;
    public string StatsPath => STATS_PATH;
    public bool isCanShoot => Time.time - lastShootTime > stats.fireRate;

    protected void Awake()
    {
        Initialize();
    }

    public virtual void Initialize()
    {
        PoolController.Instance.RegisterBulletPool(bulletPrefab);
        
        var path = string.Format(STATS_PATH, level);
        stats.SetData(Resources.Load<BaseGunData>(path));
        stats.ResetData();
        isInitialized = true;
    }

    public abstract void Shoot();

    public BaseBullet CreateBullet()
    {
        BaseBullet bullet = PoolController.Instance.bulletPool[bulletPrefab.GetType().Name].New();

        if (bullet == null)
        {
            bullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation, null);
        }

        bullet.attackData.SetStats(owner.stats);
        bullet.attackData.isCritical = owner.CalculateCritical();
        return bullet;
    }
}