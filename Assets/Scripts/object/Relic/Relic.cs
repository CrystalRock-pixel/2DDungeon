using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public abstract class Relic : MonoBehaviour,IGoods,IObject
{
    public string relicName;
    public string description;
    public string relicdetails;
    public Sprite icon;
    public GameObject impactObject;
    public GameObject relicPrefab;
    public GameObject objectPrefab { get { return relicPrefab; }set { relicPrefab = value; } }

    private PickUpHandler pickUpHandler;
    private float pickUpDistance = 3f;
    private string pickUpDetails = "按E拾取武器";
    private Action<Vector2> pickUpAction;
    //public GameObject impactObject;

    #region//物品接口实现
    public int basicPrice = 0;
    public int BasicPrice { get { return basicPrice; } set { basicPrice = value; } }

    public float priceGrowRate = 0f;
    public float PriceGrowRate { get { return priceGrowRate; }set { priceGrowRate = value; } }

    private int price = 0;
    public int Price { get { return price; } set { price = value; } }

    public void UpdateInfo()
    {
        pickUpDetails = relicName + "\n" + description + "\n" + relicdetails + "\n"+ "价格:" + Price;
        pickUpAction -= pickUpHandler.Update;
        pickUpHandler = new PickUpHandler(3f, transform.position, OnPickUp, pickUpDetails);
        pickUpAction += pickUpHandler.Update;
        pickUpHandler.SetBuyMoney(Price);
    }


    #endregion

    protected virtual void Awake()
    {
        pickUpDistance = 3f;
        pickUpDetails=relicName+"\n"+description+"\n"+relicdetails+"\n";
        pickUpHandler = new PickUpHandler(pickUpDistance, transform.position, OnPickUp, pickUpDetails);

        pickUpAction+=pickUpHandler.Update;
    }

    protected virtual void Update()
    {
        if (pickUpAction != null)
        {
            pickUpAction(Player.PlayerInstance.transform.position);
        }
    }
    protected virtual void OnPickUp()
    {
        Player.PlayerInstance.AddRelic(this.gameObject);
        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
        pickUpAction -= pickUpHandler.Update;
    }
    // 遗物激活时调用（首次获得）
    public virtual void OnAcquire(GameObject _impactObject) { }

    // 遗物持续生效（每帧/回合调用）
    public virtual void OnUpdate(GameObject _impactObject) { }

    // 遗物失效时调用（如被移除）
    public virtual void OnRemove(GameObject _impactObject) { }
    public void Reset()
    {
        pickUpDetails = relicName + "\n" + description + "\n" + relicdetails + "\n";
        pickUpHandler = new PickUpHandler(pickUpDistance, transform.position, OnPickUp, pickUpDetails);
    }

    //protected virtual void OnTriggerEnter2D(Collider2D other)
    //{
    //    if (other.CompareTag("Player"))
    //    {
    //        string details = relicName + "\n" + description + "\n" + relicdetails;
    //        StartCoroutine(other.gameObject.GetComponent<Player>().SetDetailsText(details));
    //    }
    //}
}
// 事件类型枚举
public enum RelicEventType
{
    OnNewFloorEnter,
    OnPlayerAttack,
    OnPlayerPickup,
    OnPlayerChangeWeapons,
    OnPlayerUseSkill,
    OnPlayerInjured,
    OnPlayerWillDied,
}