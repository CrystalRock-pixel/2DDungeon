using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class VegatableMonster : Enemy
{
    public VegatableMonster(float _HP, float _speed, float attackRange, float _attackCD) : base(_HP, _speed, attackRange, _attackCD)
    {
    }
    protected float attackTimer;

    public override void Awake()
    {
        base.Awake();
        GameObject initialWeapon = Instantiate(weapon, transform.position, Quaternion.identity);
        weaponScript = initialWeapon.GetComponent<Weapon>();

        initialWeapon.transform.parent = this.transform;

        attackTimer = 0f;
    }
    private void Start()
    {

    }
    public override void Update()
    {
        base.Update();
        weaponScript.FollowTarget(targetPos);
    }
    protected override void Attack()
    {
        if (attackTimer >= attackCD)
        {
            Vector2 attackDirection = (targetPos - pos).normalized;
            weaponScript.EnemyShot(pos, attackDirection, bullet);
            attackTimer = 0;
        }
        else
        {
            attackTimer += Time.deltaTime;
        }
    }
    protected override void Think()
    {
        base.Think();
        float distanceToTarget = (targetPos - pos).magnitude;
        if (distanceToTarget < pursuitRange && distanceToTarget > attackRange)
        {
            Pursuit();
        }
        else if (distanceToTarget < attackRange)
        {
            Attack();
        }
        else if (distanceToTarget > pursuitRange)
        {
            Stop();
        }
    }
    protected override void Pursuit()
    {
        if (!isActive)
        {
            if (UpdatePathCoroutine != null)
            {
                StopCoroutine(UpdatePathCoroutine);
            }
            UpdatePathCoroutine = StartCoroutine(UpdatePath());
            isActive = true;
        }
        if (isActive)
        {
            if (currentPathIndex >= targetPath.Count) return;
            Vector2Int targetPos=new Vector2Int(targetPath[currentPathIndex].x, targetPath[currentPathIndex].y);
            Vector2 direction = targetPos - pos;
            rb.velocity = direction * speed;
            if ((targetPos - pos).magnitude < 0.1f)
            {
                currentPathIndex++;
            }
        }
    }
    protected override void Stop()
    {
        if (isActive)
        {
            isActive = false;
            if (UpdatePathCoroutine != null)
            {
                StopCoroutine(UpdatePathCoroutine);
            }
        }
    }
    protected override void Die()
    {
        base.Die();
    }

    public override void Reset()
    {
        base.Reset();
    }
    void OnDrawGizmosSelected()
    {
        if (targetPath == null) return;

        Gizmos.color = UnityEngine.Color.cyan;
        foreach (Vector2Int point in targetPath)
        {
            Gizmos.DrawCube(new Vector3(point.x, point.y), Vector2.one * 0.8f);
        }

        if (targetPath.Count > 0)
        {
            Gizmos.color = UnityEngine.Color.red;
            Gizmos.DrawLine(transform.position,new Vector3(targetPath[currentPathIndex].x, 0, targetPath[currentPathIndex].y));
        }
    }
}
