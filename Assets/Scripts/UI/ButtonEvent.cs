using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonEvent : MonoBehaviour
{
    public void ItemClick()
    {
        //获取点击UI挂载的数据脚本
        PackagerPanel packagerPanel = GetComponentInParent<PackagerPanel>();
        UIItemDataStore itemData = GetComponent<UIItemDataStore>();
        if (itemData != null)
        {
            // 显示物品信息
            packagerPanel.SetDetailsPanel(itemData);
        }
    }
    public void ButtonDestoryCancel()
    {
        PackagerPanel packagerPanel = GetComponentInParent<PackagerPanel>();
        packagerPanel.HideDestoryPanel();
    }
    public void ButtonDestory()
    {
        PackagerPanel packagerPanel = GetComponentInParent<PackagerPanel>();
        UIItemDataStore itemData = packagerPanel.currentItem;
        if (itemData.itemID > 0)
        {
            Player.PlayerInstance.RemoveWeapon(itemData.itemID);
        }
        else if (itemData.itemID == 0)
        {
            packagerPanel.UIDestoryDetails.GetComponent<TMP_Text>().text = "你不能删除你的第一把武器";
        }
        packagerPanel.weaponList = Player.PlayerInstance.GetWeaponBagList();
        packagerPanel.LoadResourceForUIWeaponItem();
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
