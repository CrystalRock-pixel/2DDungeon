using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

using SRWDD = SimpleRandomWalkDungeonData;
public class CorridorFirstDungeonGenerator : SimpleRandomWalkDungeonGenerator
{
    [SerializeField]
    private int corridorStep = 10;//走廊长度
    [SerializeField]
    private Vector2Int corridorStepsRange= new Vector2Int(10,10);
    [SerializeField]
    private int corridorCount = 5;//走廊数量
    [SerializeField]
    [Range(0.1f, 1)]
    private float corridorPrecent = 0.5f;

    private HashSet<Vector2Int> walkablePath = new HashSet<Vector2Int>();
    private HashSet<Vector2Int> unwalkablePath = new HashSet<Vector2Int>();
    private HashSet<Vector2Int> shopPath= new HashSet<Vector2Int>();

    public List<roomParameterKVPair> roomParameterList = new List<roomParameterKVPair>();

    [System.Serializable]
    public struct roomParameterKVPair
    {
        public SRWDD.roomKinds roomKind;
        public SRWDD roomParameter;
    }
    protected Dictionary<SRWDD.roomKinds, SRWDD> roomParameters;

    List<Vector2Int> potentialRoomPos = new List<Vector2Int>();
    public override void RunRandomDungeonGenerator()
    {
        surroundBox = new SurroundBox();
        roomParameters= roomParameterList.ToDictionary(x => x.roomKind, x => x.roomParameter);
        potentialRoomPos = new List<Vector2Int>();

        FirstGenerateCorridor(startPos, corridorStepsRange);
    }
    public override void RunRandomDungeonGenerator(DungeonData dungeonData)
    {
        surroundBox = new SurroundBox();
        walkablePath = new HashSet<Vector2Int>();
        unwalkablePath= new HashSet<Vector2Int>();
        shopPath = new HashSet<Vector2Int>();
        roomParameters=dungeonData.roomParameterList.ToDictionary(x => x.roomKind, x => x.roomParameter);
        potentialRoomPos= new List<Vector2Int>();
        corridorCount = dungeonData.corridorCount;
        corridorPrecent = dungeonData.corridorPrecent;
        corridorStepsRange = dungeonData.corridorStepsRange;
        corridorStep = dungeonData.corridorStep;
        potentialRoomPos=new List<Vector2Int>();

        FirstGenerateCorridor(startPos, corridorStepsRange);
    }
    private void FirstGenerateCorridor(Vector2Int startPos, Vector2Int corridorStepsRange)
    {


        HashSet<Vector2Int> corridorPath= new HashSet<Vector2Int>();

        potentialRoomPos=CreateCorridor(corridorPath, corridorStepsRange);
        DungeonSourceManager.Instance.LoadingProgress = 0.1f;

        UpdateSurroundBox(corridorPath,surroundBox);

        HashSet<Vector2Int> obstaclesPath = new HashSet<Vector2Int>();
        HashSet<Vector2Int> roomsPath =new HashSet<Vector2Int>();
        (roomsPath, obstaclesPath) = CreateRooms(roomParameters, potentialRoomPos);
        DungeonSourceManager.Instance.LoadingProgress = 0.6f;


        HashSet<Vector2Int> dungeonPath = new HashSet<Vector2Int>(corridorPath);
        dungeonPath.UnionWith(roomsPath);

        //生成房间后检查是否存在死胡同
        List<Vector2Int> deadEndPaths= FindAllDeadEnds(potentialRoomPos,dungeonPath);
        HashSet<Vector2Int> deadEndObstacles = new HashSet<Vector2Int>();
        HashSet<Vector2Int> deadEndRoomPaths=new HashSet<Vector2Int>();
        (deadEndRoomPaths, deadEndObstacles) = CreateRoomsOnDeadEnds(roomParameters, deadEndPaths);
        DungeonSourceManager.Instance.LoadingProgress = 0.8f;


        obstaclesPath.UnionWith(deadEndObstacles);
        dungeonPath.UnionWith(deadEndRoomPaths);

        UpdateSurroundBox(dungeonPath, surroundBox);
        

        HashSet<Vector2Int> wallPath =GetWallPath(dungeonPath,surroundBox);
        OptimizeCorridorWall(corridorPath,wallPath,dungeonPath);
       // wallPath.ExceptWith(dungeonPath);//除去地板

        HashSet<Vector2Int> safePath=new HashSet<Vector2Int>(dungeonPath);
        safePath.ExceptWith(wallPath);
        safePath.ExceptWith(obstaclesPath);
        DungeonSourceManager.Instance.SetSafePath(safePath);
        DungeonSourceManager.Instance.LoadingProgress = 0.9f;

        walkablePath.UnionWith(dungeonPath);
        unwalkablePath.UnionWith(wallPath);
        unwalkablePath.UnionWith(obstaclesPath);

        paintTilemap.PaintWallTiles(wallPath);
        paintTilemap.PaintFloorTiles(safePath);
        paintTilemap.PaintShopTiles(shopPath);
        paintTilemap.PaintObstacleTiles(obstaclesPath);

        DungeonSourceManager.Instance.LoadingProgress = 1f;
        //    paintTilemap.PaintDebugTiles(safePath);
        //paintTilemap.PaintDebugTiles(deadEndPaths);
        //    paintTilemap.PaintDebugTiles(corridorPath);
    }



