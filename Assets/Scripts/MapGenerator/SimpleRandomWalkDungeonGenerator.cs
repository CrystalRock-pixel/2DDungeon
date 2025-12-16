using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static RandomWalkAlgorithms;
using static Unity.Burst.Intrinsics.X86.Sse4_2;

using SRWDD = SimpleRandomWalkDungeonData;
public class SurroundBox
{
    public int padding = 1;
    HashSet<Vector2Int> externalPath = new HashSet<Vector2Int>();//包括空区域和墙
    public int xMin;
    public int xMax;
    public int yMin;
    public int yMax;
    public Vector2Int RightUp
    {
        get
        {
            return new Vector2Int(xMax + padding, yMax + padding);
        }
    }
    public Vector2Int LeftDown
    {
        get
        {
            return new Vector2Int(xMin - padding, yMin - padding);
        }
    }
    public Vector2Int LeftUp
    {
        get
        {
            return new Vector2Int(xMin - padding, yMax + padding);
        }
    }
    public Vector2Int RightDown
    {
        get
        {
            return new Vector2Int(xMax + padding, yMin - padding);
        }
    }
    public SurroundBox()
    {
        xMin = int.MaxValue;
        xMax = int.MinValue;
        yMin = int.MaxValue;
        yMax = int.MinValue;
        padding = 1;
        externalPath = new HashSet<Vector2Int>();
    }
    public void AddToExternal(Vector2Int vector2Int)
    {
        externalPath.Add(vector2Int);
    }
    public HashSet<Vector2Int> GetExternalPath()
    {
        return externalPath;
    }
}
public class SimpleRandomWalkDungeonGenerator : AbstractDungeonGenerator
{
    private HashSet<Vector2Int> floorPath;

    private SimpleRandomWalkDungeonData debugSimpleDungeonParametre;

    public GameObject enemyGroup;
    public List<GameObject> candelList;
    public List<GameObject> potList;
    public float candelCreatePrecent;
    //可生产敌人的房间类型列表
    [SerializeField]
    protected List<SimpleRandomWalkDungeonData.roomKinds> enemyRoomKinds = new List<SimpleRandomWalkDungeonData.roomKinds>
    {
        SimpleRandomWalkDungeonData.roomKinds.NormalSmall,
        SimpleRandomWalkDungeonData.roomKinds.NormalIsland,
        SimpleRandomWalkDungeonData.roomKinds.NormalBig,
        SimpleRandomWalkDungeonData.roomKinds.NormalHuge,
        SimpleRandomWalkDungeonData.roomKinds.Shop,
        SimpleRandomWalkDungeonData.roomKinds.Boss,
    };

    private Vector2Int newPos = Vector2Int.zero;


    protected void Start()
    {
        enemyGroup = GameObject.Find("EnemyGroup");
    }
    public override void RunRandomDungeonGenerator()
    {
        CreateRoom(debugSimpleDungeonParametre, newPos);

        Debug.Log($"SurroundBox:{surroundBox.xMin},{surroundBox.yMin},{surroundBox.xMax},{surroundBox.yMax}");
    }
    public override void RunRandomDungeonGenerator(DungeonData dungeonData)
    {

    }
    public HashSet<Vector2Int> GetFloorPath()
    {
        return floorPath;
    }

