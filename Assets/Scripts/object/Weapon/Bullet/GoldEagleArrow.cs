using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldEagleArrow : LongBullet
{
    public GoldEagleArrow(float speed, float liftTime, float damage) : base(speed, liftTime, damage)
    {
    }
    public float PiercePrecent = 0.3f;
    protected override void Awake()
    {
        base.Awake();
        hitObjects = new List<GameObject>();
    }

    //½ðÓ¥¼ýµÄ´©Í¸¹¥»÷
    //protected override void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Enemy"))
    //    {
    //        float randomValue = Random.value;
    //        if (randomValue < PiercePrecent && !hitObjects.Contains(collision.gameObject))
    //        {
    //            reductionDamage *= damageReductionRate;
    //            hitObjects.Add(collision.gameObject);
    //        }
    //        else
    //        {
    //            //if (UnityEditor.PrefabUtility.GetCorrespondingObjectFromOriginalSource(this.gameObject))
    //            //{
    //            //    string assestPath=UnityEditor.AssetDatabase.GetAssetPath(this.gameObject);
    //            //}
    //            ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
    //        }
    //    }
    //    if (collision.gameObject.CompareTag("Wall"))
    //    {
    //        ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
    //    }
    //}
    public override float GetDamage()
    {
        return  reductionDamage;
    }
    public override void Reset()
    {
        base.Reset();
        hitObjects.Clear();
        reductionDamage = damage;
    }

    protected override void OnCollision(RaycastHit2D hit)
    {
        GameObject collision = hit.transform.gameObject;
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (!hitObjects.Contains(collision.gameObject) || hitObjects.Count <= 0)
            {
                float randomValue = Random.value;
                if (randomValue < PiercePrecent || hitObjects.Count <= 0)
                {
                    reductionDamage *= damageReductionRate;
                    hitObjects.Add(collision.gameObject);
                    collision.GetComponent<Enemy>().HitByBullet(this);
                }
                else
                {
                    reductionDamage *= damageReductionRate;
                    collision.GetComponent<Enemy>().HitByBullet(this);
                    PlayHitSound();
                    ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
                }
            }
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            PlayHitSound();
            ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
        }
    }

    protected override void RayCastCheck()
    {
        base.RayCastCheck();
    }

    protected override void Update()
    {
        base.Update();
    }
}