    //死胡同可能生成在每个走廊的末尾，获取潜在房间列表检测死胡同
    private List<Vector2Int> FindAllDeadEnds(List<Vector2Int> potentialDeadEndsPath,HashSet<Vector2Int> roomsPath)
    {
        List<Vector2Int> deadEndsPath = new List<Vector2Int>();
        foreach (var path in potentialDeadEndsPath)
        {
            int neighbourCount = 0;
            foreach (var direction in BasicDirection.directions)
            {
                Vector2Int neighbourPos = path + direction;
                if (roomsPath.Contains(neighbourPos))
                {
                    neighbourCount++;
                }
            }
            if (neighbourCount <= 2)
            {
                deadEndsPath.Add(path);
            }
        }
        return deadEndsPath;
    }
    private (HashSet<Vector2Int>,HashSet<Vector2Int>) CreateRoomsOnDeadEnds(Dictionary<SRWDD.roomKinds, SRWDD> roomParameters,List<Vector2Int> deadEndPath)
    {
        HashSet<Vector2Int> roomsPath = new HashSet<Vector2Int>();
        HashSet<Vector2Int> obstaclesPath = new HashSet<Vector2Int>();
        SRWDD roomParameter = SelectRandomRoomParametersFromDictionary(roomParameters);

        foreach (var deadEnd in deadEndPath)
        {
            //SetSimpleDungeonParameters(roomParameter);
            var (roomPath, obstaclePath) = CreateRoom(roomParameter, deadEnd);
            roomsPath.UnionWith(roomPath);
            obstaclesPath.UnionWith(obstaclePath);
        }
        return (roomsPath, obstaclesPath);
    }

    private (HashSet<Vector2Int>,HashSet<Vector2Int>) CreateRooms(Dictionary<SRWDD.roomKinds, SRWDD> roomParameters,List<Vector2Int> potentialRoomPos)
    {
        HashSet<Vector2Int> roomsPath = new HashSet<Vector2Int>();
        HashSet<Vector2Int> obstaclesPath = new HashSet<Vector2Int>();
        bool alreadyHaveShop = false;
        //随机选择房间类型
        SRWDD roomParameter=SelectRandomRoomParametersFromDictionary(roomParameters);

        int roomToCreateCount = Mathf.RoundToInt(corridorCount * corridorPrecent);

            List<Vector2Int> roomToCreate = potentialRoomPos
            .OrderBy(x => Guid.NewGuid())
            .Take(roomToCreateCount)
            .ToList();//随机选择roomToCreateCount个房间并组成roomToCreate列表
        foreach (var roomPos in roomToCreate)
        {
            //SetSimpleDungeonParameters(roomParameter);
            //随机选择房间类型
            roomParameter = SelectRandomRoomParametersFromDictionary(roomParameters);

            if (roomParameter.roomKind == SRWDD.roomKinds.Shop && alreadyHaveShop)
            {
                while (roomParameter.roomKind == SRWDD.roomKinds.Shop)
                {
                    roomParameter = SelectRandomRoomParametersFromDictionary(roomParameters);
                }
            }
            else if(roomParameter.roomKind == SRWDD.roomKinds.Shop && !alreadyHaveShop)
            {
                alreadyHaveShop = true;
            }

            var (roomPath,obstaclePath) = CreateRoom(roomParameter,roomPos);
            if (roomParameter.roomKind == SimpleRandomWalkDungeonData.roomKinds.Shop)
            {
                shopPath.UnionWith(roomPath);
            }
            roomsPath.UnionWith(roomPath);
            obstaclesPath.UnionWith(obstaclePath);
        }
        return (roomsPath, obstaclesPath);
    }


    //生成走廊，返回潜在房间位置（能够生产房间的位置）
    private List<Vector2Int> CreateCorridor(HashSet<Vector2Int> corridorPath,Vector2Int corridorStepsRange)
    {
        Vector2Int currentPos = startPos;
        List<Vector2Int> potentialRoomPos = new List<Vector2Int>();
        HashSet<Vector2Int> currentCorridorPath = new HashSet<Vector2Int>();
        corridorStep = UnityEngine.Random.Range(corridorStepsRange.x, corridorStepsRange.y);
        for (int i = 0; i < corridorCount; i++)
        {
            var corridor = RandomWalkAlgorithms.RandomWalkCorridor(currentPos, corridorStep);
            currentPos = corridor[corridor.Count- 2];
            potentialRoomPos.Add(currentPos);
            corridorPath.UnionWith(corridor);
        }
        return potentialRoomPos;
    }

    private void OptimizeCorridorWall(HashSet<Vector2Int> corridorPaths,HashSet<Vector2Int> wallPaths,HashSet<Vector2Int> dungeonPaths)
    {
        foreach(var  corridorPath in corridorPaths)
        {
            foreach (var direction in BasicDirection.allDirections)
            {
                Vector2Int wallPos = corridorPath + direction;
                if (!dungeonPaths.Contains(wallPos)&&!wallPaths.Contains(wallPos))
                {
                    wallPaths.Add(wallPos);
                }
            }
        }
    }

    protected SRWDD SelectRandomRoomParametersFromDictionary(Dictionary<SRWDD.roomKinds, SRWDD> roomParameters)
    {
        var Keys = roomParameters.Keys.ToList();
        var randomKey = Keys[UnityEngine.Random.Range(0, Keys.Count)];
        return roomParameters[randomKey];
    }

    public override (HashSet<Vector2Int>,HashSet<Vector2Int>) GetDungeonPath()
    {
        return (walkablePath, unwalkablePath);
    }
}
