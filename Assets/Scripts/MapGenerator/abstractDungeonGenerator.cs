using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractDungeonGenerator : MonoBehaviour
{
    [SerializeField]
    protected Vector2Int startPos = Vector2Int.zero;
    [SerializeField]
    protected PaintTilemap paintTilemap;
    [SerializeField]
    public SurroundBox surroundBox;

    public void DungeonGenerate()
    {
        paintTilemap.ClearAllTile();
        RunRandomDungeonGenerator();
    }
    public void DungeonGenerate(DungeonData dungeonData)
    {
        paintTilemap.ClearAllTile();
        RunRandomDungeonGenerator(dungeonData);
    }

    public abstract void RunRandomDungeonGenerator();
    public abstract void RunRandomDungeonGenerator(DungeonData dungeonData);
    //获取能走和不能走的坐标
    public abstract (HashSet<Vector2Int>, HashSet<Vector2Int>) GetDungeonPath();
}
