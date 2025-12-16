using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RelicManager : MonoBehaviour
{
    private static RelicManager relicManager;
    public static RelicManager Instance
    {
        get
        {
            if(relicManager == null)
            {
                relicManager = FindObjectOfType<RelicManager>();
            }
            return relicManager;
        }
    }

    private List<Relic> activeRelics = new List<Relic>();
    private Dictionary<RelicEventType, List<EventRelic>> eventRegistry = new Dictionary<RelicEventType, List<EventRelic>>();
    GameObject player;
    // 添加遗物
    public void AddRelic(Relic relic)
    {
        activeRelics.Add(relic);
        relic.OnAcquire(player);

        // 注册事件监听
        if (relic is EventRelic eventRelic)
        {
            foreach (var eventType in eventRelic.GetSubscribedEvents())
            {
                if (!eventRegistry.ContainsKey(eventType))
                {
                    eventRegistry[eventType] = new List<EventRelic>();
                }
                eventRegistry[eventType].Add(eventRelic);
            }
        }
    }

    // 触发事件
    public void TriggerEvent(RelicEventType eventType, EventArgs args)
    {
        if (eventRegistry.TryGetValue(eventType, out var relics))
        {
            foreach (var relic in relics)
            {
                relic.OnEventTrigger(eventType, args);
            }
        }
    }

    void Update()
    {
        foreach (var relic in activeRelics)
        {
            relic.OnUpdate(player);
        }
    }
}
