using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewFloorHelingRelic : EventRelic
{
    public float healPercentage = 1f;

    public TMPro.TMP_Text relicText;

    protected override void Awake()
    {
        base.Awake();
    }
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType> { RelicEventType.OnNewFloorEnter, };
    }

    public override void OnEventTrigger(RelicEventType eventType,
                                     EventArgs eventArgs)
    {
        if (eventType == RelicEventType.OnNewFloorEnter)
        {
            impactObject = GameObject.FindWithTag("Player");
            if (impactObject== null)
            {
                Debug.LogError("NewFloorHelingRelic: impactObject does not have a Player component.");
                return;
            }
            impactObject.GetComponent<Player>().Heal(healPercentage);
        }
    }

    //protected override void OnTriggerEnter2D(Collider2D other)
    //{
    //    base.OnTriggerEnter2D(other);
    //}
    //public override void OnEventTrigger(RelicEventType eventType, GameObject _impactObject, EventArgs eventArgs)
    //{

    //}
}
