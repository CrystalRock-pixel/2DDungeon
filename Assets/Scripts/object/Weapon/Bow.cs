using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bow : Weapon
{
    public Bow(string _name, GameObject _bulletPrefab) : base(_name, _bulletPrefab)
    {
    }

    public override void Awake()
    {
        base.Awake();
    }

    public override (bool, List<GameObject>) Shot(Vector2 _position, Vector2 _direction)
    {
        return base.Shot(_position, _direction);
    }

    public override void Update()
    {
        base.Update();
    }
}
