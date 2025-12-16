using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gold : MonoBehaviour,IObject
{
    public int goldCount = 0;
    public float pursuitSpeed = 2f;
    public float gold {  get;  set; }
    public GameObject player;
    public GameObject goldPrefab;
    public GameObject objectPrefab { get { return goldPrefab; }set { goldPrefab = value; } }
    public float absorptionDistance = 5f;

    private bool inPursuiting=false;
    private void Start()
    {
        player=GameObject.FindWithTag("Player").gameObject;
        inPursuiting=false;
    }
    private void Update()
    {
        CheckDistance();
        Pursuit();
    }
    public void CheckDistance()
    {
        float distance = (player.transform.position - transform.position).magnitude;
        if (distance <= absorptionDistance)
        {
            inPursuiting = true;
        }
        if (distance <= 0.5f)
        {
            player.GetComponent<Player>().AddOrMinusGold(goldCount);
            ObjectPoolManager.Instance.Return(goldPrefab, this.gameObject);
        }
    }
    private void Pursuit()
    {
        if (inPursuiting)
        {
            Vector2 direction = player.transform.position  -  transform.position;
            Vector2 moveDistance = direction * pursuitSpeed * Time.deltaTime;
            transform.position = new Vector2(transform.position.x + moveDistance.x, transform.position.y + moveDistance.y);
        }
    }
    public void Reset()
    {
        
    }


}
