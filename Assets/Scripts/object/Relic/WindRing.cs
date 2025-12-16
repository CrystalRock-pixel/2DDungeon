using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class WindRing : EventRelic
{
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType> { RelicEventType.OnPlayerPickup };
    }
    public float velocityAddCount = 1;
    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        if(eventType == RelicEventType.OnPlayerPickup)
        {
            Player.PlayerInstance.velocity += velocityAddCount;
        }
    }

    public override void OnAcquire(GameObject _impactObject)
    {
        base.OnAcquire(_impactObject);
        Player.PlayerInstance.velocity += velocityAddCount;
    }
}
