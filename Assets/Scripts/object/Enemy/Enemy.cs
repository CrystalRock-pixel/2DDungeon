using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Sse4_2;

public abstract class  Enemy : MonoBehaviour,IObject
{
    public Enemy(float _HP,float _speed,float attackRange,float _attackCD)
    {
        this.maxHP = _HP;
        this.speed = _speed;
        this.attackRange = attackRange;
        this.attackCD = _attackCD;

        wanderChangeDirectionCD = 5f;
    }
    //×´Ì¬
    public float speed = 0.5f;
    public float maxHP = 5f;
    protected float HP = 5f;
    public float attackRange = 5f;
    public float pursuitRange = 10f;
    public float attackCD = 3f;
    public float wanderChangeDirectionCD = 5f;
    public float touchHurtCount = 1;
    public Vector2Int fallGoldRange = Vector2Int.zero;
    [HideInInspector]
    public bool isActive = false;
    [HideInInspector]
    public bool isDead = false;

    //aiÒÆ¶¯
    [HideInInspector]
    public List<Vector2Int> targetPath = new List<Vector2Int>();
    [HideInInspector]
    public int currentPathIndex = 0;
    public AStarPathFinder pathfinder;
    protected Coroutine UpdatePathCoroutine;


    public float repathInterval = 0.5f;

    public GameObject weapon;
    public GameObject bullet;
    public GameObject target;
    public GameObject prefab;
    public GameObject objectPrefab { get {  return objectPrefab; } set { prefab = value; } }
    public Vector2 pos;
    protected Vector2 targetPos { get { return target.transform.position; } }
    protected Player player { get; set; }
    protected Weapon weaponScript { get; set; }
    protected Rigidbody2D rb;
    protected SpriteRenderer spriteRenderer;
    protected AudioSource audioSource;
    protected AudioClip hitSound;
    public Vector2 wanderRange;

    private float wanderChangeDirectionTimer = 0f;
    private Vector2 currentDirection = new Vector2(0, 0);

    public List<fallObjectKVPair> fallObjectList = new List<fallObjectKVPair>();

    [System.Serializable]
    public struct fallObjectKVPair
    {
        public GameObject gameobject;
        public float fallPrecent;
    }
    public virtual void Awake()
    {
        pos= new Vector2(transform.position.x, transform.position.y);
        wanderRange = new Vector2(5f, 5f);

        weaponScript = weapon.GetComponent<Weapon>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        HP=maxHP;

        //pathfinder = new AStarPathFinder(DungeonSourceManager.Instance.GetDungeonPath().Item1, DungeonSourceManager.Instance.GetDungeonPath().Item2);

        player = Player.PlayerInstance;
        target = player.gameObject;
    }
    public virtual void Update()
    {
        pos=new Vector2(transform.position.x, transform.position.y);
        Think();
    }
    protected virtual void Think()
    {
    }
    protected virtual void Wander()
    {
        if (wanderChangeDirectionTimer >= wanderChangeDirectionCD)
        {
            if (Random.Range(0f, 1f) > 0.3f)
            {
                currentDirection = GetRandomVector2();
                wanderChangeDirectionTimer = 0f;
            }
            else
            {
                currentDirection = Vector2.zero;
                wanderChangeDirectionTimer = 0f;
            }
        }
        else
        {
            wanderChangeDirectionTimer += Time.deltaTime;
            if (pos.x > wanderRange.x || pos.x < -wanderRange.x)
            {
                currentDirection = new Vector2(0, currentDirection.y);
            }
            if (pos.y < -wanderRange.y || pos.y > wanderRange.y)
            {
                currentDirection = new Vector2(currentDirection.x, currentDirection.y);
            }
            rb.velocity = currentDirection * speed;
        }
    }
    protected virtual void Attack()
    {
    }

    protected virtual void Pursuit()
    {
        //if (!isActive)
        //{
        //    UpdatePathCoroutine = StartCoroutine(UpdatePath());
        //    isActive = true;
        //}
        //if (isActive)
        //{
        //    Vector2Int targetPos = new Vector2Int(targetPath[currentPathIndex].x, targetPath[currentPathIndex].y);
        //    Vector2 direction = targetPos - pos;
        //    rb.velocity = direction * speed;
        //    if ((targetPos - pos).magnitude < 0.1f)
        //    {
        //        currentPathIndex++;
        //    }
        //}
    }
    protected virtual void Stop()
    {
        //if (isActive)
        //{
        //    isActive = false;
        //}
    }
    protected virtual void Die()
    {
        audioSource.Play();
        DungeonSourceManager.Instance.AddKillCount();

        if (fallObjectList.Count > 0) {
            GameObject fallPrefab = null;
            foreach (var fall in fallObjectList)
            {
                float randomValue = Random.value;
                if (randomValue >= fall.fallPrecent)
                {
                    fallPrefab=fall.gameobject;
                    break;
                }
            }
            if (fallPrefab != null)
            {
                GameObject fallObject = ObjectPoolManager.Instance.Get(fallPrefab, transform.position, Quaternion.identity);
                if (fallObject.GetComponent<Gold>() != null)
                {
                    fallObject.GetComponent<Gold>().goldCount = Random.Range(fallGoldRange.x, fallGoldRange.y);
                }
            }
        }
        if (UpdatePathCoroutine != null)
        {
            StopCoroutine(UpdatePathCoroutine);
        }

        Invoke("Destroy", 0.1f);
    }
    //protected virtual void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Bullet"))
    //    {
    //        float damage=collision.gameObject.GetComponent<Bullet>().GetDamage();
    //        HP -= damage;
    //        StartCoroutine(Hit());
    //        if (HP <= 0)
    //        {
    //            Die();
    //            if (collision.gameObject.GetComponent<Bullet>().weapon != null)
    //            {
    //                collision.gameObject.GetComponent<Bullet>().weapon.AddKillEnemyCount();
    //            }
    //        }
    //    }
    //}
    protected virtual Vector2 GetRandomVector2()
    {
        return new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
    }

    protected virtual void Destroy()
    {
        ObjectPoolManager.Instance.Return(prefab, this.gameObject);
    }
    protected virtual IEnumerator Hit()
    {
        Color hitColor = new Color(255f, 255f, 255f, 255f);
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = hitColor;
        audioSource.Play();
        yield return new WaitForSeconds(0.05f);
        spriteRenderer.color = originalColor;
    }

    public virtual void HitByBullet(Bullet bullet)
    {
        float damage = bullet.GetDamage();
        HP -= damage;
        StartCoroutine(Hit());
        if (HP <= 0&&!isDead)
        {
            Die();
            if (bullet.weapon != null)
            {
                bullet.weapon.AddKillEnemyCount();
            }
            isDead=true;
        }
    }
    protected virtual IEnumerator UpdatePath()
    {
        while (true)
        {
            Vector2Int start = new Vector2Int(
                Mathf.RoundToInt(transform.position.x),
                Mathf.RoundToInt(transform.position.y)
            );
            Vector2Int target = new Vector2Int(
                Mathf.RoundToInt(targetPos.x),
                Mathf.RoundToInt(targetPos.y)
            );

            targetPath = pathfinder.FindPath(start, target);
            currentPathIndex = 0;

            yield return new WaitForSeconds(repathInterval);
        }
    }

    public virtual void Reset()
    {
        Stop();
        targetPath.Clear();
        currentPathIndex = 0;
        isActive = false;
        isDead = false;
        HP = maxHP;
    }
}
