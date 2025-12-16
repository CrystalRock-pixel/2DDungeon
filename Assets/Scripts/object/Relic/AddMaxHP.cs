using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddMaxHP : EventRelic
{
    public float addHPCount;
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType>() { RelicEventType.OnPlayerPickup };
    }

    public override void OnAcquire(GameObject _impactObject)
    {
        Player.PlayerInstance.SetAddHP(addHPCount);
    }

    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        throw new NotImplementedException();
    }

    protected override void OnPickUp()
    {
        base.OnPickUp();
    }
}
