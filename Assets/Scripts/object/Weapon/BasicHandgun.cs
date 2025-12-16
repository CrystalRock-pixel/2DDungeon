using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicHandgun : Weapon
{
    public BasicHandgun(string _name, GameObject _bulletprefab) : base(_name, _bulletprefab)
    {
    }

    public GameObject enemyBullet;

    public override void Awake()
    {
        base.Awake();
    }
    private void Start()
    {
        base.transform.parent = this.transform.parent;
    }


    public override void Timer()
    {
        base.Timer();
    }

    public override void EnemyShot(Vector2 _position, Vector2 _direction, GameObject _bulletPrefab)
    {
        base.EnemyShot(_position, _direction, _bulletPrefab);
    }

    public override void Update()
    {
        base.Update();
    }

    public override (bool, List<GameObject>) Shot(Vector2 _position, Vector2 _direction)
    {
        return base.Shot(_position, _direction);
    }
}
