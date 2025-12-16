using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HPPotion : MonoBehaviour,IGoods,IObject
{
    public string potionName;
    public string details;
    public int healthCount = 1;
    private PickUpHandler pickUpHandler;
    public int basicPrice = 0;
    private string detailsText;
    public GameObject prefab;
    public GameObject objectPrefab { get { return prefab; }set { prefab = value; } }
    public int BasicPrice { get { return basicPrice; } set { basicPrice = value; } }
    public float priceGrowRate = 0;
    public float PriceGrowRate { get { return priceGrowRate; }set { priceGrowRate = value; } }
    private int price = 0;
    public int Price { get { return price; } set { price = value; } }
    private void Awake()
    {
        detailsText = potionName + "\n" + details + "\n" + "按E拾取";
        pickUpHandler = new PickUpHandler(3f, transform.position, Health, detailsText);
    }
    private void Update()
    {
        pickUpHandler.Update(Player.PlayerInstance.transform.position);
    }
    public void UpdateInfo()
    {
        detailsText = potionName + "\n" + details + "\n" + "价格:" + Price;
        pickUpHandler = new PickUpHandler(3f, transform.position, Health, detailsText);
        pickUpHandler.SetBuyMoney(Price);
    }
    public void Health()
    {
        Player.PlayerInstance.Heal(healthCount);
        Destroy(this.gameObject);
    }
    public void Reset()
    {
        detailsText = potionName + "\n" + details + "\n" + "按E拾取";
        pickUpHandler = new PickUpHandler(3f, transform.position, Health, detailsText);
    }
}
