using UnityEngine;
using System.Collections.Generic;
using Spine.Unity;
using DG.Tweening;
using System.Collections;
using Newtonsoft.Json;
using UnityEngine.SceneManagement;

public class HeroBehavior : BaseUnit
{
    [Header("Hero Prop")]
    public Collider2D footCollider;

    public PhysicsMaterial2D frictionPhysicsMat;
    public PhysicsMaterial2D nonFrictionPhysicsMat;
    public ParticleSystem reviveEffect;
    public ParticleSystem recoverHpEfx;

    private Quaternion quaternionToTarget;
    private Vector3 directionToTarget, directionAngle;
    private IEnumerator IEInvisible;
    private Tween invisibleBlinkingTween;

    public int hitEnemyCount;
    public int hitByEnemyCount;
    public List<List<byte>> criticalMatrix;
    public List<List<byte>> evasionMatrix;

    private void Start()
    {
        InitializeStateMachine();
        StartCoroutine(ScanTarget());

        criticalMatrix = JsonConvert.DeserializeObject<List<List<byte>>>(
            "[[0,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,0],[0,0,0,0,0,0,1,0,0,0,0,0,0,1,0,0,0,0,0,0],[0,0,0,1,0,0,0,0,0,1,0,0,0,0,0,0,1,0,0,0],[0,0,1,0,0,0,1,0,0,0,1,0,0,0,0,1,0,0,0,0],[0,1,0,0,1,0,0,0,0,1,0,0,0,1,0,0,0,1,0,0],[0,1,0,0,1,0,0,1,0,0,0,1,0,0,0,1,0,0,0,1],[0,1,0,0,1,0,0,1,0,0,1,0,0,1,0,0,1,0,0,1],[1,0,1,0,1,0,0,1,0,0,1,0,1,0,1,0,0,1,0,0],[1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,0,0],[0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1],[0,1,1,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1],[1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,0,0],[0,1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,1],[0,1,1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,1,1,1],[1,0,1,1,0,1,1,1,1,1,1,1,1,0,1,1,0,1,1,0],[0,1,1,1,1,0,1,1,1,1,0,1,1,1,1,0,1,1,1,1],[0,1,1,1,1,1,1,0,1,1,1,1,1,0,1,1,1,1,1,1],[1,1,1,1,1,0,1,1,1,1,1,1,1,1,0,1,1,1,1,1],[1,1,1,1,1,1,1,1,1,0,1,1,1,1,1,1,1,1,1,1],[1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1]]");

        evasionMatrix = JsonConvert.DeserializeObject<List<List<byte>>>(
            "[[0,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,0],[0,0,0,0,0,0,1,0,0,0,0,0,0,1,0,0,0,0,0,0],[0,0,0,1,0,0,0,0,0,1,0,0,0,0,0,0,1,0,0,0],[0,0,1,0,0,0,1,0,0,0,1,0,0,0,0,1,0,0,0,0],[0,1,0,0,1,0,0,0,0,1,0,0,0,1,0,0,0,1,0,0],[0,1,0,0,1,0,0,1,0,0,0,1,0,0,0,1,0,0,0,1],[0,1,0,0,1,0,0,1,0,0,1,0,0,1,0,0,1,0,0,1],[1,0,1,0,1,0,0,1,0,0,1,0,1,0,1,0,0,1,0,0],[1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,0,0],[0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1],[0,1,1,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1,0,1],[1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,0,0],[0,1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,1],[0,1,1,0,1,1,0,1,1,0,1,1,0,1,1,0,1,1,1,1],[1,0,1,1,0,1,1,1,1,1,1,1,1,0,1,1,0,1,1,0],[0,1,1,1,1,0,1,1,1,1,0,1,1,1,1,0,1,1,1,1],[0,1,1,1,1,1,1,0,1,1,1,1,1,0,1,1,1,1,1,1],[1,1,1,1,1,0,1,1,1,1,1,1,1,1,0,1,1,1,1,1],[1,1,1,1,1,1,1,1,1,0,1,1,1,1,1,1,1,1,1,1],[1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1]]");

        EventDispatcher.Instance.RegisterListener(EventID.HitTheEnemy, OnHitTheEnemy);
        EventDispatcher.Instance.RegisterListener(EventID.HitByTheEnemy, HitByTheEnemy);
    }

    private void Update()
    {
        if (isFreeze || globalFreeze)
        {
            return;
        }

        StateMachineLogicUpdate();
        AimToTarget();
    }

    private void FixedUpdate()
    {
        if (isFreeze || globalFreeze)
        {
            return;
        }

        StateMachinePhysicsUpdate();
    }

