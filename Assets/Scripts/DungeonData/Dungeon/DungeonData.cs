using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SRWDD = SimpleRandomWalkDungeonData;

[CreateAssetMenu(fileName = "RandomDungeonData_", menuName = "DungeonData/RandomStorey")]
public class DungeonData : ScriptableObject 
{
    [SerializeField]
    public int corridorStep = 10;//走廊长度
    [SerializeField]
    public Vector2Int corridorStepsRange = new Vector2Int(10, 10);
    [SerializeField]
    public int corridorCount = 5;//走廊数量
    [SerializeField]
    [Range(0.1f, 1)]
    public float corridorPrecent = 0.5f;

    public List<roomParameterKVPair> roomParameterList = new List<roomParameterKVPair>();

    [System.Serializable]
    public struct roomParameterKVPair
    {
        public SRWDD.roomKinds roomKind;
        public SRWDD roomParameter;
    }
    protected Dictionary<SRWDD.roomKinds, SRWDD> roomParameters;

    public enum storeyKind
    {
        Normal1,
        Normal2,
        Normal3,
        Normal4,
        Normal5,
        Normal6,
        Normal7,
        OneBoss,
    }
}
