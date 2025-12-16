using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SimpleRandomWalkDungeonData_", menuName = "DungeonData/SimpleRandomWalkDungeon")]
public class SimpleRandomWalkDungeonData :ScriptableObject
{
    public enum roomKinds
    {
        Start,
        NormalSmall,
        NormalIsland,
        NormalBig,
        NormalHuge,
        Boss,
        PlaneIsland,
        HardSmall,
        Shop,
        Treasure,
    }

    [System.Serializable]
    public struct goodsKinds
    {
        public List<GameObject> goods;
    }

    public roomKinds roomKind = roomKinds.NormalSmall;
    public int iterations = 10;
    public int steps = 10;

    public float potsCreatePrecent=0.1f;
    public float potsContiousPrecent=0.8f;
    public bool RandomlyCurrentPos = false;

    //生成可能随机障碍的数量
    public Vector2 obstacleCountRange = new Vector2(2, 5);

    //障碍物的大小迭代次数范围
    public Vector2 obstacleSizeRange=new Vector2(3, 5);

    public Vector2 enemyCountRange = new Vector2(1, 5);
    public List<GameObject> enemyKinds = new List<GameObject>();
    public List<goodsKinds> goodsList = new List<goodsKinds>();
}