    //房间生成后最后会被走廊覆盖
    protected (HashSet<Vector2Int>,HashSet<Vector2Int>) CreateRoom(SimpleRandomWalkDungeonData simpleRandomWalkDungeonData,Vector2Int roomPos)
    {
        surroundBox = new SurroundBox();
        floorPath = RunSimpleRandomWalk(simpleRandomWalkDungeonData, roomPos);
        FloodFill_BFS(surroundBox.LeftDown, floorPath);
        floorPath.UnionWith(NarrowFill(floorPath));

        HashSet<Vector2Int> wallPath = GetWallPath(floorPath, surroundBox);

        HashSet<Vector2Int> holePath = SmallHoleFill(floorPath, wallPath);
        floorPath.UnionWith(holePath);

        //因为会被走廊覆盖可能会把障碍物直接切断，可能导致错误，因此障碍物最后绘制
        HashSet<Vector2Int> obstaclePath = CreateObstaclePath(simpleRandomWalkDungeonData, floorPath, wallPath);

        OptimizeWallPath(floorPath, wallPath);

        HashSet<Vector2Int> safePath = new HashSet<Vector2Int>();//安全路径，防止敌人生成时被卡到墙中
        safePath.UnionWith(floorPath);
        safePath.ExceptWith(wallPath);
        safePath.ExceptWith(obstaclePath);
        CreateWallPot(simpleRandomWalkDungeonData, wallPath, safePath);

        HashSet<Vector2Int> enemyPath = CreateEnemyPath(simpleRandomWalkDungeonData, safePath);
        CreateEnemy(simpleRandomWalkDungeonData, enemyPath,safePath);
        CreateCandle(safePath);

        HashSet<Vector2Int> goodPath=CreateGoodsPath(simpleRandomWalkDungeonData,safePath);
        CreateGoods(simpleRandomWalkDungeonData, goodPath, safePath);

        paintTilemap.PaintWallTiles(wallPath);
        if (simpleRandomWalkDungeonData.roomKind == SimpleRandomWalkDungeonData.roomKinds.Shop)
        {
            paintTilemap.PaintShopTiles(floorPath);
        }
        else
        {
            paintTilemap.PaintFloorTiles(floorPath);
        }

      //  paintTilemap.PaintDebugTiles(safePath);

        return (floorPath,obstaclePath);
    }

    //生成敌人可能存在的路径
    protected HashSet<Vector2Int> CreateEnemyPath(SimpleRandomWalkDungeonData simpleRandomWalkDungeonData,HashSet<Vector2Int> floorPath)
    {
        HashSet<Vector2Int> enemyPath = new HashSet<Vector2Int>();
        int enemyCount=(int)UnityEngine.Random.Range(simpleRandomWalkDungeonData.enemyCountRange.x, simpleRandomWalkDungeonData.enemyCountRange.y);
        int remaining=floorPath.Count;
        if (enemyRoomKinds.Contains(simpleRandomWalkDungeonData.roomKind))
        {
            foreach (var floor in floorPath)
            {
                double probability = (double)enemyCount / remaining;

                if(UnityEngine.Random.value < probability)
                {
                    enemyPath.Add(floor);
                    enemyCount--;
                }
                if (enemyCount <= 0)
                {
                    break;
                }
                remaining--;
            }
        }
        return enemyPath;
    }

    //创建敌人
    protected void CreateEnemy(SimpleRandomWalkDungeonData simpleRandomDungeonParameters,HashSet<Vector2Int> enemyPath,HashSet<Vector2Int> safePath)
    {
        foreach(var enemy in enemyPath)
        {
            Vector2 enemyPos = new Vector2(enemy.x, enemy.y);
            enemyPos=DungeonSourceManager.Instance.FindSafeSpawnPoint(enemy,safePath);
            if (enemyPos == default(Vector2))
            {
                Debug.Log(enemyPos+"未找到可靠生成点，生成失败");
            }
            else
            {
                GameObject enemyTemp = ObjectPoolManager.Instance.Get(simpleRandomDungeonParameters.enemyKinds[UnityEngine.Random.Range(0, simpleRandomDungeonParameters.enemyKinds.Count)], enemyPos, Quaternion.identity);
                //enemyTemp.transform.SetParent(enemyGroup.transform);
                //DungeonSourceManager.AddEnemy(enemyTemp);
            }
        }
    }

