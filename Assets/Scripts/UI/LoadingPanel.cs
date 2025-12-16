using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingPanel : BasePanel
{
    public Slider slider;
    public TMP_Text tipText;
    private float sliderValue;
    public float minLoadingTime = 1f;
    private float loadingTimer;
    //public AsyncOperation operation;
    public void Start()
    {
        sliderValue = 0;
        slider.value = sliderValue;
        loadingTimer = 0f;
        ShowRandomTip();

        DungeonSourceManager.Instance.GotoNextLevel();
        //operation = SceneManager.LoadSceneAsync("Level");
        //operation.allowSceneActivation=false;
        //StartCoroutine(LoadNectLevel());
    }
    public void GoToNextLevel()
    {
        //operation.allowSceneActivation = true;

        //Player.PlayerInstance.gameObject.SetActive(true);
        DungeonSourceManager.Instance.OpenOrClosePanel("LoadingPanel", false);
    }
    //IEnumerator LoadNectLevel()
    //{
    //    DungeonSourceManager.Instance.GotoNextLevel();
    //    //operation = SceneManager.LoadSceneAsync("Level");
    //    //operation.allowSceneActivation = false;// 禁止自动跳转

    //    // 更新加载进度
    //    while (sliderValue <= 1f)
    //    {
    //        loadingTimer += Time.deltaTime;
    //        //sliderValue = Mathf.Min(Mathf.Clamp01(operation.progress / 0.9f), loadingTimer / minLoadingTime);
    //        sliderValue = loadingTimer / minLoadingTime;
    //        slider.value = sliderValue;
    //    }
    //    yield return null;
    //    GoToNextLevel();
    //}
    void ShowRandomTip()
    {
        string[] tips = {
            "地牢越深 宝藏越多...",
            "小心敌人的子弹",
            "不同的遗物搭配可以产生不同的效果",
            "强化自己!地牢越深越危险!"
        };
        tipText.text = tips[Random.Range(0, tips.Length)];
    }
    public void Update()
    {
        loadingTimer += Time.deltaTime;
        //sliderValue = Mathf.Min(Mathf.Clamp01(operation.progress / 0.9f), loadingTimer / minLoadingTime);
        sliderValue = loadingTimer / minLoadingTime;
        slider.value = sliderValue;
        if (sliderValue >= 1f)
        {
            GoToNextLevel();
        }
    }
}
