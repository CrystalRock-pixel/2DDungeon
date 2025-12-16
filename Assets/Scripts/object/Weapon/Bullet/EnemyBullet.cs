using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : Bullet
{
    public EnemyBullet(float speed, float liftTime, float damage) : base(speed, liftTime, damage)
    {
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.gameObject.CompareTag("Wall") || collision.transform.gameObject.CompareTag("Player"))
        {
            ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
        }
        PlayHitSound();
    }

    protected override void OnCollision(RaycastHit2D hit)
    {
    }

    protected override void RayCastCheck()
    {
    }
}
