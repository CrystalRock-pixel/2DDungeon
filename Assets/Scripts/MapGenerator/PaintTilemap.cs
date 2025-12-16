using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.Timeline;
using static RandomWalkAlgorithms;

public class PaintTilemap : MonoBehaviour
{
    [SerializeField]
    private Tilemap floorMap;
    [SerializeField]
    private Tilemap otherMap;
    //[SerializeField]
    //private Tilemap wallMap;
    //[SerializeField]
    //private Tilemap debugMap;

    [SerializeField]
    private TileBase floorTile;
    [SerializeField]
    private TileBase wallTile;
    [SerializeField]
    private TileBase holeTile;
    [SerializeField]
    private TileBase debugTile;
    [SerializeField]
    private TileBase obstacleTile;
    [SerializeField]
    private TileBase shopTile;


    public void PaintFloorTiles(IEnumerable<Vector2Int> floorPos)
    {
        PaintTiles(floorPos, floorMap, floorTile);
    }
    public void PaintWallTiles(IEnumerable<Vector2Int> wallPos)
    {
        PaintTiles(wallPos, floorMap, wallTile);
    }
    public void PaintHoleTiles(IEnumerable<Vector2Int> holePos)
    {
        PaintTiles(holePos, floorMap, holeTile);
    }
    public void PaintDebugTiles(IEnumerable<Vector2Int> debugPos)
    {
        PaintTiles(debugPos, floorMap, debugTile);
    }
    public void PaintObstacleTiles(IEnumerable<Vector2Int> obstaclePos)
    {
        PaintTiles(obstaclePos, floorMap, obstacleTile);
    }
    public void PaintShopTiles(IEnumerable<Vector2Int> shopPos)
    {
        PaintTiles(shopPos, floorMap, shopTile);
    }

    private void PaintTiles(IEnumerable<Vector2Int> floorPos,Tilemap tilemap, TileBase tile)
    {
        foreach (Vector2Int pos in floorPos)
        {
            var tilePos = tilemap.WorldToCell((Vector3Int)pos);
            tilemap.SetTile(tilePos, tile);
        }
    }

    public void ClearAllTile()
    {
        floorMap.ClearAllTiles();
        //wallMap.ClearAllTiles();
        //debugMap.ClearAllTiles();
    }
}
