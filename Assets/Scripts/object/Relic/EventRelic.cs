using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class EventRelic :Relic
{
    // 注册需要监听的事件
    public abstract List<RelicEventType> GetSubscribedEvents();

    protected override void Awake()
    {
        base.Awake();
    }
    // 事件触发时执行
    //public abstract void OnEventTrigger(RelicEventType eventType,
    //                                  GameObject _impactObject,
    //                                  EventArgs eventArgs);
    public abstract void OnEventTrigger(RelicEventType eventType,
                                      EventArgs eventArgs);
}
