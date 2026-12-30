using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;


public class WeaponParent : MonoBehaviour
{
    [SerializeField]public float damage = 10f;
    [SerializeField]public float cooldown = 10f;
    [SerializeField]public float durationEffect = 3;
    [SerializeField]protected float timer;
    [SerializeField] public float detectionDistance;
    [SerializeField]public float knockbackForce = 1.5f;
    [SerializeField]public float knockbackTimer = 0.35f;
    
    protected float tempDuration;
    protected float totalDamage;
    
    [HideInInspector]public bool isActive = false;
    
    [SerializeField]protected GameObject parent;
    
    
    protected List<GameObject> ennemisList;
    protected GameObject nearestEnnemy;
    protected GameObject secondNearestEnnemy;
    protected Collider2D collider;
    protected SpriteRenderer sprite;
    [HideInInspector]public GameManager gameManager;
    [HideInInspector]public Player playerScript;
    
    protected Vector3 originalScale;
    
    void Start()
    {
        originalScale = transform.localScale;
        Setup();
        
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    { 
        TriggerEnter(collision);
    }
    
    // fonction globales :
    public virtual void Setup()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        playerScript = FindAnyObjectByType<Player>();
        ResetCooldown();
        tempDuration = durationEffect;
        collider = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
        collider.enabled = false;
        sprite.enabled = false;
        
    }

    public virtual void TriggerEnter(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
            Damage(ennemiScript);
            ennemiScript.timerKB = knockbackTimer;
            ennemiScript.ApplyKnockback(transform.position,knockbackForce + playerScript.statsDico["playerKnockback"]);
            if (ennemiScript.ennemiLife <= 0)
            {
                ennemiScript.Death();
            }
        }
    }
    
    
    
    public void GetNearestEnnemy()
    {
        //jpp de ce code de con
        nearestEnnemy = null;
        float distanceMinPlayer = detectionDistance;
        foreach (GameObject ennemi in gameManager.ennemiList)
        { 
            
            if (Vector3.Distance(ennemi.transform.position,playerScript.transform.position) < distanceMinPlayer)
            {
                distanceMinPlayer = Vector3.Distance(ennemi.transform.position, playerScript.transform.position);
              
                nearestEnnemy = ennemi;
            }
        }
    }
    
    public void GetSecondNearestEnnemy()
    {
        secondNearestEnnemy = null;
        GetNearestEnnemy();
        float secondDistanceMinPlayer = detectionDistance;
        foreach (GameObject ennemi in gameManager.ennemiList)
        { 
            if (Vector3.Distance(ennemi.transform.position,playerScript.transform.position) < secondDistanceMinPlayer && ennemi != nearestEnnemy)
            {
                secondDistanceMinPlayer = Vector3.Distance(ennemi.transform.position, playerScript.transform.position);
              
                secondNearestEnnemy = ennemi;
            }
        }
    }
    
    
    public void Damage(Ennemi target)
    {
        if (TryCrit()) totalDamage = damage + (damage * (int)(playerScript.statsDico["playerDamageModifier"]/100)) + (damage * playerScript.statsDico["playerCritDamage"]);
        else totalDamage = damage + (damage * (int)(playerScript.statsDico["playerDamageModifier"]/100));
        target.ennemiLife -= totalDamage;
    }
    
    public void Orientate(Vector3 target)
    {
        Vector2 dirNearestEnnemy = target - parent.transform.position;
        if (dirNearestEnnemy != Vector2.zero)
        {
            parent.transform.up = dirNearestEnnemy;
        }
    }
    

    public void ActivateHitbox()
    {
        isActive = true;
        collider.enabled = true;
        sprite.enabled = true;
    }
    
    public void DesactivateHitbox()
    {
        isActive = false;
        collider.enabled = false;
        sprite.enabled = false;
    }

    public void ResetCooldown()
    {
        timer = cooldown - (cooldown * (playerScript.statsDico["playerAttackSpeedModifer"]/100));
    }

    public bool TryCrit()
    {
        int _try = Random.Range(0, 100);
        
        if (_try <= playerScript.statsDico["playerCritChance"]) return true;
        // retest pour donner une nouvelle chance au joueur
        _try = Random.Range(0, 100);
        if (_try <= (playerScript.statsDico["playerCritChance"] + (100 - (playerScript.statsDico["playerCritChance"]))*0.1f )) return true;
        return false;
    }
    
    
}
