using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private Queue<GameObject> pool;
    private GameObject prefab;
    private Transform parent;
    private int poolSize;

    public ObjectPool(GameObject prefab, int poolSize, Transform parent)
    {
        this.prefab = prefab;
        this.poolSize = poolSize;
        this.parent = parent;
        pool = new Queue<GameObject>();
    }
    public GameObject CreateNewObject()
    {
        GameObject newObject = GameObject.Instantiate(prefab, parent);
        if (newObject.GetComponent<Bullet>() != null)
        {
            newObject.GetComponent<Bullet>().bulletPrefab = prefab;
        }
        else if (newObject.GetComponent<Gold>() != null)
        {
            newObject.GetComponent<Gold>().goldPrefab = prefab;
        }
        else if (newObject.GetComponent<Enemy>() != null)
        {
            newObject.GetComponent<Enemy>().prefab = prefab;
        }
        newObject.SetActive(false);
        pool.Enqueue(newObject);
        return newObject;
    }
    public GameObject CreateNewObject(Vector2 position,Quaternion rotation)
    {
        GameObject newObject = GameObject.Instantiate(prefab,position,rotation, parent);
        if (newObject.GetComponent<IObject>() != null)
        {
            newObject.GetComponent<IObject>().objectPrefab = prefab;
        }
        newObject.SetActive(false);
        pool.Enqueue(newObject);
        return newObject;
    }
    public void ResetObject(GameObject obj)
    {
        obj.transform.position = Vector3.zero;
        obj.transform.rotation = Quaternion.identity;
        if (obj.GetComponent<IObject>() != null)
        {
            obj.GetComponent<IObject>().Reset();
        }
    }
    public GameObject GetObject()
    {
        if(pool.Count == 0)
        {
            GameObject newObject= CreateNewObject();
        }
        GameObject instance = pool.Dequeue();
        instance.SetActive(true);
        return instance;
    }
    public GameObject GetObject(Vector2 position,Quaternion rotation)
    {
        if (pool.Count == 0)
        {
            GameObject newObject = CreateNewObject(position,rotation);
        }
        GameObject instance = pool.Dequeue();
        instance.SetActive(true);
        instance.transform.position = position;
        instance.transform.rotation = rotation;
        return instance;
    }
    public void ReturnObject(GameObject obj)
    {
        if (pool.Count >= poolSize)
        {
            GameObject.Destroy(obj);
            return;
        }
        ResetObject(obj);
        pool.Enqueue(obj);
        obj.SetActive(false);
    }
}
