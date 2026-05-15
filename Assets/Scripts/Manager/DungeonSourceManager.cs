using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DungeonSourceManager : MonoBehaviour
{
    //public static List<GameObject> enemuList = new List<GameObject>();
    public int level;
    public AbstractDungeonGenerator DungeonGenerator;
    public Player player;

    public float checkRadius;
    public int maxCheckAttempts;

    //public RelicManager relicManager;
    public GameObject enemyGroup;
    public GameObject objectGroup;
    public int maxEnemyCount;

    public int totalKillCount = 0;
    public float LoadingProgress { get; set; }

    public static bool isOpeningPanel = false;
    public static bool levelIsOver=false;

    public HashSet<Vector2Int> safePath = new HashSet<Vector2Int>();

    public static HashSet<Vector2Int> walkablePath=new HashSet<Vector2Int>();
    public static HashSet<Vector2Int> unwalkablePath=new HashSet<Vector2Int>();

    private static DungeonSourceManager instance;
    private Coroutine detailsCoroutine;
    public static DungeonSourceManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<DungeonSourceManager>();
            }
            return instance;
        }
        set { instance = value; }
    }
    private DungeonSourceManager() { }

    public List<roomParameterKVPair> storeyParameterList = new List<roomParameterKVPair>();

    [System.Serializable]
    public struct roomParameterKVPair
    {
        public DungeonData.storeyKind storeyKind;
        public DungeonData storeyParameter;
    }
    protected Dictionary<DungeonData.storeyKind, DungeonData> storeyParameters;
    public string levelTarget;

    // 寻路队列相关
    private struct PathRequest
    {
        public Enemy enemy;
        public int version;
    }
    private Queue<PathRequest> pathQueue = new Queue<PathRequest>();
    private int pathVersion = 0;
    [SerializeField] private int maxPathsPerFrame = 2;
    [SerializeField] private float repathDistanceThreshold = 2f;

    ////单例确保不同场景共用一个资源管理器
    //void Awake()
    //{
    //    if (Instance == null)
    //    {
    //        Instance = this;
    //        DontDestroyOnLoad(gameObject); // 跨场景持久化
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //    player = Player.PlayerInstance;
    //}
    public void Start()
    {
        //level = 0;
        player = Player.PlayerInstance;
        LoadingProgress = 0;
        levelIsOver = false;
        enemyGroup = GameObject.Find("EnemyPool");
        (walkablePath, unwalkablePath) = DungeonGenerator.GetDungeonPath();
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            //CreateNewLevel();
            //RelicManager.Instance.TriggerEvent(RelicEventType.OnNewFloorEnter, null);
/*            Player.PlayerInstance.gameObject.SetActive(false)*/;
            OpenOrClosePanel("LoadingPanel",false);
        }
        if (player.isDead)
        {
            //CreateNewLevel();
            //level = 1;
            //player.SetDieFalse();
            SceneManager.LoadScene(2);
        }
        if (levelIsOver&& Input.GetKeyDown(KeyCode.Space))
        {
            //CreateNewLevel();
            //RelicManager.Instance.TriggerEvent(RelicEventType.OnNewFloorEnter, null);
            OpenOrClosePanel("LoadingPanel", false);
        }
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            OpenOrClosePanel("PackagerPanel",true);
        }
    }
    public void GotoNextLevel()
    {
        CreateNewLevel();
        RelicManager.Instance.TriggerEvent(RelicEventType.OnNewFloorEnter, null);
    }
    public void OpenOrClosePanel(string panelName,bool stop)
    {
        if (!isOpeningPanel)
        {
            UIManager.Instance.OpenPanel(panelName);
            if (stop)
            {
                Time.timeScale = 0;
            }
            isOpeningPanel = true;
        }
        else if (isOpeningPanel)
        {
            UIManager.Instance.ClosePanel(panelName);
            Time.timeScale = 1;
            isOpeningPanel = false;
        }
    }
    public void CreateNewLevel()
    {
        DestroyAllObject();
        storeyParameters = storeyParameterList.ToDictionary(x => x.storeyKind, x => x.storeyParameter);
        DungeonData dungeonData;
        if (level % 5 == 0 && level != 0)
        {
            dungeonData = storeyParameters[DungeonData.storeyKind.OneBoss];
        }
        else if (level == 0 || level == 1)
        {
            dungeonData = storeyParameters[DungeonData.storeyKind.Normal1];
        }
        else
        {
            dungeonData = SelectRandomStoreyParametersFromDictionary(storeyParameters);
        }
        DungeonGenerator.DungeonGenerate(dungeonData);
        (walkablePath, unwalkablePath) = DungeonGenerator.GetDungeonPath();
        player.ResetPos(FindSafeSpawnPoint(new Vector2Int(0,0),safePath));
        ActiveEnemyAStarFinder();

        Player.PlayerInstance.SetInvincible(1f);
        level++;
        totalKillCount = 0;
        maxEnemyCount=GetActiveEnemyCount();
    }
    public void DestroyAllObject()
    {
        for (int i = 0; i < enemyGroup.transform.childCount; i++)
        {
            GameObject enemy = enemyGroup.transform.GetChild(i).gameObject;
            if (enemy != null&&enemy.activeSelf)
            {
                ObjectPoolManager.Instance.Return(enemy.GetComponent<Enemy>().prefab, enemy);
            }
        }
        for (int i = 0; i < objectGroup.transform.childCount; i++)
        {
            GameObject objectTemp = objectGroup.transform.GetChild(i).gameObject;
            if (objectTemp != null && objectTemp.activeSelf)
            {
                ObjectPoolManager.Instance.Return(objectTemp.GetComponent<IObject>().objectPrefab, objectTemp);
            }
        }
    }
    public void ActiveEnemyAStarFinder()
    {
        for (int i = 0; i < enemyGroup.transform.childCount; i++)
        {
            GameObject enemy = enemyGroup.transform.GetChild(i).gameObject;
            if (enemy != null && enemy.activeSelf)
            {
                enemy.GetComponent<Enemy>().pathfinder= new AStarPathFinder(walkablePath,unwalkablePath);
            }
        }
    }
    public int GetActiveEnemyCount()
    {
        int activeEnemyCount = 0;
        for (int i = 0; i < enemyGroup.transform.childCount; i++)
        {
            GameObject enemy = enemyGroup.transform.GetChild(i).gameObject;
            if (enemy.activeSelf)
            {
                activeEnemyCount++;
            }
        }
        return activeEnemyCount;
    }

    public void StartCoroutine(Coroutine routine)
    {
        StartCoroutine(routine);
    }
    public virtual IEnumerator ShowEffect(GameObject effectPrefab, Vector2 position,Quaternion rotation)
    {
        GameObject effect = ObjectPoolManager.Instance.Get(effectPrefab, position, rotation);
        effect.GetComponent<SpriteRenderer>().color=effectPrefab.GetComponent<Effect>().Color;
        effect.transform.localScale=effect.GetComponent<Effect>().scale;
        float lifeTime=effectPrefab.GetComponent<Effect>().lifeTime;
        yield return new WaitForSeconds(lifeTime);
        ObjectPoolManager.Instance.Return(effectPrefab, effect);
    }
    public void StartCoroutinePlayerDetailsText(string text)
    {
        if (detailsCoroutine == null)
        {
            detailsCoroutine = StartCoroutine(player.SetDetailsText(text));
        }
        else if (detailsCoroutine != null)
        {
            StopCoroutine(detailsCoroutine);
            detailsCoroutine= StartCoroutine(player.SetDetailsText(text));
        }
    }

    public (HashSet<Vector2Int>,HashSet<Vector2Int>) GetDungeonPath()
    {
        return (walkablePath, unwalkablePath);
    }
    //public static void AddEnemy(GameObject enemy)
    //{
    //    if (enemy != null)
    //    {
    //        enemuList.Add(enemy);
    //    }
    //}

    public IEnumerator SetISOpeningPanel(bool _isOpeningPanel)
    {
        yield return new WaitForSeconds(0.5f);
        DungeonSourceManager.isOpeningPanel = _isOpeningPanel;
    }

    public Vector2 FindSafeSpawnPoint(Vector2Int CreatePos,HashSet<Vector2Int> safePath)
    {
        Vector2Int origin = CreatePos; // 默认生成点（根据需求修改）
        Collider2D hit = Physics2D.OverlapCircle(new Vector2(origin.x + 0.5f, origin.y + 0.5f), checkRadius, LayerMask.GetMask("BulletTarget"));
        if (hit == null && safePath.Contains(origin))
        {
            return new Vector2(origin.x + 0.5f, origin.y + 0.5f);
        }
        //else
        //{
        //    Debug.Log(new Vector2(origin.x + 0.5f, origin.y + 0.5f) + " "+checkRadius+hit.transform.gameObject.name+" "+hit.transform.position);
        //}
        //for (int i = 0; i < maxCheckAttempts; i++)
        //{
        //    // 检测当前位置是否被障碍物占据
        //    Collider2D hit = Physics2D.OverlapCircle(origin, checkRadius, LayerMask.GetMask("BulletTarget"));
        //    if (hit==null)
        //    {
        //        return new Vector2(origin.x + 0.5f, origin.y + 0.5f);
        //    }
        //    // 随机偏移方向（可调整偏移范围）
        //    Vector2 randomDir = UnityEngine.Random.insideUnitCircle.normalized * 2.0f;
        //    origin += new Vector2(randomDir.x, randomDir.y);
        //}
        foreach (var direction in BasicDirection.allDirections)
        {
            // 随机偏移方向（可调整偏移范围）
            Vector2Int randomDir =origin+direction;
            hit = Physics2D.OverlapCircle(new Vector2(randomDir.x + 0.5f, randomDir.y + 0.5f), checkRadius, LayerMask.GetMask("BulletTarget"));
            if (hit == null&&safePath.Contains(randomDir))
            {
                return new Vector2(randomDir.x + 0.5f, randomDir.y + 0.5f);
            }
        }
            //8方向查找失败，遍历5*5区间
        foreach (var direction in BasicDirection.allDirections)
        {
            Vector2Int randomDir =origin+direction;
            foreach(var direction2 in BasicDirection.allDirections)
            {
                Vector2Int randomDirTemp=randomDir+direction2;
                hit = Physics2D.OverlapCircle(new Vector2(randomDirTemp.x + 0.5f, randomDirTemp.y + 0.5f), checkRadius, LayerMask.GetMask("BulletTarget"));
                if (hit == null && safePath.Contains(randomDirTemp))
                {
                    return new Vector2(randomDirTemp.x + 0.5f, randomDirTemp.y + 0.5f);
                }
            }
        }
        Debug.LogWarning(origin+"未找到安全生成点，返回空！");
        return default(Vector2);
    }
    public void AddKillCount()
    {
        totalKillCount++;
    }
    //选择随机地牢层形式
    protected DungeonData SelectRandomStoreyParametersFromDictionary(Dictionary<DungeonData.storeyKind, DungeonData> storeyParameters)
    {
        var Keys = storeyParameters.Keys.ToList();
        var randomKey = Keys[UnityEngine.Random.Range(0, Keys.Count)];
        return storeyParameters[randomKey];
    }
    public void SetSafePath(HashSet<Vector2Int> path)
    {
        safePath = path;
    }

    public string GetLevelTarget()
    {
        if (totalKillCount >= (int)(maxEnemyCount * 0.8)&&maxEnemyCount>=2)
        {
            levelTarget = "目标达成，按space前往下一层";
            levelIsOver = true;
        }
        //else if (maxEnemyCount < 2 && totalKillCount == maxEnemyCount)
        //{
        //    levelTarget = "目标达成，按space前往下一层";
        //    levelIsOver = true;
        //}
        else
        {
            levelTarget = "层数:" + level + " 击杀敌人:" + totalKillCount + "/" + (int)(maxEnemyCount * 0.8);
        }
        return levelTarget;
    }
}

    public void RequestPath(Enemy enemy)
    {
        Vector2Int playerPos = new Vector2Int(
            Mathf.RoundToInt(player.transform.position.x),
            Mathf.RoundToInt(player.transform.position.y));

        if (enemy.targetPath.Count > 0
         && enemy.currentPathIndex < enemy.targetPath.Count
         && (playerPos - enemy.lastKnownPlayerPos).sqrMagnitude
            < repathDistanceThreshold * repathDistanceThreshold)
            return;

        if (enemy.pathRequestVersion == pathVersion) return;
        enemy.pathRequestVersion = pathVersion;

        pathQueue.Enqueue(new PathRequest { enemy = enemy, version = pathVersion });
    }

    private void LateUpdate()
    {
        int processed = 0;
        while (pathQueue.Count > 0 && processed < maxPathsPerFrame)
        {
            PathRequest req = pathQueue.Dequeue();

            if (req.enemy == null || req.enemy.pathRequestVersion != req.version)
                continue;

            Vector2Int start = new Vector2Int(
                Mathf.RoundToInt(req.enemy.transform.position.x),
                Mathf.RoundToInt(req.enemy.transform.position.y));
            Vector2Int target = new Vector2Int(
                Mathf.RoundToInt(player.transform.position.x),
                Mathf.RoundToInt(player.transform.position.y));

            req.enemy.targetPath = req.enemy.pathfinder.FindPath(start, target);
            req.enemy.currentPathIndex = 0;
            req.enemy.lastKnownPlayerPos = target;

            processed++;
        }
        pathVersion++;
    }
}