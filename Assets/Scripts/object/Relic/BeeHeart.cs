using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeHeart : EventRelic
{
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType> { RelicEventType.OnPlayerInjured };
    }
    public GameObject beeBullet;
    public int beeCount = 5;
    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        if (eventType == RelicEventType.OnPlayerInjured)
        {
            for (int i = 0; i < beeCount; i++)
            {
                Quaternion rotation=Quaternion.Euler(0, 0, UnityEngine.Random.Range(0,360f));
                Vector2 direction=new Vector2 (0, 1);
                direction=rotation*direction;
                Vector2 pos=Player.PlayerInstance.transform.position;
                GameObject bee = ObjectPoolManager.Instance.Get(beeBullet, pos, rotation);
                if (bee.GetComponent<FollowBullet>() == null)
                {
                    bee.AddComponent<FollowBullet>();
                }
                bee.GetComponent<Bullet>().ShotThis(pos,direction);
            }
        }
    }
}
