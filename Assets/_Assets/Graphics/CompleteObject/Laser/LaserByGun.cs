using UnityEngine;
using System.Collections;

public class LaserByGun : MonoBehaviour
{
    public LineRenderer laserRender;
    public LineRenderer laserNoise;
    public Transform hitEffect;
    public LayerMask victimLayerMask;
    public LayerMask stopLayerMask;
    public float laserRange = 100f;
    public int noiseCount = 10;
    public float noiseWidth = 0.02f;
    public float noiseRandomOffset = 0.12f;

    [HideInInspector]
    public AttackData attackData;

    public float facingSign;
    protected float lastApplyDamge;
    protected Vector3 hitPoint;
    protected RaycastHit2D hit;

    private void Start()
    {
        laserNoise.positionCount = noiseCount + 1;
        laserNoise.startWidth = noiseWidth;
        laserNoise.endWidth = noiseWidth;
    }

    void LateUpdate()
    {
        if (laserRender != null)
        {
            hit = Physics2D.Linecast(transform.position, transform.position + transform.right * laserRange * facingSign, stopLayerMask);

            float noiseDistance;

            if (hit)
            {
                laserRender.SetPosition(0, transform.position);
                hitPoint = hit.point;
                laserRender.SetPosition(1, hitPoint);

                noiseDistance = hit.distance / noiseCount;
            }
            else
            {
                laserRender.SetPosition(0, transform.position);
                hitPoint = transform.position + transform.right * laserRange * facingSign;
                laserRender.SetPosition(1, hitPoint);

                noiseDistance = laserRange / noiseCount;
            }

            hitEffect.transform.position = hitPoint;

            laserNoise.SetPosition(0, transform.position);
            laserNoise.SetPosition(10, hitPoint);

            for (int i = 1; i < 10; i++)
            {
                Vector3 v = (transform.position + transform.right * i * noiseDistance * facingSign) + (transform.up * Random.Range(-noiseRandomOffset, noiseRandomOffset));
                laserNoise.SetPosition(i, v);
            }
        }

        ApplyDamage();
    }

    public void Active(bool isActive)
    {
        lastApplyDamge = 0f;
        gameObject.SetActive(isActive);
    }

    private void ApplyDamage()
    {
        if (Time.time - lastApplyDamge >= 1f && hit)
        {
            var hitObj = hit.transform.root.gameObject;

            if (hitObj.CompareTag(StaticValue.TAG_PLAYER))
            {
                lastApplyDamge = Time.time;
                IG_GameController.Instance.player.TakeDamage(attackData);
            }
        }
    }
}