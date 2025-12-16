using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public GameObject player;
    private static Camera moveCamera;
    public static Camera CameraInstance
    {
        get
        {
            if(moveCamera == null)
            {
                moveCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
            }
            return moveCamera;
        }
    }
    private void Start()
    {
        player = Player.PlayerInstance.gameObject;
    }
    private void Update()
    {
        this.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10);
    }
}
