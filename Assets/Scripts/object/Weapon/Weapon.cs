using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Weapon : MonoBehaviour,IGoods,IObject
{
    public string weaponName;
    public string weaponDetails = "";
    public float shotCD = 0.5f;
    //private float shotTimer = 0f;

    public int magazineSize = 5;
    [HideInInspector]
    public int currentAmmo = 5;
    public int maxAmmo = 20;
    [HideInInspector]
    public int currentMaxAmmo = 20;
    //public bool InfiniteAmmo = false;

    public int shotBulletCount = 1;
    public List<float> bulletAngleOffset = new List<float>() { 0f };

    public int basicPrice = 0;
    public int BasicPrice { get { return basicPrice; } set { basicPrice = value; } }
    public float priceGrowRate = 0;
    public float PriceGrowRate { get { return priceGrowRate; } set { priceGrowRate = value; } }

    private int price = 0;
    public int Price { get { return price; } set {price = value; } }

    [HideInInspector]
    public bool isReloading = false;
    [HideInInspector]
    public bool inShotCD = false;

    public float reloadCD = 2f;
    private float reloadTimer = 0f;

    public GameObject bulletPrefab;
    public GameObject weaponPrefab;
    public GameObject objectPrefab { get { return weaponPrefab; }set { weaponPrefab = value; } }

    public AudioSource audioSource;
    public AudioClip shotSound;
    private float originalZRotation;

    public int killEnemyCount = 0;
    public int indexInPlayerBag = 0;


    //[HideInInspector]
    //public bool isPicked = false;

    protected GameObject player;
    protected Player playerScript;

    protected PickUpHandler pickUpHandler;
    protected float pickUpDistance = 3f;
    protected string pickUpDetails = "按E拾取武器";
    //private Action<Collider2D> checkPlayer;
    protected Action<Vector2> UpdateAction;
    public Weapon(string _name, GameObject _bulletPrefab)
    {
        this.weaponName = _name;
        this.bulletPrefab = _bulletPrefab;
    }
    public virtual void Awake()
    {
        currentAmmo = magazineSize;
        currentMaxAmmo = maxAmmo;
        if (shotBulletCount == 0)
        {
            shotBulletCount = 1;
        }
        if (bulletAngleOffset.Count == 0)
        {
            bulletAngleOffset.Add(0f);
        }
        //shotTimer = 0f;
        reloadTimer = 0f;
        inShotCD = false;
        isReloading = false;
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = shotSound;
        originalZRotation = transform.rotation.eulerAngles.z;
        killEnemyCount = 0;
        indexInPlayerBag = 0;
        //checkPlayer=OnTriggerEnter2D;
        //checkPlayer += OnTriggerExit2D;
        pickUpDistance = 3f;
        pickUpDetails += weaponName + "\n" + weaponDetails + "\n";

        pickUpHandler = new PickUpHandler(pickUpDistance, transform.position, IsPickedByPlayer,pickUpDetails);

        playerScript = Player.PlayerInstance;
        player =Player.PlayerInstance.gameObject;

        UpdateAction += pickUpHandler.Update;
    }
    public virtual void Update()
    {
        Timer();
        if (UpdateAction != null)
        {
            UpdateAction(player.transform.position);
        }
    }

    public virtual void Timer()
    {

        if (isReloading)
        {
            if (reloadTimer >= reloadCD)// && currentMaxAmmo >= magazineSize - currentMaxAmmo)
            {
                if (currentMaxAmmo >= magazineSize-currentAmmo)
                {
                    currentMaxAmmo -= magazineSize - currentAmmo;
                    currentAmmo = magazineSize;
                }
                else if (currentMaxAmmo < magazineSize-currentAmmo)
                {
                    currentAmmo += currentMaxAmmo;
                    currentMaxAmmo =0;
                }
                isReloading = false;
                reloadTimer = 0f;
            }
            else
            {
                reloadTimer += Time.deltaTime;
            }
        }
    }

    public virtual (bool,List<GameObject>) Shot(Vector2 _position, Vector2 _direction)
    {
        if (currentAmmo > 0 && !isReloading && currentMaxAmmo >= 0 && !inShotCD)
        {
            //GameObject bullet = Instantiate(bulletPrefab, _position, bulletPrefab.transform.rotation);
            List<GameObject> bulletList = new List<GameObject>();
            for (int i = 0; i < shotBulletCount; i++)
            {
                Quaternion rotation=Quaternion.Euler(new Vector3(0,0,0));
                if (i <= bulletAngleOffset.Count)
                {
                    rotation = Quaternion.Euler(new Vector3(0, 0, bulletAngleOffset[i]));
                }
                Vector2 direction=rotation*_direction;
                GameObject bullet = ObjectPoolManager.Instance.Get(bulletPrefab, _position, bulletPrefab.transform.rotation);
                bulletList.Add(bullet);
                bullet.GetComponent<Bullet>().ShotThis(this, _position, direction);
            }
            currentAmmo -= 1;
            PlayShotSound();
            StartCoroutine(ShotCDTimer());

            return (true,bulletList);
        }
        if (currentAmmo <= 0 && currentMaxAmmo > 0)
        {
            isReloading = true;
        }
        return (false,null);
        //if (shotTimer < shotCD)
        //{
        //    inShotCD = true;
        //}
    }
    public virtual void EnemyShot(Vector2 _position, Vector2 _direction, GameObject _bulletPrefab)
    {
        //GameObject bullet = Instantiate(_bulletPrefab, _position, Quaternion.identity);
        GameObject bullet = ObjectPoolManager.Instance.Get(_bulletPrefab, _position, Quaternion.identity);
        bullet.GetComponent<Bullet>().ShotThis(this, _position, _direction);

        PlayShotSound();
    }
    public virtual float GetReloadPrecent()
    {
        return reloadTimer / reloadCD;
    }
    public virtual void SetReload()
    {
        isReloading = true;
    }

    public virtual void FollowTarget(Vector2 position)
    {
        Transform user = transform.parent;
        Vector2 userPos = new Vector2(user.position.x, user.position.y);
        //Vector2 direction = position - userPos;
        //float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        //transform.Rotate(rotation.eulerAngles);
        // 计算方向向量
        Vector2 direction = position - userPos;

        // 计算角度（以原始旋转为基准）
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 应用旋转（保留原始旋转）
        Quaternion baseRotation = Quaternion.Euler(0, 0, originalZRotation); // 原始Z轴旋转
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = targetRotation * baseRotation;
    }
    public void PlayShotSound()
    {
        if (audioSource != null && shotSound != null)
        {
            audioSource.Play();
        }
    }
    public Vector2 GetMaxAmmo()
    {
        return new Vector2(currentMaxAmmo, maxAmmo);
    }
    public Vector2 GetCurrentAmmo()
    {
        return new Vector2(currentAmmo, magazineSize);
    }
    protected IEnumerator ShotCDTimer()
    {
        inShotCD = true;
        yield return new WaitForSeconds(shotCD);
        inShotCD = false;
    }

    public  void UpdateInfo()
    {
        pickUpDetails += "价格:" + Price;
        UpdateAction-=pickUpHandler.Update;
        pickUpHandler = new PickUpHandler(pickUpDistance, transform.position, IsPickedByPlayer, pickUpDetails);
        UpdateAction += pickUpHandler.Update;
        pickUpHandler.SetBuyMoney(Price);
    }
    public void AddKillEnemyCount()
    {
        killEnemyCount += 1;
    }
    private void IsPickedByPlayer()
    {
        //if (playerInRange && !isPicked)
        //{
        //    if (Input.GetKeyDown(KeyCode.E))
        //    {
                //isPicked = true;
                //weaponCollider.enabled = false;
                playerScript.PickWeapon(this.gameObject);
        //    }
        //}
        UpdateAction -= pickUpHandler.Update;
    }
    public void InitWeapon(int _index)
    {
        indexInPlayerBag=_index;
        UpdateAction-=pickUpHandler.Update;
    }

    public void Reset()
    {
        
    }
}