    private bool isTargetInSight;
    public override void AimToTarget()
    {
        if (target != null)
        {
            if (isTargetInSight)
            {
                Attack();
            }

            directionToTarget = target.position - aimPivot.position;
            quaternionToTarget = Quaternion.FromToRotation(Vector3.right, directionToTarget);
            directionAngle = quaternionToTarget.eulerAngles;

            if (Mathf.Sign(directionToTarget.x) > 0)
            {
                UpdateDirection(true);
            }
            else
            {
                directionAngle.x = directionAngle.y = 0f;
                float clamp = 180f - directionAngle.z;
                directionAngle.z = clamp == 180f ? 0f : clamp;
                UpdateDirection(false);
            }
            aimPivot.localEulerAngles = directionAngle;
            isTargetInSight = true;
        }
        else
        {
            isTargetInSight = false;
        }
    }

    public override void Attack()
    {
        if (target != null && gun != null && gun.isCanShoot)
        {
            PlayAnimation(animAttack, false, true, 1);
            gun.Shoot();
        }
    }

    public override void FindTarget()
    {
        var unitTarget = GameController.Instance.GetNearestEnemy(gun.shootPoint.position, false);
        if (unitTarget == null)
        {
            target = null;
            skeletonAnimation.AnimationState.SetEmptyAnimation(1, 0f);
        }
        else
        {
            target = unitTarget.centerPoint;
        }
    }

    public override void TakeDamage(AttackData attackData)
    {
        bool isEvasion = CalculateEvasion();

        if (isDead || isImmortal || GameController.Instance.isStageFinished)
        {
            return;
        }

        if (isEvasion)
        {
            EffectController.Instance.SpawnTextDamage(centerPoint.position, 0, TextDamageType.Normal);
            return;
        }

        if (skillGroup.DefenseUp != null)
        {
            attackData.damage -= 1f + attackData.damage * 0.2f;
        }

        attackData.damage -= stats.blockDamage;

        if (attackData.damage <= 0)
        {
            EffectController.Instance.SpawnTextDamage(centerPoint.position, 0, TextDamageType.Normal);
            return;
        }

        stats.hp -= attackData.damage;
        EffectController.Instance.SpawnTextDamage(centerPoint.position, attackData.damage, TextDamageType.Danger);
        float hpRate = stats.hp / stats.maxHp;
        hpBar.SetHpBarValueByPercent(hpRate);

        if (stats.hp <= 0)
        {
            Dead();
        }
        else
        {
            PlayAnimation(animTakeDamage, false);
            FlashesColor(Color.red, 2);
        }
    }

    public override void RecoverHP(float hp)
    {
        stats.hp += hp;
        if (stats.hp > stats.maxHp)
        {
            stats.hp = stats.maxHp;
        }
        recoverHpEfx.Stop(true);
        recoverHpEfx.Clear(true);
        recoverHpEfx.Play(true);
    }

    public override void Move(float inputValue)
    {
        if (Mathf.Abs(rb.linearVelocity.x) > stats.moveSpeed)
        {
            var v = rb.linearVelocity;
            v.x = Mathf.Sign(v.x) * stats.moveSpeed;
            rb.linearVelocity = v;
        }
        else
        {
            rb.AddForce(Vector2.right * (inputValue * stats.moveForce), ForceMode2D.Impulse);;
        }
    }

    public override void SetFriction(bool isFriction)
    {
        footCollider.sharedMaterial = isFriction ? frictionPhysicsMat : nonFrictionPhysicsMat;
    }

    public override void Dead()
    {
        base.Dead();
        enabled = false;
        gun.gameObject.SetActive(false);
        aimPivot.eulerAngles = Vector3.zero;
        PlayAnimation(animDead, false);
        SetFriction(true);

        if (skillGroup.ExtraLife == null || skillGroup.ExtraLife.stack <= 0)
        {
            EventDispatcher.Instance.PostEvent(EventID.HeroDied);
        }
        else
        {
            skillGroup.ExtraLife.stack = 0;
            Revive();
        }
    }

    public override void Revive()
    {
        StartCoroutine(ReviveDelay(3f));
    }

    public override void CalculateStats(bool resetHp)
    {
        stats.Reset();
        gun.stats.ResetData();

        for (int i = 0; i < GameDataManager.talent.Length; i++)
        {
            int talentLevel = GameDataManager.talent[i] > 20 ? 20 : GameDataManager.talent[i];
            if (talentLevel <= 0)
            {
                continue;
            }

            Talent t = (Talent)i;
            float buff = GameDataManager.talentValue[i][talentLevel - 1];
            
            switch (t)
            {
                case Talent.HP:
                    stats.maxHp += buff;
                    break;
                case Talent.Attack:
                    stats.attackTime += 1 + stats.BaseStats.attackTime * buff / 100f;
                    break;
                case Talent.Recover:
                    stats.hpRecoverStageFinish += buff / 100f;
                    break;
                case Talent.Block:
                    stats.blockDamage += buff;
                    break;
                case Talent.AttackSpeed:
                    gun.stats.fireRate -= gun.stats.BaseData.fireRate * buff / 100f;
                    break;
                case Talent.HpRecoverLvlUp:
                    stats.hpRecoverLevelUp += buff / 100f;
                    break;
                case Talent.MoveSpeed:
                    stats.moveSpeed += stats.BaseStats.moveSpeed * buff / 100f;
                    break;
                case Talent.JumpRange:
                    stats.jumpForce += stats.BaseStats.jumpForce * buff / 100f;
                    break;
            }
        }

        stats.attackTime += gun.stats.damage;
        stats.critical = gun.stats.critical;

        if (!resetHp)
        {
            stats.hp = GameDataManager.hero.currentHp < 0f ? stats.maxHp : GameDataManager.hero.currentHp;
        }
        else
        {
            stats.hp = stats.maxHp;
        }
        hpBar.SetHpBarValueByPercent(stats.hp / stats.maxHp);;
    }