    protected HashSet<Vector2Int> CreateGoodsPath (SimpleRandomWalkDungeonData simpleRandomDungeonParameters,HashSet<Vector2Int> floorPath)
    {
        HashSet<Vector2Int> goodsPath = new HashSet<Vector2Int>();
        if (simpleRandomDungeonParameters.roomKind == SimpleRandomWalkDungeonData.roomKinds.Shop)
        {
            int goodsCount=simpleRandomDungeonParameters.goodsList.Count;
            int remaining=floorPath.Count;
            foreach (var floor in floorPath)
            {
                double probability = (double)goodsCount / remaining;

                if (UnityEngine.Random.value < probability)
                {
                    goodsPath.Add(floor);
                    goodsCount--;
                }
                if (goodsCount <= 0)
                {
                    break;
                }
                remaining--;
            }
        }
        return goodsPath;
    }
    protected void CreateGoods(SimpleRandomWalkDungeonData simpleRandomDungeonParameters, HashSet<Vector2Int> goodsPath, HashSet<Vector2Int> safePath)
    {
        int i = 0;
        foreach(var good in goodsPath)
        {
            Vector2 goodPos = new Vector2(good.x, good.y);
            goodPos = DungeonSourceManager.Instance.FindSafeSpawnPoint(good, safePath);
            if (goodPos == default(Vector2))
            {
                Debug.Log(goodPos + "未找到可靠生成点，生成失败");
            }
            else
            {
                GameObject goodsPrefab = simpleRandomDungeonParameters.goodsList[i].goods[UnityEngine.Random.Range(0, simpleRandomDungeonParameters.goodsList[i].goods.Count)];
                GameObject goodTemp = ObjectPoolManager.Instance.Get(goodsPrefab,goodPos,goodsPrefab.transform.rotation);
                if(goodTemp.GetComponent<IGoods>() == null)
                {
                    Debug.Log("该物品" + goodTemp + "未实现商品接口");
                }
                else
                {
                    IGoods igoods = goodTemp.GetComponent<IGoods>();
                    int basicPrice =igoods.BasicPrice;
                    float priceGrowRate = igoods.PriceGrowRate;
                    igoods.Price = basicPrice + (int)priceGrowRate * DungeonSourceManager.Instance.level;
                    igoods.UpdateInfo();
                }
                i++;
            }
        }
    }
    protected HashSet<Vector2Int> CreateCandle(HashSet<Vector2Int> safePath)
    {
        HashSet<Vector2Int> candlePath = new HashSet<Vector2Int>();
        foreach(Vector2Int candlePos in safePath)
        {
            float randomValue = UnityEngine.Random.Range(0f, 1f);
            if(randomValue < candelCreatePrecent)
            {
                candlePath.Add(candlePos);
                Vector2 createPos = new Vector2(candlePos.x + 0.5f, candlePos.y + 0.5f);
                GameObject candleTemp = ObjectPoolManager.Instance.Get(candelList[UnityEngine.Random.Range(0,candelList.Count)], createPos, Quaternion.identity);
            }
        }
        return candlePath;
    }
    //生成蜡烛

