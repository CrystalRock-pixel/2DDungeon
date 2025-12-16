using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pot : MonoBehaviour,IObject
{
    public GameObject prefab;
    public GameObject objectPrefab { get { return prefab; } set { prefab = value; } }
    public float maxHp = 2f;
    public float hp = 0f;
    public Sprite maxHpState;
    public Sprite lowHpState;
    public AudioClip hitSound;
    public AudioClip breakSound;
    private AudioSource audioSource;
    private void Awake()
    {
        GetComponent<SpriteRenderer>().sprite=maxHpState;
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = hitSound;
        hp=maxHp;
    }
    public void SetHpPrecent(float precent)
    {
        hp = maxHp * precent;
        if (hp <= 0f)
        {
            ObjectPoolManager.Instance.Return(prefab, this.gameObject);
        }
        if (hp >= maxHp / 2)
        {
            GetComponent<SpriteRenderer>().sprite = maxHpState;
        }
        else if (hp < maxHp / 2)
        {
            GetComponent<SpriteRenderer>().sprite = lowHpState;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Enemy") || collision.CompareTag("Bullet") || collision.CompareTag("EnemyBullet"))
        {
            hp -= 1f;
            audioSource.Play();
            if (hp <= 0f)
            {
                audioSource.clip=breakSound;
                audioSource.Play();
                Invoke("Destory", 0.2f);
            }
            else if (hp <= maxHp / 2&&hp>0f)
            {
                GetComponent<SpriteRenderer>().sprite = lowHpState;
            }
        }
    }
    public void Destory()
    {
        ObjectPoolManager.Instance.Return(prefab, this.gameObject);
    }
    public void Reset()
    {
        GetComponent<SpriteRenderer>().sprite = maxHpState;
        hp = maxHp;
        audioSource.clip=hitSound;
    }
}
