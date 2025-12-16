using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect:MonoBehaviour,IObject
{
    public float lifeTime=0.5f;
    public GameObject effectObject;
    public GameObject objectPrefab { get { return effectObject; } set { effectObject = value; } }
    public Color Color = Color.white;
    public Vector3 scale = Vector3.one;
    public void Reset()
    {
        
    }
}
