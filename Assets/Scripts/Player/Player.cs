using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    [SerializeField]
    public float velocity = 2f;
    [SerializeField]
    public float HP = 1000f;
    private float maxHP = 1000f;

    public int goldCount = 0;
    public float invincibleTimeInjured = 0.5f;

    public Vector2 position = new Vector2(0.5f, 0.5f);

    Rigidbody2D rb;
    AudioSource audioSource;

    [SerializeField]
    public List<GameObject> weaponsBag = new List<GameObject>();
    public List<GameObject> weaponsInstanceBag = new List<GameObject>();
    [SerializeField]
    public List<GameObject> relicsBag = new List<GameObject>();
    //[SerializeField]
    //public GameObject initialWeaponPrefab;
    [SerializeField]
    private Vector3 initRelicPos = new Vector3(-17, 10, 0);
    [SerializeField]
    private float relicSteps = 2f;

    public GameObject relicIcon;

    public GameObject currentWeapon;
    public Weapon weaponScript;

    public GameObject weaponBag;
    public GameObject relicBag;

    private Canvas sliderCanvas;
    private Slider reloadSlider;
    private Slider HPSlider;
    private Slider maxAmmoSlider;
    private Slider currentAmmoSlider;
    private TMP_Text HPText;
    private TMP_Text maxAmmoText;
    private TMP_Text currentAmmoText;
    private TMP_Text detailsText;
    private TMP_Text goldCountText;
    private GameObject relicIconGroup;
    private TMP_Text levelTargetText;

    private float currentAmmo;
    private float maxAmmo;
    private float currentMaxAmmo;
    private float magazineSize;

    public bool isDead = false;
    public bool isInvincible { get; set; }

    public RelicManager relicManager;

    private Coroutine invincibleRefeshCoroutine;
    private static Player player;
    public static Player PlayerInstance
    {
        get
        {
            if (player == null)
            {
                player = FindObjectOfType<Player>();
            }
            return player;
        }
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sliderCanvas = this.transform.GetChild(0).GetComponent<Canvas>();
        weaponBag = this.transform.GetChild(1).gameObject;
        relicBag = this.transform.GetChild(2).gameObject;
        audioSource = this.transform.GetChild(3).gameObject.GetComponent<AudioSource>();

        reloadSlider = sliderCanvas.transform.GetChild(0).GetComponent<Slider>();
        HPSlider = sliderCanvas.transform.GetChild(1).GetComponent<Slider>();
        maxAmmoSlider = sliderCanvas.transform.GetChild(2).GetComponent<Slider>();
        currentAmmoSlider = sliderCanvas.transform.GetChild(3).GetComponent<Slider>();
        detailsText = sliderCanvas.transform.GetChild(4).GetComponent<TMP_Text>();
        goldCountText = sliderCanvas.transform.GetChild(5).GetComponent<TMP_Text>();
        relicIconGroup = sliderCanvas.transform.GetChild(6).gameObject;
        levelTargetText = sliderCanvas.transform.GetChild(7).GetComponent<TMP_Text>();
        detailsText.alpha = 0f;

        HPText = HPSlider.transform.GetChild(3).GetComponent<TMP_Text>();
        maxAmmoText = maxAmmoSlider.transform.GetChild(3).GetComponent<TMP_Text>();
        currentAmmoText = currentAmmoSlider.transform.GetChild(3).GetComponent<TMP_Text>();

        position = new Vector2(transform.position.x, transform.position.y);
    }

    private void Start()
    {
        InitWeapon();
        currentWeapon = weaponBag.transform.GetChild(0).gameObject;
        currentWeapon.SetActive(true);
        HP = maxHP;

        weaponScript = currentWeapon.GetComponent<Weapon>();
        //weaponScript.isPicked = true;

        //注册初始遗物
        if (relicsBag.Count > 0)
        {
            relicManager.AddRelic(relicsBag[0].GetComponent<Relic>());
            GameObject initRelic = Instantiate(relicsBag[0], transform.position, Quaternion.identity);
            initRelic.transform.parent = relicBag.transform;
            initRelic.transform.localPosition = initRelicPos;
        }

        UpdatePlayerState();
    }
    private void Update()
    {
        position = new Vector2(transform.position.x, transform.position.y);
        if (!DungeonSourceManager.isOpeningPanel)
        {

            RefreshSlider();
            WeaponFollowMouse();
            UpdatePlayerState();

            if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
            {
                float horizontal = Input.GetAxis("Horizontal");
                float vertical = Input.GetAxis("Vertical");
                rb.velocity = new Vector2(horizontal, vertical) * velocity;
            }
            else
            {
                rb.velocity = Vector2.zero;
            }
            if (Input.GetKey(KeyCode.Mouse0))
            {
                Attack();
            }
            if (Input.GetKeyDown(KeyCode.R))
            {
                if (currentWeapon != null)
                {
                    if (!weaponScript.isReloading && currentAmmo < magazineSize)
                    {
                        weaponScript.SetReload();
                    }
                }
            }
            if (Input.GetKeyDown(KeyCode.Q))
            {
                RelicManager.Instance.TriggerEvent(RelicEventType.OnPlayerUseSkill, null);
            }
        }
    }



    public void RefreshSlider()
    {
        if (weaponScript.isReloading)
        {
            reloadSlider.GetComponent<CanvasGroup>().alpha = 1f;
            reloadSlider.value = weaponScript.GetReloadPrecent();
        }
        else
        {
            reloadSlider.GetComponent<CanvasGroup>().alpha = 0f;
        }
        HPSlider.value = HP / maxHP;
        HPText.text = HP.ToString() + "/" + maxHP.ToString();
        maxAmmoSlider.value = currentMaxAmmo / maxAmmo;
        maxAmmoText.text = currentMaxAmmo.ToString() + "/" + maxAmmo.ToString();
        currentAmmoSlider.value = currentAmmo / magazineSize;
        currentAmmoText.text = currentAmmo.ToString() + "/" + magazineSize.ToString();
        goldCountText.text = goldCount.ToString();
        levelTargetText.text = DungeonSourceManager.Instance.GetLevelTarget();
    }

    public int AddWeapons(GameObject _weapon)
    {
        if (weaponsInstanceBag.Count < 10)
        {
            weaponsInstanceBag.Add(_weapon);
            _weapon.transform.parent = weaponBag.transform;
            _weapon.transform.localPosition = new Vector3(0, 0, 0);
            _weapon.SetActive(false);
            return weaponsInstanceBag.Count - 1;
        }
        else
        {
            Debug.Log("武器栏已满");
            return -1;
        }
    }
    public void RemoveWeapon(int _index)
    {
        ChangeWeapon(0);
        GameObject destoryWeapon = weaponsInstanceBag[_index];
        weaponsInstanceBag.RemoveAt(_index);
        Destroy(destoryWeapon);
    }
    public void PickWeapon(GameObject _weapon)
    {
        if (weaponsInstanceBag.Count >= 10)
        {
            DungeonSourceManager.Instance.StartCoroutinePlayerDetailsText("武器栏已满  丢弃不需要的武器吧");
            return;
        }
        AddWeapons(_weapon);
    }

    public void AddRelic(GameObject _relic)
    {
        GameObject _relicIcon = Instantiate(relicIcon);
        _relicIcon.GetComponent<Image>().sprite = _relic.GetComponent<SpriteRenderer>().sprite;
        _relicIcon.transform.SetParent(relicIconGroup.transform);
        _relicIcon.GetComponent<RectTransform>().localPosition = new Vector3(initRelicPos.x + relicSteps * relicsBag.Count, initRelicPos.y, initRelicPos.z);
        _relicIcon.GetComponent<RectTransform>().localScale = Vector3.one;
        _relic.transform.parent = relicBag.transform;
        _relic.transform.localPosition = Vector3.zero;
        relicsBag.Add(_relic);
        relicManager.AddRelic(_relic.GetComponent<Relic>());
    }
    public void RemoveWeaponsIndex(int _index)
    {
        if (weaponsInstanceBag.Count <= 1)
        {
            Debug.Log("至少为自己留一把武器吧");
            return;
        }
        if (_index >= 0 && _index < weaponsInstanceBag.Count)
        {
            //weaponsBag[_index].gameObject.SetActive(false);
            //Destroy(weaponsBag[_index].gameObject);
            Transform removeWeapon = weaponBag.transform.GetChild(_index);
            removeWeapon.parent = null;
            weaponsInstanceBag.RemoveAt(_index);
            ChangeWeapon(0);
        }
    }
    private void Attack()
    {
        if (currentWeapon != null)
        {
            Vector2 currentPosition = position;
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mousePos - currentPosition).normalized;//归一化

            var (SuccessfulShot, bulletList) = weaponScript.Shot(currentPosition, direction);
            if (SuccessfulShot)
            {
                RelicEventOnPlayerAttackArgs extraBulletCreateDirection = new RelicEventOnPlayerAttackArgs(direction, weaponScript.shotCD, bulletList);
                RelicManager.Instance.TriggerEvent(RelicEventType.OnPlayerAttack, extraBulletCreateDirection);
            }
        }
    }
    public Vector2 GetPos()
    {
        return position;
    }
    public void ResetPos(Vector2 _position)
    {
        transform.position = _position;
    }
    private void WeaponFollowMouse()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (mousePos != null)
        {
            weaponScript.FollowTarget(mousePos);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet") && !isInvincible)
        {
            
            Bullet enemyBullet = collision.GetComponent<Bullet>();
            Hit(enemyBullet.damage);
            
        }
        else if (collision.CompareTag("Enemy") && !isInvincible)
        {
            Hit(collision.transform.GetComponentInParent<Enemy>().touchHurtCount);

        }
        //if (collision.CompareTag("Relic"))
        //{
        //    Relic relic = collision.GetComponent<Relic>();
        //    string details=relic.relicName+"\n"+relic.description+"\n"+relic.relicdetails;
        //    StartCoroutine(SetDetailsText(details));
        //}
    }
    public void Hit(float damage)
    {
        SetInvincible(invincibleTimeInjured);
        RelicManager.Instance.TriggerEvent(RelicEventType.OnPlayerInjured, null);
        HP -= damage;
        if (HP <= 0)
        {
            isDead = true;
            RelicManager.Instance.TriggerEvent(RelicEventType.OnPlayerWillDied, null);
        }
    }
    public void SetDieFalse()
    {
        isDead = false;
        HP = maxHP;
    }

    private void UpdatePlayerState()
    {
        currentMaxAmmo = weaponScript.GetMaxAmmo().x;
        maxAmmo = weaponScript.GetMaxAmmo().y;
        magazineSize = weaponScript.GetCurrentAmmo().y;
        currentAmmo = weaponScript.GetCurrentAmmo().x;
    }

    public List<Weapon> GetWeaponBagList()
    {
        List<Weapon> weaponList = new List<Weapon>();
        foreach (GameObject weapon in weaponsInstanceBag)
        {
            weaponList.Add(weapon.GetComponent<Weapon>());
        }
        return weaponList;
    }

    public void ChangeWeapon(int weaponIndex)
    {
        //将前一个武器设为不可用
        currentWeapon.SetActive(false);

        //Transform weaponTemp=this.transform.Find(weaponsBag[weaponIndex].name+"(Clone)");
        Transform weaponTemp;
        if (weaponBag.transform.childCount < weaponIndex)
        {
            Debug.Log("武器不存在");
            //currentWeapon = Instantiate(weaponsBag[weaponIndex], transform.position, weaponsBag[weaponIndex].transform.rotation);
            //currentWeapon.transform.parent = weaponBag.transform;
        }
        else
        {
            weaponTemp = weaponBag.transform.GetChild(weaponIndex);
            currentWeapon = weaponTemp.gameObject;
            currentWeapon.SetActive(true);
            currentWeapon.transform.parent = weaponBag.transform;
        }

        weaponScript = currentWeapon.GetComponent<Weapon>();
        RelicManager.Instance.TriggerEvent(RelicEventType.OnPlayerChangeWeapons, null);
        //weaponScript.isPicked = true;
        weaponScript.inShotCD = false;
        weaponScript.indexInPlayerBag = weaponIndex;
        UpdatePlayerState();
    }

    public void Heal(float healVolume)
    {
        HP = Mathf.Min(HP + healVolume, maxHP);
    }

    public void SetInvincible(float invincibleTime)
    {
        if (invincibleRefeshCoroutine == null)
        {
            invincibleRefeshCoroutine = StartCoroutine(ISetInvincible(invincibleTime));
        }
        else
        {
            StopCoroutine(invincibleRefeshCoroutine);
            invincibleRefeshCoroutine = StartCoroutine(ISetInvincible(invincibleTime));
        }
    }
    private IEnumerator ISetInvincible(float invincibleTime)
    {
        isInvincible = true;
        Color oriColor = Player.PlayerInstance.gameObject.GetComponent<SpriteRenderer>().color;
        GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.1f);
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
        GetComponent<SpriteRenderer>().color = oriColor;
    }

    public IEnumerator SetDetailsText(string details)
    {
        detailsText.alpha = 1f;
        detailsText.text = details;
        yield return new WaitForSeconds(3f);
        detailsText.alpha = 0f;
    }

    private void InitWeapon()
    {
        //foreach (GameObject weapon in weaponsBag)
        //{
        //    GameObject weaponTemp = Instantiate(weapon, transform.position, weapon.transform.rotation);
        //    weaponTemp.transform.parent = weaponBag.transform;
        //    weaponTemp.SetActive(false);
        //}
        for(int i = 0; i < weaponsBag.Count; i++)
        {
            GameObject weaponTemp = Instantiate(weaponsBag[i], transform.position, weaponsBag[i].transform.rotation);
            weaponsInstanceBag.Add(weaponTemp);
            weaponTemp.transform.parent = weaponBag.transform;
            weaponTemp.SetActive(false);
            weaponTemp.GetComponent<Weapon>().InitWeapon(i);
        }
    }

    public void AddOrMinusGold(int _changeValue)
    {
        goldCount += _changeValue;
    }

    public void PlaySound(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void SetAddHP(float hp)
    {
        maxHP += hp;
    }
}