    #region//生成罐子
    protected void CreateWallPot(SimpleRandomWalkDungeonData parameters,HashSet<Vector2Int> wallPath,HashSet<Vector2Int> safePath)
    {
        float potsPrecent=parameters.potsCreatePrecent;
        float contious=parameters.potsContiousPrecent;
        HashSet<Vector2Int> processedWalls = new();  // 已处理的墙
        HashSet<Vector2Int> generatedPots = new();    // 已生成的罐子
        Queue<Vector2Int> wallQueue = new();          // 待处理的墙队列
                                                      // 第一阶段：初始生成
        foreach (var wall in wallPath)
        {
            if (!processedWalls.Contains(wall))
            {
                TryGeneratePot(wallQueue,wall, isInitial: true,potsPrecent,contious,processedWalls,generatedPots,wallPath,safePath);
            }
        }

        // 第二阶段：连续生成
        while (wallQueue.Count > 0)
        {
            var currentWall = wallQueue.Dequeue();
            TryGeneratePot(wallQueue, currentWall, isInitial: true, potsPrecent, contious, processedWalls, generatedPots, wallPath, safePath);
        }
        foreach(var pot in generatedPots)
        {
            GameObject potTemp= ObjectPoolManager.Instance.Get(potList[UnityEngine.Random.Range(0, potList.Count)],pot,Quaternion.identity);
            potTemp.GetComponent<Pot>().SetHpPrecent(UnityEngine.Random.Range(0.01f, 1f));
        }
    }
    void TryGeneratePot(Queue<Vector2Int> wallQueue,Vector2Int wall, bool isInitial,float createPercent,float continuousPercent,HashSet<Vector2Int> processedWalls,HashSet<Vector2Int> generatedPots, HashSet<Vector2Int> wallPath, HashSet<Vector2Int> safePath)
    {
        // 检查是否已处理
        if (!processedWalls.Add(wall)) return;

        // 获取有效生成方向
        var validDirs = GetValidDirections(wall,safePath,generatedPots);
        if (validDirs.Count == 0) return;

        // 概率检查
        float rand = UnityEngine.Random.Range(0f, 1f);
        float threshold = isInitial ? createPercent : continuousPercent;
        if (rand > threshold) return;

        // 随机选择生成方向
        var dir = validDirs[UnityEngine.Random.Range(0, validDirs.Count)];
        Vector2Int potPos = wall + dir;

        // 记录生成位置
        generatedPots.Add(potPos);

        // 搜索邻近墙进行连续生成
        foreach (var neighborDir in new[] { Vector2Int.up, Vector2Int.down,
             Vector2Int.left, Vector2Int.right })
        {
            Vector2Int neighborWall = wall + neighborDir;
            if (wallPath.Contains(neighborWall))
            {
                wallQueue.Enqueue(neighborWall);
            }
        }
    }
    List<Vector2Int> GetValidDirections(Vector2Int wall,HashSet<Vector2Int> safePath,HashSet<Vector2Int> generatedPots)
    {
        List<Vector2Int> validDirs = new();

        // 定义三个候选方向（下、右、左）
        Vector2Int[] checkDirs = {
        Vector2Int.down,
        Vector2Int.right,
        Vector2Int.left
    };

        foreach (var dir in checkDirs)
        {
            Vector2Int checkPos = wall + dir;
            if (safePath.Contains(checkPos) &&
                !generatedPots.Contains(checkPos))
            {
                validDirs.Add(dir);
            }
        }
        return validDirs;
    }

    #endregion

