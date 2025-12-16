using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KiJinSeja : EventRelic
{
    public override List<RelicEventType> GetSubscribedEvents()
    {
        return new List<RelicEventType>() { RelicEventType.OnPlayerUseSkill };
    }
    public float effectTime = 5f;
    private Quaternion oriRotation;
    private Coroutine coroutine;
    private void Start()
    {
        oriRotation=CameraMove.CameraInstance.transform.rotation;
    }
    public override void OnEventTrigger(RelicEventType eventType, EventArgs eventArgs)
    {
        if(eventType== RelicEventType.OnPlayerUseSkill)
        {
            if (coroutine == null)
            {
                coroutine = StartCoroutine(ReserveWorld());
            }
            else
            {
                StopCoroutine(coroutine);
                coroutine=StartCoroutine(ReserveWorld());
            }
        }
    }
    private IEnumerator ReserveWorld()
    {
        CameraMove.CameraInstance.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
        yield return new WaitForSeconds(effectTime);
        CameraMove.CameraInstance.transform.rotation = oriRotation;
    }
}
