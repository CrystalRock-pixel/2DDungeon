using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostLight : EventRelic
{
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType>() { RelicEventType.OnPlayerUseSkill};
    }
    public float invincibleTime=1f;
    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        if(eventType == RelicEventType.OnPlayerUseSkill)
        {
            Player.PlayerInstance.SetInvincible(invincibleTime);
        }
    }
}