    //创建障碍物路径
    protected HashSet<Vector2Int> CreateObstaclePath(SRWDD dungeonParameters, HashSet<Vector2Int> floorPath, HashSet<Vector2Int> wallPath)
    {
        HashSet<Vector2Int> obstaclePath = new HashSet<Vector2Int>();
        int obstacleCount = (int)UnityEngine.Random.Range(dungeonParameters.obstacleCountRange.x, dungeonParameters.obstacleCountRange.y);
        int obstacleSize = (int)UnityEngine.Random.Range(dungeonParameters.obstacleSizeRange.x, dungeonParameters.obstacleSizeRange.y);
        List<Vector2Int> floorPathPosList = new List<Vector2Int>(floorPath);
        for (int i = 0; i < obstacleCount; i++)
        {
            //障碍物位置列表，不包括已访问的点
            List<Vector2Int> obstacleList = new List<Vector2Int>();

            //已经迭代过的点，即障碍物内部
            List<Vector2Int> visited = new List<Vector2Int>();

            //所有障碍物位置，即最外圈加上内部
            List<Vector2Int> obstaclePathTemp = new List<Vector2Int>();

            Vector2Int potentialObstaclePos = floorPathPosList[UnityEngine.Random.Range(0, floorPathPosList.Count)];
            obstacleList.Add(potentialObstaclePos);

            for (int j = 0; j < obstacleSize; j++)
            {
                if(obstacleList.Count == 0)
                {
                    break;
                }
                int index = UnityEngine.Random.Range(0, obstacleList.Count-1);
                if (CheckPath55(obstacleList[index], wallPath, obstaclePath))
                {
                    foreach (var direction in BasicDirection.allDirections)
                    {
                        var Vector2IntTemp = obstacleList[index] + direction;
                        if (!visited.Contains(Vector2IntTemp)&&!obstacleList.Contains(Vector2IntTemp))
                        {
                            obstacleList.Add(Vector2IntTemp);
                        }
                    }
                }
                //防止后续障碍物列表不满足扩张条件而被摆出在外
                if (obstacleList.Count > 1)
                {
                    visited.Add(obstacleList[index]);
                }
                obstacleList.RemoveAt(index);
            }
            obstaclePathTemp.AddRange(visited);
            obstaclePathTemp.AddRange(obstacleList);
            obstaclePath.UnionWith(obstaclePathTemp);
        }
        return obstaclePath;
    }
    private HashSet<Vector2Int> RunSimpleRandomWalk(SimpleRandomWalkDungeonData simpleDungeonParametres,Vector2Int startPos)
    {
        Vector2Int currentPos = startPos;
        HashSet<Vector2Int> floorPath = new HashSet<Vector2Int>();
        for (int i = 0; i < simpleDungeonParametres.iterations; i++)
        {
            HashSet<Vector2Int> path = RandomWalkAlgorithms.SimpleRandomWalk(currentPos, simpleDungeonParametres.steps);
            foreach (var pos in path)
            {
                if (pos.x < surroundBox.xMin)
                {
                    surroundBox.xMin = pos.x;
                }
                if (pos.x > surroundBox.xMax)
                {
                    surroundBox.xMax = pos.x;
                }
                if (pos.y < surroundBox.yMin)
                {
                    surroundBox.yMin = pos.y;
                }
                if (pos.y > surroundBox.yMax)
                {
                    surroundBox.yMax = pos.y;
                }
            }

            floorPath.UnionWith(path);
            if (simpleDungeonParametres.RandomlyCurrentPos)
            {
                currentPos = path.ElementAt(UnityEngine.Random.Range(0, path.Count));
            }
        }
        return floorPath;
    }

    protected void UpdateSurroundBox(HashSet<Vector2Int> floorPath,SurroundBox surroundBox)
    {
        foreach (var pos in floorPath)
        {
            if (pos.x < surroundBox.xMin)
            {
                surroundBox.xMin = pos.x;
            }
            if (pos.x > surroundBox.xMax)
            {
                surroundBox.xMax = pos.x;
            }
            if (pos.y < surroundBox.yMin)
            {
                surroundBox.yMin = pos.y;
            }
            if (pos.y > surroundBox.yMax)
            {
                surroundBox.yMax = pos.y;
            }
        }
    }
    protected HashSet<Vector2Int> GetWallPath(HashSet<Vector2Int> floorPath,SurroundBox surroundBox)
    {
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        HashSet<Vector2Int> rawWallPath = FloodFill_BFS(surroundBox.LeftDown, floorPath, visited);
        return rawWallPath;
    }

    protected HashSet<Vector2Int> OptimizeWallPath(HashSet<Vector2Int> floorPath,HashSet<Vector2Int> wallPath)
    {
        HashSet<Vector2Int> externalPath = surroundBox.GetExternalPath();
        externalPath.ExceptWith(wallPath);
        HashSet<Vector2Int> pathToAdd = new HashSet<Vector2Int>();
        foreach (var floor in floorPath)
        {
            foreach(var direction in BasicDirection.allDirections)
            {
                var wallPosTemp = floor + direction;
                if (externalPath.Contains(wallPosTemp)||(!floorPath.Contains(wallPosTemp)&&!wallPath.Contains(wallPosTemp)))
                {
                    pathToAdd.Add(wallPosTemp);
                }
            }
        }
        wallPath.UnionWith(pathToAdd);
        return pathToAdd;
    }

