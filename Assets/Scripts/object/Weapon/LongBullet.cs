using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LongBullet : Bullet
{
    public LongBullet(float speed, float liftTime, float damage) : base(speed, liftTime, damage)
    {
    }
    public int maxPierceCount;
    protected int PierceCount;
    public float damageReductionRate;
    protected float reductionDamage;
    protected List<GameObject> hitObjects;

    protected override void Start()
    {
        base.Start(); 
        hitObjects = new List<GameObject>();
        PierceCount = maxPierceCount;
        reductionDamage = damage;
    }
    public override void ShotThis(Weapon _weapon,Vector2 position, Vector2 direction)
    {
        base.ShotThis(_weapon,position, direction);
        BulletDirectionFollowShotDirection(direction);
    }
    public override void ShotThis(Vector2 position, Vector2 direction)
    {
        base.ShotThis(position, direction);
        BulletDirectionFollowShotDirection(direction);
    }
    //protected override void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (this.gameObject.CompareTag("Bullet"))
    //    {
    //        if (collision.gameObject.CompareTag("Enemy"))
    //        {
    //            PierceCount--;
    //            hitObjects.Add(collision.gameObject);
    //            PlayHitSound();
    //            if (hitObjects.Count > 0)
    //            {
    //                reductionDamage *= damageReductionRate;
    //            }
    //            if (boomEffectPrefab != null)
    //            {
    //                DungeonSourceManager.Instance.StartCoroutine(DungeonSourceManager.Instance.ShowEffect(boomEffectPrefab, transform.position, transform.rotation));
    //            }
    //            if (PierceCount <= 0)
    //            {
    //                ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
    //            }
    //        }
    //        else if (collision.gameObject.CompareTag("Wall"))
    //        {
    //            if (boomEffectPrefab != null)
    //            {
    //                DungeonSourceManager.Instance.StartCoroutine(DungeonSourceManager.Instance.ShowEffect(boomEffectPrefab, transform.position, transform.rotation));
    //            }
    //            PlayHitSound();
    //            ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
    //        }
    //    }
    //}
    protected override void OnCollision(RaycastHit2D hit)
    {
        Transform hitTransform=hit.transform;
        if (this.gameObject.CompareTag("Bullet"))
        {
            if (hitTransform.gameObject.CompareTag("Enemy")&&!hitObjects.Contains(hitTransform.gameObject))
            {
                PierceCount--;
                hitObjects.Add(hitTransform.gameObject);
                hit.transform.gameObject.GetComponent<Enemy>().HitByBullet(this);
                PlayHitSound();
                if (hitObjects.Count > 0)
                {
                    reductionDamage *= damageReductionRate;
                }
                if (boomEffectPrefab != null)
                {
                    DungeonSourceManager.Instance.StartCoroutine(DungeonSourceManager.Instance.ShowEffect(boomEffectPrefab, transform.position, transform.rotation));
                }
                if (PierceCount <= 0)
                {
                    ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
                }
            }
            else if (hitTransform.gameObject.CompareTag("Wall"))
            {
                if (boomEffectPrefab != null)
                {
                    DungeonSourceManager.Instance.StartCoroutine(DungeonSourceManager.Instance.ShowEffect(boomEffectPrefab, transform.position, transform.rotation));
                }
                PlayHitSound();
                ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
            }
        }
    }
    protected override void RayCastCheck()
    {
        base.RayCastCheck();
    }
    public override float GetDamage()
    {
        return reductionDamage;
    }
    public override void Reset()
    {
        base.Reset();
        if (hitObjects != null)
        {
            hitObjects.Clear();
        }
        PierceCount=maxPierceCount;
        reductionDamage = damage;
    }
    private void BulletDirectionFollowShotDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion oriRatation = this.transform.rotation;
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle)) * oriRatation;
        transform.rotation = rotation;
    }

    protected override void Update()
    {
        base.Update();
    }
}
