using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    private Dictionary<GameObject, ObjectPool> pools = new Dictionary<GameObject, ObjectPool>();
    [SerializeField]
    private int poolSize = 50;

    public GameObject objectPool;
    public GameObject enemyPool;

    private static ObjectPoolManager instance;
    public static ObjectPoolManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<ObjectPoolManager>();
            }
            return instance;
        }
    }

    private void Awake()
    {
        objectPool = GameObject.Find("ObjectPool");
        enemyPool = GameObject.Find("EnemyPool");
    }
    public GameObject Get(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new ObjectPool(prefab, poolSize, objectPool.transform);
        }
        return pools[prefab].GetObject();
    }
    public GameObject Get(GameObject prefab, Vector2 position, Quaternion rotation)
    {
        if (!pools.ContainsKey(prefab))
        {
            if (prefab.GetComponent<Enemy>() != null)
            {
                pools[prefab] = new ObjectPool(prefab, poolSize, enemyPool.transform);
            }
            else
            {
                pools[prefab] = new ObjectPool(prefab, poolSize, objectPool.transform);
            }
        }
        return pools[prefab].GetObject(position, rotation);
    }
    public void Return(GameObject prefab, GameObject gameobject)
    {
        if (pools.ContainsKey(prefab))
        {
            pools[prefab].ReturnObject(gameobject);
        }
        else
        {
            Debug.LogWarning("ObjectPoolManager: No pool found for this prefab.");
        }
    }
}
