using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static RandomWalkAlgorithms;

public class AStarPathFinder
{
    HashSet<Vector2Int> floorPath=new HashSet<Vector2Int>();//可走路径
    HashSet<Vector2Int> obstaclePath=new HashSet<Vector2Int>();//障碍物路径
    int maxSteps = 10000;
    int currentStep = 0;
    Dictionary<Vector2Int,AStarNode> nodeCache=new Dictionary<Vector2Int,AStarNode>();

    public AStarPathFinder(HashSet<Vector2Int> floorPath, HashSet<Vector2Int> obstaclePath)
    {
        this.floorPath = floorPath;
        this.obstaclePath = obstaclePath;
        nodeCache = new Dictionary<Vector2Int, AStarNode>();
    }

    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int target)
    {
        // 初始化节点缓存
        nodeCache.Clear();

        Heap<AStarNode> openSet = new Heap<AStarNode>(floorPath.Count);
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();

        AStarNode startNode = GetNode(start);
        AStarNode targetNode = GetNode(target);

        if (!startNode.walkable || !targetNode.walkable)
            return new List<Vector2Int>();

        openSet.Add(startNode);

        try
        {
            while (openSet.Count > 0 && currentStep <= maxSteps)//////////
            {
                currentStep++;
                AStarNode currentNode = openSet.RemoveFirst();
                closedSet.Add(currentNode.position);

                if (currentNode.position == target)
                {
                    return RetracePath(startNode, currentNode);
                }

                foreach (Vector2Int neighborPos in GetNeighbors(currentNode.position))
                {
                    if (closedSet.Contains(neighborPos)) continue;

                    AStarNode neighbor = GetNode(neighborPos);
                    if (!neighbor.walkable) continue;

                    int newGCost = currentNode.gCost + GetDistance(currentNode.position, neighborPos);
                    if (newGCost < neighbor.gCost || !openSet.Contains(neighbor))
                    {
                        neighbor.gCost = newGCost;
                        neighbor.hCost = GetDistance(neighborPos, target);
                        neighbor.parent = currentNode;

                        if (!openSet.Contains(neighbor))
                            openSet.Add(neighbor);
                        else
                            openSet.UpdateItem(neighbor);
                    }
                }
            }

            if (currentStep >= maxSteps)
            {
                Debug.Log("寻路超时");
            }
        }
        catch (NullReferenceException)
        {
            Debug.Log("空引用错误 " + currentStep +" "+ openSet.Count+" " + closedSet.Count + " 开始调试");
        }
        return new List<Vector2Int>(); // 空路径表示失败
    }
    

    //动态生成节点，减小内存开销
    private AStarNode GetNode(Vector2Int pos)
    {
        if (!nodeCache.TryGetValue(pos, out AStarNode node))
        {
            bool walkable = floorPath.Contains(pos) && !obstaclePath.Contains(pos);
            node = new AStarNode
            {
                position = pos,
                walkable = walkable,
                HeapIndex = -1,
            };
            nodeCache[pos] = node;
        }
        return node;
    }

    private List<Vector2Int> RetracePath(AStarNode startNode, AStarNode endNode)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        AStarNode currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode.position);
            currentNode = currentNode.parent;
        }
        path.Reverse();
        return path;
    }

    private int GetDistance(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        //模拟对角线移动和直线移动的混合路径 14约等于根号2*10,即对角移动代价
        return dx > dy ? 14 * dy + 10 * (dx - dy) : 14 * dx + 10 * (dy - dx);
    }

    private IEnumerable<Vector2Int> GetNeighbors(Vector2Int pos)
    {
        // 8方向邻居检测
        foreach(var direction in BasicDirection.allDirections)
        {
            if (floorPath.Contains(pos + direction) && !obstaclePath.Contains(pos + direction))/////////
            {
                yield return pos + direction;
            }
        }



        //for (int x = -1; x <= 1; x++)
        //{
        //    for (int y = -1; y <= 1; y++)
        //    {
        //        if (x == 0 && y == 0) continue;
        //        Vector2Int neighbor = new Vector2Int(pos.x + x, pos.y + y);
        //        yield return neighbor;
        //    }
        //}
    }



}
