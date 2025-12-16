using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class UICmd
{
    [MenuItem("Cmd/UICmd/OpenPackager")]
    public static void OpenPackager()
    {
        UIManager.Instance.OpenPanel("PackagerPanel");
    }
    [MenuItem("Cmd/UICmd/ClosePackager")]
    public static void ClosePackager()
    {
        UIManager.Instance.ClosePanel("PackagerPanel");
    }
    [MenuItem("Cmd/UICmd/OpenLoading")]
    public static void OpenLoading()
    {
        UIManager.Instance.OpenPanel("LoadingPanel");
    }
    [MenuItem("Cmd/UICmd/CloseLoading")]
    public static void CloseLoading()
    {
        UIManager.Instance.ClosePanel("LoadingPanel");
    }
}