    protected HashSet<Vector2Int> SmallHoleFill(HashSet<Vector2Int> floorPath,HashSet<Vector2Int> wallPath)
    {
       HashSet<Vector2Int> holePath = new HashSet<Vector2Int>();
        HashSet<Vector2Int> externalPath = surroundBox.GetExternalPath();
        //foreach (var floor in floorPath)
        //{
        //    foreach (var direction in RandomWalkAlgorithms.BasicDirection.directions)
        //    {
        //        var holePosTemp = floor + direction;
        //        if (!floorPath.Contains<Vector2Int>(holePosTemp)&&!wallPath.Contains<Vector2Int>(holePosTemp))
        //        {
        //            Debug.Log("holePosTemp" + holePosTemp);
        //            if (CheckHole_DFS(holePosTemp, floorPath, wallPath, 10,out holePath))
        //            {
        //                allHolePath.UnionWith(holePath);
        //            }
        //        }
        //        break;
        //    }
        //}
        for (int i=surroundBox.xMin; i <= surroundBox.xMax; i++)
        {
            for (int j = surroundBox.yMin; j <= surroundBox.yMax; j++)
            {
                var holePosTemp = new Vector2Int(i, j);
                if (!floorPath.Contains<Vector2Int>(holePosTemp) 
                 && !wallPath.Contains<Vector2Int>(holePosTemp)
                 && !externalPath.Contains<Vector2Int>(holePosTemp))
                {
                    //Debug.Log("holePosTemp" + holePosTemp);
                    //if (CheckHole_DFS(holePosTemp, floorPath, wallPath, 10)!=null)
                    //{
                    //    holePath.UnionWith(holePath);
                    //}
                    holePath.Add(holePosTemp);
                }
            }
        }
        return holePath;
    }
    protected HashSet<Vector2Int> CheckHole_DFS(Vector2Int startPos, HashSet<Vector2Int> floorPath, HashSet<Vector2Int> wallPath,int MaxHoleCount)
    {
        int holeCount=0;
        HashSet<Vector2Int> holePath = new HashSet<Vector2Int>();
        Stack<Vector2Int> holeStack = new Stack<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        bool flag = false;
        holeStack.Push(startPos);
        while (holeStack.Count > 0)
        {
            var holePos = holeStack.Peek();
            foreach (var direction in BasicDirection.directions)
            {
                var holePosTemp =holePos + direction;
                if (!floorPath.Contains<Vector2Int>(holePosTemp) && !wallPath.Contains<Vector2Int>(holePosTemp) && !visited.Contains<Vector2Int>(holePosTemp))
                {
                    holeCount++;
                    holePath.Add(holePosTemp);
                    holeStack.Push(holePosTemp);
                    visited.Add(holePosTemp);
                    flag = true;
                    break;
                }
            }
            if(!flag)
            {
                holeStack.Pop();
                flag=false;
            }
        }
        if (holeCount <= MaxHoleCount)
        {
            return holePath;//the hole is small and should be filled
        }
        else
        {
            return null;
        }
    }
    protected HashSet<Vector2Int> FloodFill_BFS(Vector2Int startPos, HashSet<Vector2Int> floorPath,HashSet<Vector2Int> visited)
    {

        HashSet<Vector2Int> wallPath = new HashSet<Vector2Int>();
        Queue<Vector2Int> wallQueue = new Queue<Vector2Int>();
        wallQueue.Enqueue(startPos);
        while (wallQueue.Count > 0)
        {
            var externalPos = wallQueue.Dequeue();
            foreach (var direction in BasicDirection.directions)
            {
                var externalPosTemp = externalPos + direction;
                if(externalPosTemp.x < surroundBox.xMin-surroundBox.padding || externalPosTemp.x > surroundBox.xMax+ surroundBox.padding || externalPosTemp.y < surroundBox.yMin- surroundBox.padding || externalPosTemp.y > surroundBox.yMax+ surroundBox.padding)
                {
                    continue;
                }
                // 关键修复1：优先检测是否与地板相邻
                if (floorPath.Contains(externalPosTemp))
                {
                    // 当前外部点（externalPos）与地板相邻，标记为墙
                    if (!wallPath.Contains(externalPos))
                    {
                        wallPath.Add(externalPos);
                    }
                }

                // 关键修复2：分离外部区域标记和访问逻辑
                if (!floorPath.Contains(externalPosTemp) && !visited.Contains(externalPosTemp))
                {
                    visited.Add(externalPosTemp); // 先标记再入队，避免重复处理
                    wallQueue.Enqueue(externalPosTemp);
                    surroundBox.AddToExternal(externalPosTemp);
                }
                //if (!floorPath.Contains<Vector2Int>(externalPosTemp) && !visited.Contains(externalPosTemp))
                //{
                //    wallQueue.Enqueue(externalPosTemp);
                //    visited.Add(externalPosTemp);

                //    surroundBox.AddToExternal(externalPosTemp);//标记外部区域
                //}
                //else if(floorPath.Contains(externalPosTemp))
                //{
                //    wallPath.Add(externalPos);
                //    visited.Add(externalPosTemp);
                //}
            }
        }
        return wallPath;
    }
    protected void FloodFill_BFS(Vector2Int startPos, HashSet<Vector2Int> floorPath)
    {

        HashSet<Vector2Int> wallPath = new HashSet<Vector2Int>();
        Queue<Vector2Int> wallQueue = new Queue<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        wallQueue.Enqueue(startPos);
        while (wallQueue.Count > 0)
        {
            var externalPos = wallQueue.Dequeue();
            foreach (var direction in BasicDirection.directions)
            {
                var externalPosTemp = externalPos + direction;
                if (externalPosTemp.x < surroundBox.xMin - surroundBox.padding || externalPosTemp.x > surroundBox.xMax + surroundBox.padding || externalPosTemp.y < surroundBox.yMin - surroundBox.padding || externalPosTemp.y > surroundBox.yMax + surroundBox.padding)
                {
                    continue;
                }
                // 关键修复2：分离外部区域标记和访问逻辑
                if (!floorPath.Contains(externalPosTemp) && !visited.Contains(externalPosTemp))
                {
                    visited.Add(externalPosTemp); // 先标记再入队，避免重复处理
                    wallQueue.Enqueue(externalPosTemp);
                    surroundBox.AddToExternal(externalPosTemp);
                }
            }
        }
    }

