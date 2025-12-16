using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IceKing : Enemy
{
    public IceKing(float _HP, float _speed, float attackRange, float _attackCD) : base(_HP, _speed, attackRange, _attackCD)
    {
    }
    public float stateChangeCD = 5f;
    public float preAngleOffset=5f;
    public float attackOneShotCD = 0.2f;
    public float attackTwoShotCD = 0.1f;
    public float rushShotCD = 0.1f;
    public float rushVelocity = 5f;
    public float rushFriction = 1f;
    public Vector2Int rushCD = new Vector2Int();
    private bool inShotCD=false;
    private float angleOffset = 0f;
    public Vector2 angleOffsetRange = new Vector2(-10f, 10f);
    private bool inStateOne = true;
    private bool inStateTwo = false;
    private bool inRush = false;
    private float stateCDTimer = 0f;
    private bool rushOver = false;
    private bool inPhaseTwo = false;
    private Vector2 rushCurrentDirection = new Vector2();

    public Sprite PhaseOne;
    public Sprite PhaseTwo;

    private Slider hpSlider;
    protected void Start()
    {
        GameObject initialWeapon = Instantiate(weapon, transform.position, Quaternion.identity);
        weaponScript = initialWeapon.GetComponent<Weapon>();

        hpSlider = transform.GetChild(1).GetChild(0).GetComponent<Slider>();
        hpSlider.enabled = false;

        initialWeapon.transform.parent = this.transform;
        angleOffset = 0f;
        isActive = false;
        inStateOne = true; inStateTwo = false;inRush = false;
        stateCDTimer = 0f;
        inPhaseTwo = false;
        rushOver=true;
    }
    protected override void Think()
    {
        base.Think();
        float distanceToTarget = (targetPos - pos).magnitude;
        hpSlider.value=HP/maxHP;
        if (HP < maxHP / 2)
        {
            GetComponent<SpriteRenderer>().sprite = PhaseTwo;
            inPhaseTwo = true;
        }
        if (distanceToTarget < attackRange)
        {
            if (!isActive)
            {
                isActive = true;
                hpSlider.enabled = true;
            }
            Attack();
            ChangeState();
        }
        else if(distanceToTarget>attackRange&&isActive)
        {
            rb.velocity= (targetPos - pos).normalized*10f;
            rb.AddForce(-rushCurrentDirection * rushFriction);
        }
    }
    protected override void Attack()
    {
        base.Attack();
        if (inStateOne)
        {
            AttackOne();
        }
        else if(inStateTwo)
        {
             AttackTwo();
        }
        else if (inRush)
        {
            RushAttack();
        }
    }
    protected override void Pursuit()
    {
        base.Pursuit();
    }
    protected void AttackTwo()
    {
        if (!inShotCD)
        {
            StartCoroutine(CDTimer(attackTwoShotCD));
            OneStateShot(angleOffset);
            angleOffset += preAngleOffset;
        }
        else
        {
            angleOffset = 0f;
        }
    }
    protected void AttackOne()
    {
        if (!inShotCD)
        {
            StartCoroutine(CDTimer(attackOneShotCD));
            Vector2 direction = (targetPos - pos).normalized;
            float angleOffset=Random.Range(angleOffsetRange.x, angleOffsetRange.y);
            Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angleOffset));
            direction = rotation * direction;
            weaponScript.EnemyShot(transform.position, direction, bullet);
        }
    }
    protected void OneStateShot(float angleOffset)
    {
        Vector2 direction= (targetPos - pos).normalized;
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angleOffset));
        Vector2 direction1 = rotation * direction;
        weaponScript.EnemyShot(transform.position, direction1,bullet);

        rotation = Quaternion.Euler(new Vector3(0, 0, 60+angleOffset));
        direction1 = rotation*direction;
        weaponScript.EnemyShot(transform.position, direction1, bullet);

        rotation = Quaternion.Euler(new Vector3(0, 0, 120+angleOffset));
        direction1 = rotation * direction;
        weaponScript.EnemyShot(transform.position, direction1, bullet);

        rotation = Quaternion.Euler(new Vector3(0, 0, 180+angleOffset));
        direction1 = rotation * direction;
        weaponScript.EnemyShot(transform.position, direction1, bullet);

        rotation = Quaternion.Euler(new Vector3(0, 0, 240+angleOffset));
        direction1 = rotation * direction;
        weaponScript.EnemyShot(transform.position, direction1, bullet);
    }
    protected IEnumerator CDTimer(float CD)
    {
        inShotCD = true;
        yield return new WaitForSeconds(CD);
        inShotCD = false;
    }
    protected IEnumerator RushCDTimer(float CD)
    {
        rushOver = false;
        yield return new WaitForSeconds(CD);
        rushOver = true;
    }
    protected override void Die()
    {
        base.Die();
    }

    protected void RushAttack()
    {
        if (rushOver)
        {
             rushCurrentDirection = (targetPos - pos).normalized;
             rb.velocity = rushCurrentDirection * rushVelocity;
             rb.AddForce(-rushCurrentDirection * rushFriction);
            //GetComponent<BoxCollider2D>().enabled = true;
            StartCoroutine(RushCDTimer(UnityEngine.Random.Range(rushCD.x, rushCD.y)));
        }
        else if (!rushOver)
        {
            //GetComponent<BoxCollider2D>().enabled = false;
            RushShot(rushCurrentDirection);
        }
    }
    protected void RushShot(Vector2 _direction)
    {
        if (!inShotCD)
        {
            StartCoroutine(CDTimer(rushShotCD));
            Vector2 direction=_direction;
            Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, 120f));
            direction = rotation * _direction;
            weaponScript.EnemyShot(transform.position, direction, bullet);
            rotation = Quaternion.Euler(new Vector3(0, 0, -120f));
            direction = rotation * _direction;
            weaponScript.EnemyShot(transform.position, direction, bullet);
        }
    }
    protected void ChangeState()
    {
        stateCDTimer += Time.deltaTime;
        if (stateCDTimer > stateChangeCD)
        {
            float random = Random.Range(0f, 1f);
            if (!inPhaseTwo)
            {
                if (random >= 0f && random <= 0.5f)
                {
                    inStateOne = true;
                    inStateTwo = false;
                }
                else if (random > 0.5f && random <= 1f)
                {
                    inStateOne = false;
                    inStateTwo = true;
                }
            }
            else
            {
                if (random >= 0f && random <= 0.3f)
                {
                    inStateOne = true;
                    inStateTwo = false;
                    inRush = false;
                }
                else if (random > 0.3f && random <= 0.6f)
                {
                    inStateOne = false;
                    inStateTwo = true;
                    inRush = false;
                }
                else if (random > 0.6f)
                {
                    inStateOne = false;
                    inStateTwo = false;
                    inRush = true;
                }
            }
            stateCDTimer = 0f;
        }
    }
    public override void Reset()
    {
        base.Reset();
        inShotCD = false;
        inPhaseTwo = false;
        rushOver = false;
    }
}
