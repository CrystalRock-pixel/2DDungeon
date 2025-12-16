using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.UIElements;

public class PursitBomb : VegatableMonster
{
    public PursitBomb(float _HP, float _speed, float attackRange, float _attackCD) : base(_HP, _speed, attackRange, _attackCD)
    {
    }
    public float bombTime = 3f;
    public float Timer;
    public float bombRange = 3f;
    public float bombDamage = 1f;
    public GameObject effectPrefab;
    public AudioClip bombSound;
    private Color oriColor;
    public Color bombColor;
    private bool isBomb;
    public override void Awake()
    {
        base.Awake();
        oriColor=GetComponent<SpriteRenderer>().color;
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = bombSound;
        isBomb = false;
    }

    public override void Reset()
    {
        base.Reset();
        Timer = 0;
        GetComponent<SpriteRenderer>().color = oriColor;
        isBomb=false;
    }

    public override void Update()
    {
        base.Update();
    }

    protected override void Attack()
    {
        if (rb.velocity.magnitude >= 0.1f)
        {
            rb.velocity -= 0.3f * new Vector2(rb.velocity.x, rb.velocity.y);
        }
        else
        {
            rb.velocity=Vector2.zero;
        }
        if (Timer < bombTime)
        {
            GetComponent<SpriteRenderer>().color = bombColor;
            Timer += Time.deltaTime;
        }
        else
        {
            if ((targetPos - pos).magnitude <= bombRange&&!isBomb)
            {
                isBomb = true;
                Player.PlayerInstance.Hit(bombDamage);
                DungeonSourceManager.Instance.StartCoroutine(DungeonSourceManager.Instance.ShowEffect(effectPrefab, new Vector2(transform.position.x,transform.position.y-0.5f), transform.rotation));
                audioSource.Play();
                Invoke("Destory", 1.25f);
            }
        }
    }
    private void Destory()
    {
        ObjectPoolManager.Instance.Return(prefab, this.gameObject);
    }
    protected override void Die()
    {
        base.Die();
    }

    protected override void Pursuit()
    {
        Timer = 0;
        GetComponent<SpriteRenderer>().color=oriColor;
        base.Pursuit();
    }

    protected override void Stop()
    {
        GetComponent<SpriteRenderer>().color = oriColor;
        base.Stop();
    }

    protected override void Think()
    {
        base.Think();
    }
    private void OnDrawGizmos()
    {
        DrawCirCle(gameObject.transform.position, bombRange);
    }
    private void DrawCirCle(Vector2 center, float Radius, int VertexCount = 50)
    {
        float deltaTheta = (2f * Mathf.PI) / VertexCount;
        float theta = 0f;
        Vector3 oldPos = center;
        for (int i = 0; i < VertexCount + 1; i++)
        {
            Vector3 pos = new Vector3(Radius * Mathf.Cos(theta), Radius * Mathf.Sin(theta), 0f);
            Gizmos.DrawLine(oldPos, (Vector3)center + pos);
            Gizmos.color = Color.red;
            oldPos = transform.position + pos;

            theta += deltaTheta;
        }
    }
}
