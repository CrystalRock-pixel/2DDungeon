using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackDoor : EventRelic
{
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType> { RelicEventType.OnPlayerChangeWeapons,RelicEventType.OnPlayerPickup };
    }

    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        if (eventType == RelicEventType.OnPlayerChangeWeapons)
        {
            AddBackDoor();
        }
        else if(eventType == RelicEventType.OnPlayerPickup)
        {
            AddBackDoor();
        }
    }
    public override void OnAcquire(GameObject _impactObject)
    {
        base.OnAcquire(_impactObject);
        AddBackDoor();
    }
    public void AddBackDoor()
    {
        if (!Player.PlayerInstance.weaponScript.bulletAngleOffset.Contains(-180f))
        {
            Player.PlayerInstance.weaponScript.shotBulletCount++;
            Player.PlayerInstance.weaponScript.bulletAngleOffset.Add(-180f);
        }
    }
}
