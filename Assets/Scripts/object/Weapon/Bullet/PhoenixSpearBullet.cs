using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

public class PhoenixSpearBullet : LongBullet
{
    public PhoenixSpearBullet(float speed, float liftTime, float damage) : base(speed, liftTime, damage)
    {
    }
    public GameObject phoenixFireBullet;
    private Quaternion rotation;
    private Vector2 direction;

    public float createFireBulletCD = 1f; 
    public float fireBulletAngle1 = 60f;
    public float fireBulletAngle2 = 120f;
    public float fireBulletAngle3 = 180f;
    public float fireBulletAngle4 = 240f;
    public float fireBulletAngle5 = 300f;

    public AudioClip fireBulletShotSound;
    private AudioSource audioSource;
    private bool inCD = false;
    private Coroutine coroutine;
    protected override void Awake()
    {
        base.Awake();
        rotation = this.transform.rotation;
        audioSource=GetComponent<AudioSource>();
        audioSource.clip=fireBulletShotSound;
        inCD = false;
    }
    protected override void Update()
    {
        base.Update();
        if(!inCD)
        {
            if (this.gameObject.activeSelf)
            {
                inCD = true;
                if (coroutine == null)
                {
                    coroutine = StartCoroutine(createPhoenixFire());
                }
                else if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                    coroutine = StartCoroutine(createPhoenixFire());
                }
            }
        }
    }
    public override void ShotThis(Vector2 position, Vector2 direction)
    {
        base.ShotThis(position, direction);
        this.direction = direction;
    }

    //´´½¨·ïÎ²Ã¬»ðÑæ×Óµ¯
    private IEnumerator createPhoenixFire()
    {
        yield return new WaitForSeconds(createFireBulletCD);
        //GameObject fireBullet = Instantiate(phoenixFireBullet, this.transform.position, Quaternion.identity);
        GameObject fireBullet = ObjectPoolManager.Instance.Get(phoenixFireBullet, this.transform.position, Quaternion.identity);
        Quaternion ratation=Quaternion.Euler(new Vector3(0, 0, fireBulletAngle1));
        Vector2 direction1 = ratation * direction;
        fireBullet.GetComponent<Bullet>().ShotThis(this.transform.position,direction1);

        //GameObject fireBullet1 = Instantiate(phoenixFireBullet, this.transform.position, Quaternion.identity);
        GameObject fireBullet1 = ObjectPoolManager.Instance.Get(phoenixFireBullet, this.transform.position, Quaternion.identity);
        ratation = Quaternion.Euler(new Vector3(0, 0, fireBulletAngle2));
        Vector2 direction2 = ratation * direction;
        fireBullet1.GetComponent<Bullet>().ShotThis(this.transform.position, direction2);

        //GameObject fireBullet2 = Instantiate(phoenixFireBullet, this.transform.position, Quaternion.identity);
        GameObject fireBullet2 = ObjectPoolManager.Instance.Get(phoenixFireBullet, this.transform.position, Quaternion.identity);
        ratation = Quaternion.Euler(new Vector3(0, 0, fireBulletAngle3));
        Vector2 direction3 = ratation * direction;
        fireBullet2.GetComponent<Bullet>().ShotThis(this.transform.position, direction3);

        //GameObject fireBullet3 = Instantiate(phoenixFireBullet, this.transform.position, Quaternion.identity);
        GameObject fireBullet3 = ObjectPoolManager.Instance.Get(phoenixFireBullet, this.transform.position, Quaternion.identity);
        ratation = Quaternion.Euler(new Vector3(0, 0, fireBulletAngle4));
        Vector2 direction4 = ratation * direction;
        fireBullet3.GetComponent<Bullet>().ShotThis(this.transform.position, direction4);

        //GameObject fireBullet4 = Instantiate(phoenixFireBullet, this.transform.position, Quaternion.identity);
        GameObject fireBullet4 = ObjectPoolManager.Instance.Get(phoenixFireBullet, this.transform.position, Quaternion.identity);
        ratation = Quaternion.Euler(new Vector3(0, 0, fireBulletAngle5));
        Vector2 direction5 = ratation * direction;
        fireBullet4.GetComponent<Bullet>().ShotThis(this.transform.position, direction5);

        //GameObject fireBullet5 = Instantiate(phoenixFireBullet, this.transform.position, Quaternion.identity);
        GameObject fireBullet5 = ObjectPoolManager.Instance.Get(phoenixFireBullet, this.transform.position, Quaternion.identity);
        ratation = Quaternion.Euler(new Vector3(0, 0, fireBulletAngle1));
        Vector2 direction6 = ratation * direction;
        fireBullet5.GetComponent<Bullet>().ShotThis(this.transform.position, direction5);

        PlayShotSound();
        inCD = false;
    }

    public override void Reset()
    {
        base.Reset();
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        inCD = false;
    }
    private void PlayShotSound()
    {
        audioSource.Play();
    }

    protected override void OnCollision(RaycastHit2D hit)
    {
        base.OnCollision(hit);
        StopAllCoroutines();
    }
}