    protected HashSet<Vector2Int> NarrowFill(HashSet<Vector2Int> rawFloorPath)
    {
        HashSet<Vector2Int> pathToAdd = new HashSet<Vector2Int>();
        HashSet<Vector2Int> externalPath = surroundBox.GetExternalPath();
        foreach (var path in externalPath)
        {
            if(CheckEdge_NarrowFill(path, rawFloorPath))
            {
                pathToAdd.Add(path);
            }
        }
        pathToAdd.UnionWith(rawFloorPath);
        return pathToAdd;
    }
    protected bool CheckEdge_NarrowFill(Vector2Int targetPos, HashSet<Vector2Int> floorPath)
    {
        foreach (var direction in BasicDirection.directions)
        {
            var posTemp = targetPos + direction;
            var posTempBack = targetPos - direction;
            var posTempBackTwo = targetPos - direction * 2;
            if (floorPath.Contains(posTemp) && (floorPath.Contains(posTempBack) || floorPath.Contains(posTempBackTwo)))
            {
                return true;
            }
        }
        return false;
    }

    public override (HashSet<Vector2Int>, HashSet<Vector2Int>) GetDungeonPath()
    {
        return (null,null);
    }




    //    HashSet<Vector2Int> pathToAdd = new HashSet<Vector2Int>();
    //        foreach (var wallPath in rawWallPath)
    //        {
    //            Vector2Int rightUp = wallPath + BasicDirection.RightUp;
    //    Vector2Int leftUp = wallPath + BasicDirection.LeftUp;
    //    Vector2Int rightDown = wallPath + BasicDirection.RightDown;
    //    Vector2Int leftDown = wallPath + BasicDirection.LeftDown;
    //    Vector2Int up = wallPath + BasicDirection.Up;
    //    Vector2Int down = wallPath + BasicDirection.Down;
    //    Vector2Int right = wallPath + BasicDirection.Right;
    //    Vector2Int left = wallPath + BasicDirection.Left;
    //            if (rawWallPath.Contains(rightUp))
    //            {
    //                if (!floorPath.Contains(right))
    //                {
    //                    pathToAdd.Add(right);
    //                    Debug.Log($"AddPath:{wallPath},{right}");
    //                }
    //if (!floorPath.Contains(up))
    //{
    //    pathToAdd.Add(up);
    //    Debug.Log($"AddPath:{wallPath},{up}");
    //}
    //            }
    //            if (rawWallPath.Contains(leftUp))
    //{
    //    if (!floorPath.Contains(left))
    //    {
    //        pathToAdd.Add(left);
    //        Debug.Log($"AddPath:{wallPath},{left}");
    //    }
    //    if (!floorPath.Contains(up))
    //    {
    //        pathToAdd.Add(up);
    //        Debug.Log($"AddPath:{wallPath},{up}");
    //    }
    //}
    //if (rawWallPath.Contains(rightDown))
    //{
    //    if (!floorPath.Contains(right))
    //    {
    //        pathToAdd.Add(right);
    //        Debug.Log($"AddPath:{wallPath},{right}");
    //    }
    //    if (!floorPath.Contains(down))
    //    {
    //        pathToAdd.Add(down);
    //        Debug.Log($"AddPath:{wallPath},{down}");
    //    }
    //}
    //if (rawWallPath.Contains(leftDown))
    //{
    //    if (!floorPath.Contains(left))
    //    {
    //        pathToAdd.Add(left);
    //        Debug.Log($"AddPath:{wallPath},{left}");
    //    }
    //    if (!floorPath.Contains(down))
    //    {
    //        pathToAdd.Add(down);
    //        Debug.Log($"AddPath:{wallPath},{down}");
    //    }
    //}
    //        }
    //        pathToAdd.UnionWith(rawWallPath);
    //return pathToAdd;



