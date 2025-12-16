using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneralObject : MonoBehaviour,IObject
{
    public GameObject objectprefab;
    public GameObject objectPrefab
    {
        get { return objectprefab; }
        set {  objectprefab = value; }
    }
    public void Reset()
    {
        
    }
}