    public override UnitSkill AddSkill(SkillName name)
    {
        return skillGroup.AddSkill(name);
    }

    public override UnitSkill SetSkill(SkillName name, int stack)
    {
        return skillGroup.SetSkill(name, stack);
    }

    public override void ApplySkill()
    {
        CalculateStats(false);
        var skills = skillGroup.GetListSkill();
        for (int i = 0; i < skills.Count; i++)
        {
            if (skills[i] != null)
            {
                skills[i].Apply();
            }
        }
    }

    public override void IgnoreOneWayPlatform(float reEnableInSecond)
    {
        if (isIgnoreOneWay) return;
        
        isIgnoreOneWay = true;
        Physics2D.IgnoreLayerCollision(StaticValue.heroLayer, StaticValue.onewayLayer, true);
    }

    public override void ResetIgnoreOneWay()
    {
        if (isIgnoreOneWay == false) return;

        isIgnoreOneWay = false;
        Physics2D.IgnoreLayerCollision(StaticValue.heroLayer, StaticValue.onewayLayer, false);
    }

    public override void SetInvisible(float time)
    {
        if (IEInvisible != null)
        {
            StopCoroutine(IEInvisible);
        }

        IEInvisible = InvisibleInTime(time);
        StartCoroutine(IEInvisible);
    }

    public override bool CalculateCritical()
    {
        int percentIndex = Mathf.RoundToInt(stats.critical * 100 % 5) % 20;
        int hitIndex = hitEnemyCount % 20;
        return criticalMatrix[percentIndex][hitIndex] == 1;
    }

    public override bool CalculateEvasion()
    {
        int percentIndex = Mathf.RoundToInt(stats.evasion * 100 % 5) % 20;
        int hitIndex = hitByEnemyCount % 20;
        return evasionMatrix[percentIndex][hitIndex] == 1;
    }

    private IEnumerator ReviveDelay(float delay)
    {
        yield return Yielder.Get(0.5f);
        reviveEffect.Play();
        PlayAnimation(animRevive, false);
        
        yield return Yielder.Get(delay);
        
        gun.gameObject.SetActive(true);
        reviveEffect.Stop();
        base.Revive();
        ApplySkill();
        StartCoroutine(ScanTarget());
    }

    private IEnumerator InvisibleInTime(float time)
    {
        if (invisibleBlinkingTween != null)
        {
            invisibleBlinkingTween.Kill();
        }

        isVisible = false;
        Color c = Color.white;
        invisibleBlinkingTween = DOTween.ToAlpha(
            () => c,
            a =>
            {
                skeletonAnimation.Skeleton.SetColor(a);
                gun.spriteRenderer.color = a;
            },
            0f,
            6f
            ).SetEase(Ease.Linear).SetSpeedBased().SetLoops(-1, LoopType.Yoyo);
        yield return Yielder.Get(time);
        skeletonAnimation.Skeleton.SetColor(Color.white);
        gun.spriteRenderer.color = Color.white;
        invisibleBlinkingTween.Kill();
        invisibleBlinkingTween = null;
        isVisible = true;
    }

    private IEnumerator ScanTarget()
    {
        while (!isDead)
        {
            FindTarget();
            yield return Yielder.Get(0.25f);
        }
    }

    private void InitializeStateMachine()
    {
        if (!isShadow)
        {
            stateMachine = new PlayerStateMachine();
            stateStanding = new PlayerStandingState(this, stateMachine);
            stateMoving = new PlayerMovingState(this, stateMachine);
            stateJumping = new PlayerJumpingState(this, stateMachine);
            stateMachine.Initialize(stateStanding);
        }
    }

    private void StateMachineLogicUpdate()
    {
        if (!isShadow)
        {
            stateMachine.CurrentState.HandleInput();
            stateMachine.CurrentState.LogicUpdate();
        }
    }
    
    private void StateMachinePhysicsUpdate()
    {
        if (!isShadow)
        {
            stateMachine.CurrentState.PhysicsUpdate();
        }
    }

    private void OnHitTheEnemy(Component sender, object param)
    {
        hitEnemyCount++;
    }

    private void HitByTheEnemy(Component sender, object param)
    {
        hitByEnemyCount++;
    }
}