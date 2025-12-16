using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    public static UIManager instance;
    public Transform uiRoot;

    public Dictionary<string, string> UIPath;

    //UI预设体缓存
    public Dictionary<string, GameObject> prefabPanels;

    //已打开的面板
    public Dictionary<string, BasePanel> activePanels;
    public static UIManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new UIManager();
            }
            return instance;
        }
    }
    private Transform UIRoot
    {
        get
        {
            if (uiRoot == null)
            {
                uiRoot=GameObject.Find("Canvas").transform;
            }
            return uiRoot;
        }
    }
    private UIManager()
    {
        InitiateUIPath();
    }
    private void InitiateUIPath()
    {
        prefabPanels=new Dictionary<string, GameObject>();
        activePanels = new Dictionary<string,BasePanel>();
        UIPath = new Dictionary<string, string>()
        {
            { "PackagerPanel", "PackagerPanel" },
            {"LoadingPanel","LoadingPanel" }
        };
    }

    public BasePanel OpenPanel(string name)
    {
        BasePanel panel = null;
        if (activePanels.TryGetValue(name,out panel))
        {
            Debug.Log("界面已经打开: " + name);
            return null;
        }
        string path = "";
        if(!UIPath.TryGetValue(name, out path))
        {
            Debug.LogError("界面名称错误或没配置路径: " + name);
            return null;
        }

        GameObject panelPrefab=null;
        if(!prefabPanels.TryGetValue(name, out panelPrefab))
        {
            path = "UIPrefabs/" + path;
            panelPrefab = Resources.Load<GameObject>(path);
            prefabPanels.Add(name, panelPrefab);
        }
        GameObject instance = GameObject.Instantiate(panelPrefab, UIRoot,false);
        panel = instance.GetComponent<BasePanel>();
        panel.OpenPanel(name);
        activePanels.Add(name, panel);
        return panel;
    }
    public void ClosePanel(string name)
    {
        BasePanel panel = null;
        if (!activePanels.TryGetValue(name, out panel))
        {
            Debug.Log("界面没有打开: " + name);
            return;
        }
        panel.ClosePanel();
    }
    public  static class UIConst
    {
        public static string packagerPanel = "PackagerPanel";
        public static string loadingPanel = "LoadingPanel";
    }
}
