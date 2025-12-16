using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldStone : EventRelic
{
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType>() { RelicEventType.OnPlayerWillDied };
    }
    public int goldNeed;
    public float precent;
    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        if (eventType == RelicEventType.OnPlayerWillDied)
        {
            Player player = Player.PlayerInstance;
            float randomValue = UnityEngine.Random.Range(0f, 1f);
            if (player.goldCount >= goldNeed&&randomValue<=precent)
            {
                player.AddOrMinusGold(-goldNeed);
                player.SetDieFalse();
                player.HP = 1f;
            }
        }
    }
}
