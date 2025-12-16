using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangeShoter : VegatableMonster
{
    public RangeShoter(float _HP, float _speed, float attackRange, float _attackCD) : base(_HP, _speed, attackRange, _attackCD)
    {
    }
    public Vector2 shotRange;
    public int bulletCount;
    protected override void Attack()
    {
        if (attackTimer >= attackCD)
        {
            Vector2 attackDirection = (targetPos - pos).normalized;
            for (int i = 0; i < bulletCount;i++) 
            {
                Vector2 attackDirection2 = Quaternion.Euler(new Vector3(0, 0, UnityEngine.Random.Range(shotRange.x, shotRange.y))) * attackDirection;
                weaponScript.EnemyShot(pos, attackDirection2, bullet);
            }
            attackTimer = 0;
        }
        else
        {
            attackTimer += Time.deltaTime;
        }
    }

    public override void Awake()
    {
        base.Awake();
    }

    public override void Update()
    {
        base.Update();
    }
}
