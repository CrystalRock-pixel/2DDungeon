using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallisticInstabilityWeapon : Weapon
{
    public BallisticInstabilityWeapon(string _name, GameObject _bulletPrefab) : base(_name, _bulletPrefab)
    {
    }
    public Vector2 ballisticOffsetRange=Vector2.zero;
    public override (bool, List<GameObject>) Shot(Vector2 _position, Vector2 _direction)
    {
        List<GameObject> list = new List<GameObject>();
        if (currentAmmo > 0 && !isReloading && currentMaxAmmo >= 0 && !inShotCD)
        {
            for (int i = 0; i < shotBulletCount; i++)
            {
                Quaternion rotation = Quaternion.Euler(new Vector3(0f, 0f, Random.Range(ballisticOffsetRange.x, ballisticOffsetRange.y)));
                if (i <= bulletAngleOffset.Count)
                {
                    rotation = Quaternion.Euler(new Vector3(0, 0, bulletAngleOffset[i]+ Random.Range(ballisticOffsetRange.x, ballisticOffsetRange.y)));
                }
                Vector2 direction = rotation * _direction;
                GameObject bullet = ObjectPoolManager.Instance.Get(bulletPrefab, _position, bulletPrefab.transform.rotation);
                list.Add(bullet);
                bullet.GetComponent<Bullet>().ShotThis(this, _position, direction);
            }
            currentAmmo -= 1;
            PlayShotSound();
            StartCoroutine(ShotCDTimer());

            return (true,list);
        }
        if (currentAmmo <= 0 && currentMaxAmmo > 0)
        {
            isReloading = true;
        }
        return (false, null);
    }
}
