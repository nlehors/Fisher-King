using System;
using Unity.VisualScripting;
using UnityEngine;

public class Ennemi : MonoBehaviour
{
    public float ennemiSpeed;
    public float ennemiLife;
    public float ennemiContactDamage;

    public GameObject xpPrefab;
    
    public GameManager gameManager;

    public bool doItTurn;
    public bool lookRight;

    public Vector2 ennemiSize;

    public bool dropMoney;
    public int moneyLoot;
    
    // sécurité pour éviter que un ennemis double son drop d'xp etc. (cacafesse)
    private bool isDead = false;
    
    // var associé au Knockback
    [HideInInspector] public float timerKB;
    private float tempTimerKB;
    private bool isKB = false;
    private Vector3 targetKB;
    private float _forceKB;
    private Rigidbody2D rb;
    
    // var associée aux Armes (j'espère ne pas tout casser)
    // Slow Effect
    [HideInInspector] public bool isSlowed = false;
    public float slowMult = 0.5f;
    // Burn effect
    [HideInInspector] public bool isBurned = false;
    [HideInInspector] public float burnDamage;
    [HideInInspector] public float burnDuration;
    private float tempBurnDuration;
    private float frequencyBurn = 1;
    
    // Irradiate effect
    [HideInInspector] public bool isIrradiated;
    [HideInInspector] public float radDamage;
    [HideInInspector] public float radDuration;
    private float tempRadDuration;
    private float frequencyRad = 1;
    
    void Start()
    {
        gameManager = GetComponentInParent<GameManager>();
        rb = GetComponent<Rigidbody2D>();

        // fait pas gaffe
        isSlowed = false;
        isBurned = false;
    }

    void FixedUpdate()
    {
        //Debug.Log(radDamage);
        if (!isKB)
        {
            if (!isSlowed)
            {
                GoThere(gameManager.player.transform.position, ennemiSpeed);
            }
            else
            {
                GoThere(gameManager.player.transform.position, ennemiSpeed * slowMult);
            }
            tempTimerKB = timerKB;
        }
        else
        {
            if (tempTimerKB > 0)
            {
                ApplyKnockback(targetKB,_forceKB + gameManager.player.statsDico["playerKnockback"]);
                tempTimerKB -= Time.fixedDeltaTime;
            }
            else
            {
                rb.linearVelocity = Vector3.zero;
                isKB = false;
                tempTimerKB = timerKB;
            }
        }

        if (!isBurned)
        {
            tempBurnDuration = burnDuration;
        }
        else
        {
            if (tempBurnDuration > 0)
            {
                tempBurnDuration -= Time.fixedDeltaTime;
                if (frequencyBurn > 0)
                {
                    frequencyBurn -= Time.fixedDeltaTime;
                }
                else
                {
                    ennemiLife -= burnDamage;
                    if (ennemiLife <= 0) Death();
                    frequencyBurn = 1;
                    
                }
            }
            else
            {
                isBurned = false;
            }
            
        }
        
        if (!isIrradiated)
        {
            tempRadDuration = radDuration;
        }
        else
        {
            if (tempRadDuration > 0)
            {
                tempRadDuration -= Time.fixedDeltaTime;
                if (frequencyRad > 0)
                {
                    frequencyRad -= Time.fixedDeltaTime;
                }
                else
                {
                    ennemiLife -= radDamage;
                    if (ennemiLife <= 0) Death();
                    frequencyRad = 1;
                    
                }
            }
            else
            {
                isIrradiated = false;
            }
            
        }
        

        if (doItTurn)
        {
            if (lookRight)
            {
                transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }
        
        if ( new Vector2(transform.position.x - gameManager.player.transform.position.x, transform.position.y - gameManager.player.transform.position.y).magnitude > gameManager.ennemiDespawnRadius)
        {
            Despawn();
        }
    }

    void GoThere(Vector3 target, float speed)
    {
        Vector2 vector = new Vector2(target.x - transform.position.x, target.y - transform.position.y);

        vector = Vector2.Normalize(vector) * speed * Time.deltaTime;

        transform.position += new Vector3(vector.x, vector.y, 0);

        lookRight = doItTurn && vector.x > 0;
    }

    void Despawn()
    {
        gameManager.ennemiList.Remove(gameObject);
        Destroy(gameObject);
    }

    public virtual void Death()
    {
        if (isDead) return;
        isDead = true;
        
        gameManager.numberOfEnnemiKilled++;

        if (dropMoney)
        {
            gameManager.player.money += moneyLoot;
        }
        
        Instantiate(xpPrefab,transform.position,transform.rotation); //j'ai ajouté un truc pour que ça spawn aux pos de l'ennemi
        gameManager.NukeMe(gameObject);
        Destroy(gameObject);
    }

    public void ApplyKnockback(Vector3 target,float forceKB)
    {
        _forceKB = forceKB;
        targetKB = target;
        isKB = true;
        Vector3 dirKB = (transform.position - target).normalized * forceKB;
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(dirKB,ForceMode2D.Impulse);
    }

    public void Irradiate(float duration, float damage)
    {
        Debug.Log($"Irradiate appelée : dmg={damage}, durée={duration}");
        radDamage = damage;
        radDuration = duration;
        tempRadDuration = duration;
        isIrradiated = true;
    }

    public void Burn(float duration, float damage)
    {
        burnDamage = damage;
        burnDuration = duration;
        tempBurnDuration = duration;
        isBurned = true;
    }
    
    
    
    
}