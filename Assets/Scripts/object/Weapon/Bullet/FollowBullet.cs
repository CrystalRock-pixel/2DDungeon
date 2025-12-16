using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowBullet : MonoBehaviour
{
    public float detectRadius = 5f;    // 检测半径
    public float rotateSpeed = 5f;      // 转向速度(度/秒)
    public float moveSpeed = 1f;
    public LayerMask enemyLayer;          // 敌人层级

    public Transform target;            // 当前锁定目标
    private Rigidbody2D rb;

    public Vector2 rightAngle;
    public Vector2 toward;

    private void Awake()
    {
        moveSpeed = GetComponent<Bullet>().speed;
        rb = GetComponent<Rigidbody2D>();
        enemyLayer = LayerMask.GetMask("BulletTarget");
    }
    void Update()
    {
        if (target == null)
        {
            FindTarget();
        }
        else
        {
            TrackTarget();
        }
        rightAngle = transform.right;
        toward =this.GetComponent<Bullet>().bulletPrefab.transform.rotation * transform.right;
    }

    void FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position,detectRadius,enemyLayer);

        float closestDist = Mathf.Infinity;
        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject.CompareTag("Enemy"))
            {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    target = hit.transform;
                }
            }
        }
    }

    void TrackTarget()
    {
        Vector2 targetPos = target.position;
        Vector2 targetDirection = (targetPos - (Vector2)transform.position).normalized;
        //// 计算转向角度
        //float angle = Vector2.SignedAngle(transform.right,direction);

        //// 应用旋转
        //transform.rotation = Quaternion.RotateTowards(
        //    transform.rotation,
        //    Quaternion.Euler(0, 0, angle),
        //    rotateSpeed * Time.deltaTime
        //);
        // 计算当前朝向与目标方向的夹角
        float targetAngle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;

        // 平滑旋转（使用Quaternion.Slerp更流畅）

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, targetAngle), rotateSpeed * Time.deltaTime);
        Vector2 oriAngle= this.GetComponent<Bullet>().bulletPrefab.transform.rotation.eulerAngles;
        Vector2 rightAngle=transform.right;
        Vector2 toward =Quaternion.Euler(new Vector3(0,0,-this.GetComponent<Bullet>().bulletPrefab.transform.rotation.eulerAngles.z)) * transform.right;

        // 更新速度方向
        rb.velocity = transform.right * moveSpeed;
    }
    public void SetParameters(float _detectRadius,float _rotateSpeed)
    {
        detectRadius = _detectRadius;
        rotateSpeed=_rotateSpeed;
    }
    public void Reset()
    {
        target = null;
    }
    //Vector2 GetPredictedPosition()
    //{
    //    if (!predictMovement || target == null)
    //        return target.position;

    //    Rigidbody2D targetRb = target.GetComponent<Rigidbody2D>();
    //    if (targetRb != null)
    //    {
    //        return (Vector2)target.position +
    //               targetRb.velocity * predictionTime;
    //    }
    //    return target.position;
    //}

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
    }
}
