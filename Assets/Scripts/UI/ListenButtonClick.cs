using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ListenButtonClick : MonoBehaviour,IPointerClickHandler
{
    public UnityEvent leftClick;
    public UnityEvent rightClick;

    private void Start()
    {
        leftClick.AddListener(OnLeftClick);
        rightClick.AddListener(OnRightClick);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            leftClick.Invoke();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            rightClick.Invoke();
        }
    }
    protected virtual void OnLeftClick()
    {
       // Debug.Log("Left button clicked");
        // Add your left click logic here
    }
    protected virtual void OnRightClick()
    {
        Debug.Log("Right button clicked");
        // Add your right click logic here
    }
}
