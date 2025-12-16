using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WildEagleBow : Bow
{
    public WildEagleBow(string _name, GameObject _bulletPrefab) : base(_name, _bulletPrefab)
    {
    }
    public GameObject goldEagleBowPrefab;
    public override void Awake()
    {
        base.Awake();
        playerScript = GameObject.FindWithTag("Player").GetComponent<Player>();
    }
    private void FixedUpdate()
    {
        if (killEnemyCount >= 30)
        {
            LevelUPTOGoldBow();
            killEnemyCount = 0; // 重置击杀计数
        }
    }
    private void LevelUPTOGoldBow()
    {
        if(playerScript.weaponsInstanceBag.Count < 9)
        {
            GameObject goldEagleBow = Instantiate(goldEagleBowPrefab, playerScript.transform.position,goldEagleBowPrefab.transform.rotation);
            int weaponIndex= playerScript.AddWeapons(goldEagleBow);
            playerScript.RemoveWeaponsIndex(indexInPlayerBag);
            playerScript.ChangeWeapon(weaponIndex-1);

            this.gameObject.SetActive(true);
            DungeonSourceManager.Instance.StartCoroutinePlayerDetailsText("鹰之王子已成为鹰之王，它将带领你走向胜利！\n");

            Destroy(this.gameObject);
            //Debug.Log("鹰之王子已成为鹰之王，它将带领你走向胜利！");
        }
        else
        {
            playerScript.RemoveWeaponsIndex(indexInPlayerBag);
            DungeonSourceManager.Instance.StartCoroutinePlayerDetailsText("你容不下鹰之王，它已离你而去\n");

            Destroy(this.gameObject);
            //Debug.Log("你容不下鹰之王，它已离你而去");
        }
    }
}
