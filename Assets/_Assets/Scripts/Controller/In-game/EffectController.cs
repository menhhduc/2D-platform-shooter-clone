using UnityEngine;
using System.Collections.Generic;

public class EffectController : Singleton<EffectController>
{
    [Header("Preload FX Prefab")]
    public ParticleSystem batExplosionSmallPrefab;

    public ParticleSystem batExplosionLargePrefab;
    public ParticleSystem spiderExplosionSmallPrefab;
    public ParticleSystem spiderExplosionLargePrefab;

    [Header("")]
    public ParticleSystem bulletEffectPoisonPrefab;

    public ParticleSystem bulletEffectIcePrefab;
    public ParticleSystem bulletEffectLightingPrefab;

    [Header("")]
    public Tesla lightingEffect;

    [Header("")]
    public ParticleSystem iceAffactionPrefab;

    public ParticleSystem poisonAffactionPrefab;

    [Header("")]
    public TextDamage textDamagePrefab;

    private Dictionary<string, ParticleSystem> effects = new Dictionary<string, ParticleSystem>();
    private ObjectPooling<ParticleSystem> poolBulletEffectPoison = new ObjectPooling<ParticleSystem>(0);
    private ObjectPooling<ParticleSystem> poolBulletEffectIce = new ObjectPooling<ParticleSystem>(0);
    private ObjectPooling<ParticleSystem> poolBulletEffectLighting = new ObjectPooling<ParticleSystem>(0);

    private ObjectPooling<ParticleSystem> poolIceAffectionFx = new ObjectPooling<ParticleSystem>(0);
    private ObjectPooling<ParticleSystem> poolPoisonAffectionFx = new ObjectPooling<ParticleSystem>(0);
    private ObjectPooling<TextDamage> textDamagePool = new ObjectPooling<TextDamage>();

    private void Awake()
    {
        RegisterBulletEffect("batExplosionSmall", batExplosionSmallPrefab);
        RegisterBulletEffect("batExplosionLargePrefab", batExplosionLargePrefab);
        RegisterBulletEffect("spiderExplosionSmallPrefab", spiderExplosionSmallPrefab);
        RegisterBulletEffect("spiderExplosionLargePrefab", spiderExplosionLargePrefab);
    }

    public void SpawnTextDamage(Vector3 position, float damage, TextDamageType type)
    {
        var textDamage = textDamagePool.New();

        if (textDamage == null)
            textDamage = Instantiate(textDamagePrefab, position, Quaternion.identity, transform);

        textDamage.Active(position, damage, type);
    }

    public void StoreTextDamage(TextDamage txtDmg)
    {
        textDamagePool.Store(txtDmg);
    }

    public ParticleSystem GetBulletEffect(BulletEffect effect)
    {
        ParticleSystem efx = null;

        if (effect == BulletEffect.Ice)
        {
            efx = poolBulletEffectIce.New();

            if (efx == null)
                efx = Instantiate(bulletEffectIcePrefab);
        }
        else if (effect == BulletEffect.Lighting)
        {
            efx = poolBulletEffectLighting.New();

            if (efx == null)
                efx = Instantiate(bulletEffectLightingPrefab);
        }
        else if (effect == BulletEffect.Poison)
        {
            efx = poolBulletEffectPoison.New();

            if (efx == null)
                efx = Instantiate(bulletEffectPoisonPrefab);
        }

        return efx;
    }

    public ParticleSystem GetIceAffectionFx()
    {
        var ice = poolIceAffectionFx.New();

        if (ice == null)
            ice = Instantiate(iceAffactionPrefab);

        return ice;
    }

    public void StoreIceAffectionFx(ParticleSystem ice)
    {
        ice.Stop(true);
        poolIceAffectionFx.Store(ice);
    }

    public ParticleSystem GetPoisonAffectionFx()
    {
        var poison = poolPoisonAffectionFx.New();

        if (poison == null)
            poison = Instantiate(poisonAffactionPrefab);

        return poison;
    }

    public void StorePoisonAffectionFx(ParticleSystem poison)
    {
        poison.Stop(true);
        poolPoisonAffectionFx.Store(poison);
    }

    public void StoreBulletEffect(BulletEffect effectType, ParticleSystem efx)
    {
        if (efx == null)
            return;

        if (effectType == BulletEffect.Ice)
        {
            poolBulletEffectIce.Store(efx);
        }
        else if (effectType == BulletEffect.Lighting)
        {
            poolBulletEffectLighting.Store(efx);
        }
        else if (effectType == BulletEffect.Poison)
        {
            poolBulletEffectPoison.Store(efx);
        }
    }

    public void RegisterBulletEffect(string type, ParticleSystem efx)
    {
        if (!effects.ContainsKey(type) && efx != null)
        {
            effects[type] = Instantiate(efx, transform.position, Quaternion.identity, transform);
        }
    }

    public void PlayEffect(string type, Vector3 position)
    {
        if (!effects.ContainsKey(type))
            return;

        effects[type].transform.position = position;
        effects[type].Play();
    }
}
