using UnityEngine;
using Spine.Unity;
using DG.Tweening;
using System.Collections;

public abstract class BaseUnit : MonoBehaviour
{
    public static bool globalFreeze;

    [Header("Stats")]
    public UnitStats stats;

    [Header("State")]
    public UnitState state;

    protected StateMachine stateMachine;
    public BaseState stateMoving;
    public BaseState stateStanding;
    public BaseState stateJumping;

    [Header("Animation")]
    public SkeletonAnimation skeletonAnimation;
    public Transform aimPivot;
    [SpineAnimation] public string animStand, animMove, animMoveBack, animJump, animAttack, animStopMove, animDead, animTakeDamage, animRevive;

    [Header("Base Unit Properties")] public int id;
    public int level;
    public bool isDead;
    public bool isShadow;
    public bool isIgnoreOneWay = false;
    public bool isVisible = true;
    public bool isImmortal;
    public bool isCanJump = true;
    public bool isFreeze;
    public Rigidbody2D rb;
    public Transform centerPoint;
    public Transform target;
    public Transform groundCheck;
    public Transform gunSlot;
    public BaseGun gun;
    public LayerMask layerMaskCheckObstacle;

    public UnitSkillGroup skillGroup;

    public Material originalMat;
    public Material shadowMat;

    [Header("UI")]
    public UnitHpBar hpBar;

    public bool IsFacingRight => skeletonAnimation.Skeleton.ScaleX > 0f;
    public bool CanTargetable => isDead == false && isVisible;
    public int instanceID => gameObject.GetInstanceID();

    protected Tween stopJumpTweener;
    protected float lastKnockBackTime;
    protected int currentJumpStep;

    protected bool isFlashing;
    protected MaterialPropertyBlock materialBlock;
    protected MeshRenderer skeletonMeshRenderer;
    protected static int fillColor;
    protected static int fillPhase;
    protected static int tintColor;
    protected static int darkColor;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        materialBlock = new MaterialPropertyBlock();
        skeletonMeshRenderer = skeletonAnimation.GetComponent<MeshRenderer>();
        skeletonMeshRenderer.GetPropertyBlock(materialBlock);
        fillColor = Shader.PropertyToID("FillColor");
        fillPhase = Shader.PropertyToID("FillPhase");
        tintColor = Shader.PropertyToID("Color");
        darkColor = Shader.PropertyToID("Black");

