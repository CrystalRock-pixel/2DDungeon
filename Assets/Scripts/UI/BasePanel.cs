using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePanel : MonoBehaviour
{
    public new string name = string.Empty;
    public bool isClose = false;
    public void OpenPanel(string name)
    {
        this.name=name;
        gameObject.SetActive(true);
    } 
    public void ClosePanel() 
    { 
        isClose = true;
        gameObject.SetActive(false);
        Destroy(gameObject);

        if(UIManager.Instance.activePanels.ContainsKey(name))
        {
            UIManager.Instance.activePanels.Remove(name);
        }
    }
}
