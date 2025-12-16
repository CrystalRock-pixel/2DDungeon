using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemClick : ListenButtonClick
{
    protected override void OnLeftClick()
    {
        base.OnLeftClick();
        //获取点击UI挂载的数据脚本
        PackagerPanel packagerPanel = GetComponentInParent<PackagerPanel>();
        UIItemDataStore itemData = GetComponent<UIItemDataStore>();
        Player player= GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        packagerPanel.SetDetailsPanel(itemData);
        if (itemData.itemName != string.Empty)
        {
            // 显示物品信息
            player.ChangeWeapon(itemData.itemID);
        }
    }

    protected override void OnRightClick()
    {
        base.OnRightClick();
        PackagerPanel packagerPanel = GetComponentInParent<PackagerPanel>();
        UIItemDataStore itemData = GetComponent<UIItemDataStore>();
        Player player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        packagerPanel.SetDetailsPanel(itemData);
        packagerPanel.ShowDestoryPanel(itemData.itemID);
    }
}
