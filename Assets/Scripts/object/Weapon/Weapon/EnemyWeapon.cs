using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWeapon : Weapon
{
    public EnemyWeapon(string _name, GameObject _bulletPrefab) : base(_name, _bulletPrefab)
    {
    }
    public override void Awake()
    {
        base.Awake();
        UpdateAction -= pickUpHandler.Update;
    }
}
