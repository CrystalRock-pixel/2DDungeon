using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PackagerPanel : BasePanel
{
    public UIItemDataStore currentItem;
    Transform UIbagItemGroup;
    List<Transform> UIweaponItemList = new List<Transform>();
    Transform UIweaponItem1;
    Transform UIweaponItem2;
    Transform UIweaponItem3;
    Transform UIweaponItem4;
    Transform UIweaponItem5;
    Transform UIweaponItem6;
    Transform UIweaponItem7;
    Transform UIweaponItem8;
    Transform UIweaponItem9;
    Transform UIweaponItem10;
    Transform UIDetailsWeaponItem;
    Transform UIDetailsWeaponname;
    Transform UIDetailsWeaponMaxAmmo;
    Transform UIDetailsWeaponMaxManazine;
    Transform UIDetailsWeaponDetails;
    Transform UIDestoryPanel;
    public Transform UIDestoryDetails;
    Transform UIDestoryButton;
    Transform UIDestoryCancelButton;

    public GameObject player;
    private Player playerScript;

    public List<Weapon> weaponList;
    private string destoryDetails;

    private void Awake()
    {
        UIbagItemGroup = transform.Find("Centre/BagItemGroup");
        UIweaponItem1 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem");
        UIweaponItem2 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (1)");
        UIweaponItem3 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (2)");
        UIweaponItem4 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (3)");
        UIweaponItem5 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (4)");
        UIweaponItem6 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (5)");
        UIweaponItem7 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (6)");
        UIweaponItem8 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (7)");
        UIweaponItem9 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (8)");
        UIweaponItem10 = transform.Find("Centre/BagItemGroup/Viewport/Content/WeaponUIItem (9)");
        UIweaponItemList=new List<Transform>()
        {
            UIweaponItem1,
            UIweaponItem2,
            UIweaponItem3,
            UIweaponItem4,
            UIweaponItem5,
            UIweaponItem6,
            UIweaponItem7,
            UIweaponItem8,
            UIweaponItem9,
            UIweaponItem10
        };
        UIDetailsWeaponItem = transform.Find("Centre/DetailPanel/Centre/Weapon");
        UIDetailsWeaponname = transform.Find("Centre/DetailPanel/Top/WeaponName");
        UIDetailsWeaponMaxAmmo = transform.Find("Centre/DetailPanel/CentreBottom/MaxAmmo");
        UIDetailsWeaponMaxManazine = transform.Find("Centre/DetailPanel/CentreBottom/MaxMagazine");
        UIDetailsWeaponDetails = transform.Find("Centre/DetailPanel/Bottom/Details");
        UIDestoryPanel= transform.Find("Bottom/Destory");
        UIDestoryDetails = transform.Find("Bottom/Destory/DestoryDetails/DestoryText");
        UIDestoryButton = transform.Find("Bottom/Destory/DestoryButton");
        UIDestoryCancelButton = transform.Find("Bottom/Destory/CancelButton");

        HideDestoryPanel();

        player = GameObject.FindGameObjectWithTag("Player");
        playerScript = player.GetComponent<Player>();

        weaponList =playerScript.GetWeaponBagList();
        LoadResourceForUIWeaponItem();
    }

    public void LoadResourceForUIWeaponItem()
    {
        int i = 0;
        for (i = 0; i < weaponList.Count; i++)
        {
            if (weaponList[i] != null)
            {
                UIweaponItemList[i].GetChild(1).GetComponent<Image>().sprite = weaponList[i].weaponPrefab.GetComponent<SpriteRenderer>().sprite;
                Transform bottom = UIweaponItemList[i].GetChild(2);
                bottom.GetChild(0).GetComponent<TMP_Text>().text = weaponList[i].weaponName;

                UIItemDataStore uiDataStore= UIweaponItemList[i].GetComponent<UIItemDataStore>();

                uiDataStore.itemID = i;
                uiDataStore.itemImage = UIweaponItemList[i].GetChild(1).GetComponent<Image>();
                uiDataStore.itemName = weaponList[i].weaponName;
                uiDataStore.itemDetails = weaponList[i].weaponDetails;
                uiDataStore.itemMaxAmmo = weaponList[i].maxAmmo;
                uiDataStore.itemMaxMaganize = weaponList[i].magazineSize;
            }
        }
        for(int j=i;j < UIweaponItemList.Count; j++)
        {
                UIweaponItemList[j].GetChild(1).GetComponent<Image>().color = new Color(0, 0, 0, 0);
                Transform bottom = UIweaponItemList[j].GetChild(2);
                bottom.GetChild(0).GetComponent<TMP_Text>().text = "空的";
        }
    }

    public void SetDetailsPanel(UIItemDataStore uiItemDataStore)
    {
        UIDetailsWeaponItem.GetComponent<Image>().sprite = uiItemDataStore.itemImage.sprite;
        UIDetailsWeaponname.GetComponent<TMP_Text>().text = uiItemDataStore.itemName;
        UIDetailsWeaponMaxAmmo.GetComponent<TMP_Text>().text = "最大弹药量: " + uiItemDataStore.itemMaxAmmo.ToString();
        UIDetailsWeaponMaxManazine.GetComponent<TMP_Text>().text = "最大弹匣量: " + uiItemDataStore.itemMaxMaganize.ToString();
        UIDetailsWeaponDetails.GetComponent<TMP_Text>().text = uiItemDataStore.itemDetails;
        currentItem = uiItemDataStore;
        HideDestoryPanel();
    }
    public void ShowDestoryPanel(int itemId)
    {
        UIDestoryPanel.gameObject.SetActive(true);
    }
    public void HideDestoryPanel()
    {
        UIDestoryDetails.GetComponent<TMP_Text>().text = "武器有种神奇的力量缠绕在你身上,想摆脱它就只能销毁它";
        UIDestoryPanel.gameObject.SetActive(false);
    }
    public void SetDetailsNull()
    {
        UIDetailsWeaponItem.GetComponent<Image>().sprite = null;
        UIDetailsWeaponname.GetComponent<TMP_Text>().text = "";
        UIDetailsWeaponMaxAmmo.GetComponent<TMP_Text>().text = "";
        UIDetailsWeaponMaxManazine.GetComponent<TMP_Text>().text = "";
        UIDetailsWeaponDetails.GetComponent<TMP_Text>().text = "或许你应该试试点击一件武器？";
    }
}
