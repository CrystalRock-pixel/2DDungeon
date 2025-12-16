using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicBullet : Bullet
{
    public BasicBullet(float speed, float liftTime, float damage) : base(speed, liftTime, damage)
    {
    }

    protected override void OnCollision(RaycastHit2D hit)
    {
        base.OnCollision(hit);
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
