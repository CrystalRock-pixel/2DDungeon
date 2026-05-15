using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

public class Bullet : MonoBehaviour,IObject
{
    public Bullet(float speed,float liftTime,float damage)
    {
        this.speed = speed;
        this.lifeTime = liftTime;
        this.damage = damage;
    }
    public float speed = 5f;
    public float lifeTime = 10f;
    public float damage = 1f;

    public AudioClip hitSound;
    public GameObject bulletPrefab;
    public GameObject objectPrefab { get { return bulletPrefab; } set { bulletPrefab = value; } }
    public GameObject boomEffectPrefab;
    public Vector2 oriDirection;
    //public AbstractDungeonGenerator dungeonGenerator;
    //private SurroundBox surroundBox;
    [HideInInspector]
    public Weapon weapon;

    private Player player;

    [HideInInspector]
    protected  Rigidbody2D rb;
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player=GameObject.FindWithTag("Player").GetComponent<Player>();
    }
    protected virtual void Start()
    {
        Invoke("Release", lifeTime);
    }
    protected virtual void Update()
    {
        RayCastCheck();
        Debug.DrawRay(transform.position, rb.velocity.normalized * speed*0.03f, Color.red);
    }
    public virtual void ShotThis(Weapon _weapon,Vector2 position, Vector2 direction)
    {
        rb.velocity = direction * speed;
        this.weapon=_weapon;
        StartCoroutine(Release());
        //Invoke("Release", lifeTime);
    }
    public virtual void ShotThis(Vector2 position, Vector2 direction)
    {
        rb.velocity = direction * speed;
        StartCoroutine(Release());
        //Invoke("Release", lifeTime);
    }
    //protected virtual void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (!collision.gameObject.CompareTag("Player"))
    //    {
    //        if (this.gameObject.CompareTag("Bullet"))
    //        {
    //            if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Enemy"))
    //            {
    //                if (boomEffectPrefab != null)
    //                {
    //                    DungeonSourceManager.Instance.StartCoroutine(DungeonSourceManager.Instance.ShowEffect(boomEffectPrefab, transform.position, transform.rotation));
    //                }
    //                PlayHitSound();
    //                ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
    //            }
    //        }
    //    }
    //    else if (this.gameObject.CompareTag("EnemyBullet"))
    //    {
    //        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Player"))
    //        {
    //            ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
    //        }
    //        PlayHitSound();
    //    }
    //}

    public virtual float GetDamage()
    {
        return damage;
    }
    protected virtual IEnumerator Release()
    {
        yield return new WaitForSeconds(lifeTime);
        if (this.gameObject.activeSelf)
        {
            ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
        }
    }
    public virtual void Reset()
    {
        transform.rotation=bulletPrefab.transform.rotation;
        if (GetComponent<FollowBullet>() != null)
        {
            FollowBullet followBullet=GetComponent<FollowBullet>();
            followBullet.Reset();
        }
    }
    protected virtual void RayCastCheck()
    {
        float distance = speed * 0.03f;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, rb.velocity.normalized, distance, LayerMask.GetMask("BulletTarget"));
        if (hit.collider != null)
        {
            // 触发碰撞逻辑
            OnCollision(hit);
        }
    }
    protected virtual void OnCollision(RaycastHit2D hit)
    {
        //if (!hit.transform.gameObject.CompareTag("Player"))
        //{
                if (hit.transform.gameObject.CompareTag("Enemy"))
                {
                    if (boomEffectPrefab != null)
                    {
                        DungeonSourceManager.Instance.StartCoroutine(DungeonSourceManager.Instance.ShowEffect(boomEffectPrefab, transform.position, transform.rotation));
                    }
                    PlayHitSound();
                    hit.transform.gameObject.GetComponent<Enemy>().HitByBullet(this);
                    ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
                }
                else if (hit.transform.gameObject.CompareTag("Wall"))
                {
                   if (boomEffectPrefab != null)
                   {
                      DungeonSourceManager.Instance.StartCoroutine(DungeonSourceManager.Instance.ShowEffect(boomEffectPrefab, transform.position, transform.rotation));
                   }
                PlayHitSound();
                ObjectPoolManager.Instance.Return(bulletPrefab, this.gameObject);
                }
        //}
    }
    protected void PlayHitSound()
    {
        if (hitSound!=null)
        {
            player.PlaySound(hitSound);
        }
    }
    //是否应该每帧检测所有子弹是否越出包围盒
    //public virtual void DestroyIfOutOfSurroudBox(SurroundBox surroundBox)
    //{
    //}
}
