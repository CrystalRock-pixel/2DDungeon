using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DiedPanel : MonoBehaviour
{
    public TMP_Text titleText;
    private void Start()
    {
        ShowRandomTip();
    }
    void ShowRandomTip()
    {
        string[] tips = {
            "哎呀  再接再厉",
            "你就这点实力吗",
            "菜  就多练",
            "你还没解开地牢的谜团呢",
            "点一下重新开始吧",
            "看清敌人的子弹",
            "尝试不同的遗物搭配",
            "武器很重要  遗物同样重要",
            "再试一次吧",
        };
        titleText.text = tips[Random.Range(0, tips.Length)];
    }
}
