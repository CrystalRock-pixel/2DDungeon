using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TraceEye : EventRelic
{
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType>() { RelicEventType.OnPlayerAttack };
    }
    public float detectRadius = 5f;    // 检测半径
    public float rotateSpeed = 5f;      // 转向速度(度/秒)
    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        if (eventType == RelicEventType.OnPlayerAttack&&eventArgs is RelicEventOnPlayerAttackArgs)
        {
            RelicEventOnPlayerAttackArgs args = (RelicEventOnPlayerAttackArgs)eventArgs;
            List<GameObject> bulletList = args.bulletList;
            if (bulletList != null)
            {
                foreach (GameObject bullet in bulletList)
                {
                    if (bullet.GetComponent<FollowBullet>() == null)
                    {
                        bullet.AddComponent<FollowBullet>();
                        bullet.GetComponent<FollowBullet>().SetParameters(detectRadius, rotateSpeed);
                    }
                }
            }
        }
    }
}
