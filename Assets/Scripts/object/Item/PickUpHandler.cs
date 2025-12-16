using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpHandler
{
    private readonly float pickUpDistance = 5f;
    private Vector2 itemPos;
    private Action onPickUp;
    public string pickUpDetails;

    private int moneyNeedIfIsGoods;
    public PickUpHandler(float pickUpDistance, Vector2 itemPos, Action onPickUp,string pickUpDetails)
    {
        this.pickUpDistance = pickUpDistance;
        this.itemPos = itemPos;
        this.onPickUp = onPickUp;
        this.pickUpDetails = pickUpDetails;
        this.moneyNeedIfIsGoods = 0;
    }

    public void Update(Vector2 playerPosition)
    {
        if ((playerPosition - itemPos).magnitude <= pickUpDistance)
        {
            DungeonSourceManager.Instance.StartCoroutinePlayerDetailsText(pickUpDetails);
            if (Input.GetKeyDown(KeyCode.E))
            {
                int playerMoney = Player.PlayerInstance.goldCount;
                if (playerMoney >= moneyNeedIfIsGoods)
                {
                    onPickUp?.Invoke();
                    Player.PlayerInstance.AddOrMinusGold(-moneyNeedIfIsGoods);
                }
                else
                {
                    DungeonSourceManager.Instance.StartCoroutinePlayerDetailsText("Âò²»Æð±ðÃþ");
                }
            }
        }
    }
    public void SetBuyMoney(int money)
    {
        moneyNeedIfIsGoods=money;
    }
    public void AddDetails(string details)
    {
        pickUpDetails += details;
    }
}
