using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Heap<T> where T : IHeapItem<T>
{
    private T[] items;
    //private int currentItemCount;
    private HashSet<T> itemSet;

    public bool Contains(T item) => itemSet.Contains(item);/// ////////////////////////
    public int Count
    {
        get { return itemSet.Count; }
    }
    public Heap(int maxSize)
    {
        items = new T[maxSize];
      //  currentItemCount = 0;
        itemSet = new HashSet<T>();
    }

    // 检查元素是否存在（O(1)复杂度）
    //public bool Contains(T item)
    //{
    //    // 通过HeapIndex验证有效性
    //    return item != null &&
    //           item.HeapIndex >= 0 &&
    //           item.HeapIndex < currentItemCount &&
    //           Equals(items[item.HeapIndex], item);
    //}
    public void Add(T item)
    {
        if (itemSet.Count >= items.Length)
        {
            Debug.LogError("Heap is full!");
            return;
        }

        item.HeapIndex = itemSet.Count;
        items[itemSet.Count] = item;
        SortUp(item);
        itemSet.Add(item);////////////
        // currentItemCount++;
    }

    // 更新元素位置（当优先级改变时调用）
    public void UpdateItem(T item)
    {
        // 根据新代价决定上浮或下沉
        if (item.HeapIndex == 0 || item.CompareTo(items[(item.HeapIndex - 1) / 2]) > 0)
        {
            SortUp(item);
        }
        else
        {
            SortDown(item);
        }
    }
    public T RemoveFirst()
    {
        if (itemSet.Count == 0)
        {
            Debug.LogWarning("Heap is empty!");
            return default;
        }
        try
        {
            T firstItem = items[0];
            itemSet.Remove(firstItem);//////
            firstItem.HeapIndex = -1;
            //   currentItemCount--;
            if (itemSet.Count > 0)
            {
                T lastItem = items[itemSet.Count]; // 正确索引应为 itemSet.Count（移除前）
                items[0] = lastItem;
                items[0].HeapIndex = 0;
                SortDown(items[0]);
            }
            else
            {
                items[0] = default;
            }
            return firstItem;
        }
        catch (IndexOutOfRangeException)
        {
            Debug.Log("数组超界 " + itemSet.Count + " 数组长度 " + items.Length);
            return default;
        }
    }

    void SortUp(T item)
    {
        int parentIndex = (item.HeapIndex - 1) / 2;
        while (true)
        {
            T parentItem = items[parentIndex];
            if (item.CompareTo(parentItem) > 0)
            {
                Swap(item, parentItem);
                parentIndex = (item.HeapIndex - 1) / 2;
            }
            else
            {
                break;
            }
        }
    }

    void SortDown(T item)
    {
        while (true)
        {
            int childIndexLeft = item.HeapIndex * 2 + 1;
            int childIndexRight = item.HeapIndex * 2 + 2;
            int swapIndex = 0;

            if (childIndexLeft < itemSet.Count)////
            {
                swapIndex = childIndexLeft;
                if (childIndexRight < itemSet.Count &&/////
                    items[childIndexLeft].CompareTo(items[childIndexRight]) < 0)
                {
                    swapIndex = childIndexRight;
                }
                if (item.CompareTo(items[swapIndex]) < 0)
                {
                    Swap(item, items[swapIndex]);
                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }
        }
    }

    void Swap(T itemA, T itemB)
    {
        items[itemA.HeapIndex] = itemB;
        items[itemB.HeapIndex] = itemA;
        (itemA.HeapIndex, itemB.HeapIndex) = (itemB.HeapIndex, itemA.HeapIndex);
    }
}
public interface IHeapItem<T> : IComparable<T>
{
    public int HeapIndex { get; set; }  

}
public class AStarNode : IHeapItem<AStarNode>
{
    public Vector2Int position;
    public AStarNode parent;
    public bool walkable;
    public int hCost;//估计代价
    public int gCost;//实际代价
    public int fCost { get => hCost + gCost; }
    public int HeapIndex { get; set; }    
    public int CompareTo(AStarNode other)
    {
        int compare=fCost.CompareTo(other.fCost);
        if (compare == 0)
        {
            compare=hCost.CompareTo(other.hCost);
        }
        return -compare;
    }
}
