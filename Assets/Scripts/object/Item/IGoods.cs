using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGoods
{
    public int BasicPrice {  get; set; }
    public float PriceGrowRate { get; set; }
    public int Price {  get; set; }
    public abstract void UpdateInfo();
}
