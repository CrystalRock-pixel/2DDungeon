using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RelicEventOnPlayerAttackArgs : EventArgs
{
    public Vector2 direction;
    public float shotCD;
    public List<GameObject> bulletList;
    public RelicEventOnPlayerAttackArgs(Vector2 direction, float shotCD, List<GameObject> bulletList)
    {
        this.direction = direction;
        this.shotCD = shotCD;
        this.bulletList = bulletList;
    }
}
public class Emerald : EventRelic
{
    public GameObject emeraldBulletPrefab;
    public float shotCD=0.5f;
    private float maxShotCD = 0.5f;
    private bool inCD = false;
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType> { RelicEventType.OnPlayerAttack, };
    }

    protected override void Awake()
    {
        base.Awake();
        maxShotCD=shotCD;
    }
    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        if(eventType == RelicEventType.OnPlayerAttack&&eventArgs is RelicEventOnPlayerAttackArgs)
        {
            if (!inCD)
            {
               StartCoroutine(Shot(eventArgs));
            }
        }
    }
    private IEnumerator Shot(EventArgs eventArgs)
    {
        inCD = true;
        RelicEventOnPlayerAttackArgs args = (RelicEventOnPlayerAttackArgs)eventArgs;
        shotCD = args.shotCD>maxShotCD?args.shotCD:maxShotCD;
        GameObject emeraldBullet = ObjectPoolManager.Instance.Get(emeraldBulletPrefab, transform.position, Quaternion.identity);
        emeraldBullet.GetComponent<Bullet>().ShotThis(transform.position, args.direction);
        yield return new WaitForSeconds(shotCD);
        inCD = false;
    }
}
