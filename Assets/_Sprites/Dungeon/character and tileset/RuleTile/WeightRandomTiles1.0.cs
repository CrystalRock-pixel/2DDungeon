using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "WeightedTile", menuName = "Tile/Weighted Tile")]
public class WeightedRandomTile : RuleTile<CustomeTile.Neighbor>
{
    [System.Serializable]

    public class Neighbor : RuleTile.TilingRule.Neighbor
    {
        public const int Null = 3;
        public const int NotNull = 4;
        public const int Other = 5;
    }

    public override bool RuleMatch(int neighbor, TileBase tile)
    {

        switch (neighbor)
        {
            case Neighbor.Null: return tile == null;
            case Neighbor.NotNull: return tile != null;
            case Neighbor.Other: return tile != this && tile != null;
        }
        return base.RuleMatch(neighbor, tile);
    }
    public struct SpriteWeight
    {
        public Sprite sprite;
        public float weight;
    }

    public SpriteWeight[] weightedSprites;

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        base.GetTileData(position, tilemap, ref tileData);

        if (weightedSprites == null || weightedSprites.Length == 0)
            return;

        // 计算总权重
        float totalWeight = 0;
        foreach (var sw in weightedSprites)
            totalWeight += sw.weight;

        // 按权重随机选择
        float randomValue = Random.Range(0, totalWeight);
        float currentWeight = 0;
        foreach (var sw in weightedSprites)
        {
            currentWeight += sw.weight;
            if (randomValue <= currentWeight)
            {
                tileData.sprite = sw.sprite;
                break;
            }
        }
    }
}
