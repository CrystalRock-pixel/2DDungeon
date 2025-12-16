using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class RandomWalkAlgorithms
{
    public static HashSet<Vector2Int> SimpleRandomWalk(Vector2Int start, int steps)
    {
        HashSet<Vector2Int> path = new HashSet<Vector2Int>();
        Vector2Int current = start;
        path.Add(current);
        for (int i = 0; i < steps; i++)
        {
            Vector2Int direction = BasicDirection.GetRandomDirection();
            current += direction;
            path.Add(current);
        }
        return path;
    }
    
    public static List<Vector2Int> RandomWalkCorridor(Vector2Int startPos, int corridorSteps)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = startPos;
        Vector2Int direction = BasicDirection.GetRandomDirection();
        path.Add(current);
        for (int i = 0; i < corridorSteps; i++)
        {
            if (direction.x == 0)
            {
                path.Add(current + new Vector2Int(1, 0));
                //    path.Add(current + new Vector2Int(-1, 0));
            }
            else if (direction.y == 0)
            {
                path.Add(current + new Vector2Int(0, 1));
                //  path.Add(current + new Vector2Int(0, -1));
            }
            current += direction;
            path.Add(current);
        }
        //补上最后的缺口
        if (direction.x == 0)
        {
            path.Add(current + new Vector2Int(1, 0));
            //  path.Add(current + new Vector2Int(-1, 0));
        }
        else if (direction.y == 0)
        {
            path.Add(current + new Vector2Int(0, 1));
            //   path.Add(current + new Vector2Int(0, -1));
        }
        return path;
    }


    //检查以Start为中心的5*5区域内是否有某个点在path中
    public static bool CheckPath55(Vector2Int start, HashSet<Vector2Int> path)
    {
        foreach (var direction in BasicDirection.directions)
        {
            Vector2Int checkPos = start + direction;
            if (path.Contains(checkPos))
            {
                return false;
            }
            else
            {
                foreach (var direction2 in BasicDirection.directions)
                {
                    Vector2Int checkPos2 = checkPos + direction2;
                    if (path.Contains(checkPos2))
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }
    public static bool CheckPath55(Vector2Int start, HashSet<Vector2Int> path1,HashSet<Vector2Int> path2)
    {
        foreach (var direction in BasicDirection.allDirections)
        {
            Vector2Int checkPos = start + direction;
            if (path1.Contains(checkPos)||path2.Contains(checkPos))
            {
                return false;
            }
            else
            {
                foreach (var direction2 in BasicDirection.allDirections)
                {
                    Vector2Int checkPos2 = checkPos + direction2;
                    if (path1.Contains(checkPos2) || path2.Contains(checkPos2))
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }

}

public static class BasicDirection
{
    public static Vector2Int Up = new Vector2Int(0, 1); // Up
    public static Vector2Int RightUp = new Vector2Int(1, 1); // Up-Right
    public static Vector2Int Right = new Vector2Int(1, 0); // Right
    public static Vector2Int RightDown = new Vector2Int(1, -1); // Down-Right
    public static Vector2Int Down = new Vector2Int(0, -1);// Down
    public static Vector2Int LeftDown = new Vector2Int(-1, -1); // Down-Left
    public static Vector2Int Left = new Vector2Int(-1, 0); // Left
    public static Vector2Int LeftUp = new Vector2Int(-1, 1);//Up-Left
    public static List<Vector2Int> directions = new List<Vector2Int>
        {
            new Vector2Int(1, 0), // Right
            new Vector2Int(-1, 0), // Left
            new Vector2Int(0, 1), // Up
            new Vector2Int(0, -1) // Down
        };
    public static List<Vector2Int> allDirections = new List<Vector2Int>
        {
            new Vector2Int(0, 1), // Up
            new Vector2Int(1, 1), // Up-Right
            new Vector2Int(1, 0), // Right
            new Vector2Int(-1, 1), // Down-Right
            new Vector2Int(0, -1),// Down
            new Vector2Int(-1, -1), // Down-Left
            new Vector2Int(-1, 0), // Left
            new Vector2Int(1, -1)//Up-Left
        };
    public static List<Vector2Int> diagonalDirections = new List<Vector2Int>
        {
            new Vector2Int(1, 1), // Up-Right
            new Vector2Int(1, -1), // Down-Right
            new Vector2Int(-1, -1), // Down-Left
            new Vector2Int(-1, 1) // Up-Left
        };
    public static Vector2Int GetRandomDirection()
    {
        int index = Random.Range(0, directions.Count);
        return directions[index];
    }
    public static Vector2Int GetRandomAllDirections()
    {
        int index = Random.Range(0, allDirections.Count);
        return allDirections[index];
    }
}
