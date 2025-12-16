using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "WeightedTile", menuName = "Tiles/Weighted Tile")]
public class WeightedTile : RuleTile
{
    [System.Serializable]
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
