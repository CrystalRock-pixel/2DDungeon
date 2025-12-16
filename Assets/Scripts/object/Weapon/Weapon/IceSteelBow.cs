using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceSteelBow : Bow
{
    public IceSteelBow(string _name, GameObject _bulletPrefab) : base(_name, _bulletPrefab)
    {
    }

    public override void Awake()
    {
        base.Awake();
    }
    public float continuousArrowShotCD = 0.05f;
    private GameObject oriBullet;
    public override (bool,List<GameObject>) Shot(Vector2 _position, Vector2 _direction)
    {
        if (currentAmmo > 0 && !isReloading && currentMaxAmmo >= 0 && !inShotCD)
        {
            //GameObject bullet = Instantiate(bulletPrefab, _position, bulletPrefab.transform.rotation);
            GameObject bullet = ObjectPoolManager.Instance.Get(bulletPrefab, _position, bulletPrefab.transform.rotation);
            bullet.GetComponent<Bullet>().ShotThis(this, _position, _direction);
            oriBullet = bullet;

            StartCoroutine(ShotContinuousArrow(_position, _direction, continuousArrowShotCD));
            StartCoroutine(ShotContinuousArrow(_position, _direction, continuousArrowShotCD*2));

            currentAmmo -= 1;
            PlayShotSound();
            StartCoroutine(ShotCDTimer());

            return (true,new List<GameObject>() { bullet});
        }
        if (currentAmmo <= 0 && currentMaxAmmo > 0)
        {
            isReloading = true;
        }
        return (false,null);
    }

    public override void Update()
    {
        base.Update();
    }
    private IEnumerator ShotContinuousArrow(Vector2 _poisiton,Vector2 _direction,float shotCD)
    {
        yield return new WaitForSeconds(shotCD);
        //GameObject arrow = Instantiate(bulletPrefab,_poisiton, bulletPrefab.transform.rotation);
        GameObject arrow = ObjectPoolManager.Instance.Get(bulletPrefab, _poisiton, bulletPrefab.transform.rotation);
        arrow.GetComponent<Bullet>().ShotThis(this, _poisiton, _direction);
        if (oriBullet.GetComponent<FollowBullet>() != null)
        {
            if (arrow.GetComponent<FollowBullet>() == null)
            {
                arrow.AddComponent<FollowBullet>();
            }
        }
    }
}