    //Vector2Int target = rawWallPath.ElementAt(UnityEngine.Random.Range(0, rawWallPath.Count));
    //Vector2Int start = target;
    //bool cycleStart = false;
    //bool getNext = false;

    //HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

    //HashSet<Vector2Int> pathToAdd = new HashSet<Vector2Int>();

    //while (target != start ||!cycleStart)
    //{
    //    cycleStart = true;
    //    getNext = false;
    //    visited.Add(target);
    //    foreach (var direction in BasicDirection.directions)
    //    {
    //        var posTemp = target + direction;
    //        if (rawWallPath.Contains(posTemp)&&!visited.Contains(posTemp))
    //        {
    //            target = posTemp;
    //            getNext = true;
    //            break;
    //        }
    //    }

    //    if (!getNext)
    //    {
    //        foreach (var direction in BasicDirection.directions)
    //        {
    //            var posTemp = target + direction;
    //            if(!floorPath.Contains(posTemp) && !visited.Contains(posTemp))
    //            {
    //                foreach (var directionTemp in BasicDirection.directions)
    //                {
    //                    var posNextTemp = posTemp + directionTemp;
    //                    if (rawWallPath.Contains(posNextTemp) && !visited.Contains(posNextTemp))
    //                    {
    //                        pathToAdd.Add(posNextTemp);
    //                        target = posNextTemp;
    //                        getNext = true;
    //                        break;
    //                    }
    //                }
    //            }
    //        }
    //    }

    //}
}