        Initialize();
    }

    protected void OnDestroy()
    {
        DOTween.KillAll();
    }

    public virtual void AimToTarget()
    {
    }

    public virtual void Attack() { }
    public virtual void AttackMelee() { }
    public virtual void FindTarget() { }

    public virtual void TakeDamage(AttackData attackData)
    {

    }

    public virtual void RecoverHP(float hp) { }
    public virtual void KnockBack(Vector2 force)
    {
        if (Time.time - lastKnockBackTime > 1f)
        {
            lastKnockBackTime = Time.time;
            rb.AddForce(force, ForceMode2D.Impulse);
        }
    }

    public virtual void Die()
    {
        isDead = true;
        StopMoving(true, false);
        if (hpBar != null)
        {
            hpBar.Hide();
        }
    }

    public virtual void Revive()
    {
        isDead = false;
        RecoverHP(stats.maxHp * 0.7f);
        PlayAnimation(animStand, true);
        CalculateStats(false);
        enabled = true;
    }

    public virtual void StopJumping()
    {
        currentJumpStep = 0;
        isCanJump = false;
        SetFriction(true);
    }

    public virtual void SetFriction(bool isFriction)
    {

    }

    public virtual void IgnoreOneWayPlatform(float reEnableInSecond) { }

    public virtual void CalculateStats(bool resetHp) { }

    public virtual UnitSkill AddSkill(SkillName name)
    {
        return null;
    }

    public virtual UnitSkill SetSkill(SkillName name, int stack)
    {
        return null;
    }

    public virtual void ApplySkill()
    {
        
    }
    
    public virtual void ResetIgnoreOneWay()
    {

    }
    public virtual void SetInvisible(float time) { }
    public virtual void SetColor(Color c) 
    {
        skeletonAnimation.Skeleton.SetColor(c);
    }

    public virtual bool CalculateCritical()
    {
        return false;
    }

    public virtual bool CalculateEvasion()
    {
        return false;
    }

    public virtual void UpdateDirection(bool facingRight)
    {
        skeletonAnimation.Skeleton.ScaleX = facingRight ? 1f : -1f;
    }

    public virtual void Dead()
    {
        isDead = true;
        StopMoving(true, false);
        if (hpBar != null)
        {
            hpBar.Hide();
        }
    }

    public virtual void Move(float inputValue = 0f){}

    public virtual void StopMoving(bool horizontal, bool vertical)
    {
        if (Mathf.Abs(rb.linearVelocity.x) > 0f || rb.linearVelocity.y > 0f)
        {
            Vector2 v = rb.linearVelocity;
            
            if (horizontal)
            {
                v.x = 0f;
                rb.linearVelocity = v;
            }

            if (vertical)
            {
                stopJumpTweener = DOTween.To(
                    () => v.y,
                    y =>
                    {
                        v.y = y;
                        rb.linearVelocity = v;
                    },
                    0f,
                    rb.linearVelocity.y / 36f
                );
            }
            rb.angularVelocity = 0f;
        }
    }

    public virtual void PlayAnimation(string anim, bool loop, bool replay = false, int trackIndex = 0)
    {
        if (replay)
        {
            skeletonAnimation.AnimationState.SetAnimation(trackIndex, anim, loop);
        }
        else if (skeletonAnimation.AnimationState.GetCurrent(trackIndex) == null || !skeletonAnimation.AnimationState.GetCurrent(trackIndex).Animation.Name.Equals(anim))
        {
            skeletonAnimation.AnimationState.SetAnimation(trackIndex, anim, loop);
        }
    }

    protected virtual void FlashesColor(Color color, int flashes = 3)
    {
        if (!isFlashing && !isDead && materialBlock != null)
        {
            StartCoroutine(CoroutineFlashesColor(color, flashes));
        }
    }

    public virtual void Jump()
    {
        if (stopJumpTweener != null)
        {
            stopJumpTweener.Kill();
        }
        Vector2 v = rb.linearVelocity;
        v.y = 0;
        rb.linearVelocity = v;
        rb.angularVelocity = 0f;
        rb.AddForce(Vector2.up * stats.jumpForce, ForceMode2D.Impulse);
        currentJumpStep++;
        isCanJump = stats.jumpStep > currentJumpStep;
        SetFriction(false);
    }

    public virtual void Idle()
    {
        StopJumping();
        StopMoving(true, false);
    }

    protected virtual IEnumerator CoroutineFlashesColor(Color color, int flashes)
    {
        isFlashing = true;

        for (int i = 0; i < flashes; i++)
        {
            materialBlock.SetColor(fillColor, color);
            materialBlock.SetFloat(fillPhase, 1f);
            materialBlock.SetColor(tintColor, color);
            materialBlock.SetColor(darkColor, color);
            skeletonMeshRenderer.SetPropertyBlock(materialBlock);

            yield return Yielder.Get(0.025f);

            materialBlock.SetColor(fillColor, Color.black);
            materialBlock.SetFloat(fillPhase, 1f);
            materialBlock.SetColor(tintColor, Color.black);
            materialBlock.SetColor(darkColor, Color.black);
            skeletonMeshRenderer.SetPropertyBlock(materialBlock);

            yield return Yielder.Get(0.025f);

            materialBlock.SetColor(fillColor, color);
            materialBlock.SetFloat(fillPhase, 1f);
            materialBlock.SetColor(tintColor, color);
            materialBlock.SetColor(darkColor, color);
            skeletonMeshRenderer.SetPropertyBlock(materialBlock);
        }

        materialBlock.SetColor(fillColor, Color.white);
        materialBlock.SetFloat(fillPhase, 0f);
        materialBlock.SetColor(tintColor, Color.white);
        materialBlock.SetColor(darkColor, Color.black);
        skeletonMeshRenderer.SetPropertyBlock(materialBlock);
        isFlashing = false;
    }

    public virtual void Initialize()
    {

    }
}