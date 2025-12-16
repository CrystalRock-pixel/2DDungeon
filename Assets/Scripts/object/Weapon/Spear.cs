using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spear : Weapon
{
    public Spear(string _name, GameObject _bulletPrefab) : base(_name, _bulletPrefab)
    {
    }
    private void Start()
    {
        base.transform.parent = this.transform.parent;
        currentAmmo=maxAmmo;
    }
    public override (bool,List<GameObject>) Shot(Vector2 _position, Vector2 _direction)
    {
        List<GameObject> bulletList=new List<GameObject>();
        if (!inShotCD && currentAmmo > 0)
        {
            //GameObject bullet = Instantiate(bulletPrefab, _position, bulletPrefab.transform.rotation);
            for (int i = 0; i < shotBulletCount; i++)
            {
                Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, 0));
                if (i <= bulletAngleOffset.Count)
                {
                    rotation = Quaternion.Euler(new Vector3(0, 0, bulletAngleOffset[i]));
                }
                Vector2 direction = rotation * _direction;
                GameObject bullet = ObjectPoolManager.Instance.Get(bulletPrefab, _position, bulletPrefab.transform.rotation);
                bulletList.Add(bullet);
                bullet.GetComponent<Bullet>().ShotThis(this, _position, direction);
            }
            currentAmmo -= 1;
            PlayShotSound();
            StartCoroutine(shotCDTimer());

            return (true,bulletList);
        }
        else if (currentAmmo <= 0)
        {
            Debug.Log("ÄÍ¾Ã²»×ã");
        }
        return (false,null);
    }
    private IEnumerator shotCDTimer()
    {
        inShotCD = true;
        yield return new WaitForSeconds(shotCD);
        inShotCD = false;
    }
}
