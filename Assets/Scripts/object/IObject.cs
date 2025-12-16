using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IObject
{
    public GameObject objectPrefab { get; set; }
    public abstract void Reset();
}
