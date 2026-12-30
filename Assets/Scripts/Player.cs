using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public GameManager gameManager;
    public FishingManager fishingManager;
    
    float health;
    
    [SerializeField] public Dictionary <string,float> statsDico = new Dictionary <string,float> {
        { "playerMaxHealth", 0 },               //valeur
        { "playerSpeed", 0 },                   //valeur
        
        { "playerDamageModifier", 0 },          //pourcentage bonus
        { "playerAttackSpeedModifer", 0 },      //pourcentage bonus
        { "playerCritChance", 0 },              //pourcentage
        { "playerCritDamage", 0 },              //pourcentage bonus
        { "playerAttackAreaSize", 0 },          //valeur bonus (divisée par 100)
        { "playerKnockback", 0 },               //valeur bonus
        
        { "playerRegeneration", 0 },            //valeur
        { "playerArmor", 0 },                   //valeur
        { "playerEffectDuration", 0 },          //pourcentage bonus
        { "playerLuck", 0 }                     //valeur
    };//si vous changez les noms de ça le jeu explose

    public float dammageBuff = 1;
    
    public float invincibilityTime;
    float invincibilityTimeRemaining;

    public float regenTime;
    public float regenTimeRemaining;

    public int money;

    InputAction moveLeft = InputSystem.actions.FindAction("MoveLeft");
    InputAction moveRight = InputSystem.actions.FindAction("MoveRight");
    InputAction moveUp = InputSystem.actions.FindAction("MoveUp");
    InputAction moveDown = InputSystem.actions.FindAction("MoveDown");
    InputAction interaction = InputSystem.actions.FindAction("Interaction");

    public string fishingZoneTag = "Fishing Zone";
    public string shopTag = "Shop";
    public string ennemiTag = "Ennemi";
    public string ennemiBulletTag = "EnnemiBullet";

    public bool isFishing;
    public bool isOnFishingZone;
    public bool isOnShop;

    public Collider2D zoneWhereIam;

    public MenuManager MenuManager;

    public GameObject boatSprite;
    int rotationFix;
    
    public Image lifeBar;

    public float passiveIncomeWait;
    public float passiveIncomeWaitRemaining;

    public List<int> passiveIncomeMoney = new List<int>();
    
    void Start()
    {
        health = statsDico["playerMaxHealth"];
        
        passiveIncomeWaitRemaining = passiveIncomeWait;
    }

    void Update()
    {
        Mouvement();

        invincibilityTimeRemaining -= Time.deltaTime;
        
        if (health <= 0)
        {
            gameManager.EndOfRun();
        }

        NauseaPassiveIncome();

        PlayerRegen();
        
        lifeBar.fillAmount = health / statsDico["playerMaxHealth"];
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(fishingZoneTag))
        {
            isFishing = true;
            isOnFishingZone = true;
            
            zoneWhereIam = other;

            dammageBuff = fishingManager.bobberBonusList[fishingManager.fishingUpgradeLevelsDico["bobber"]];//mettre une anim avec ?
        }
        else if (other.CompareTag(shopTag))
        {
            isOnShop = true;
        
            zoneWhereIam = other;
        }
        else if (other.CompareTag(ennemiBulletTag))
        {
            PlayerTakeDamage(other.GetComponent<BulletParent>().weaponScript.damage);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(fishingZoneTag))
        {
            isFishing = false;
            isOnFishingZone = false;
            
            zoneWhereIam = null;

            dammageBuff = 1;
        }
        else if (other.CompareTag(shopTag))
        {
            isOnShop = false;
            
            zoneWhereIam = null;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag(ennemiTag))
        {
            PlayerTakeDamage(other.GetComponent<Ennemi>().ennemiContactDamage);
        }
    }

    void Mouvement()
    {
        Vector2 mouvement = Vector2.zero;
        if (moveLeft.IsPressed())
        {
            mouvement.x = - 1;
            rotationFix = 1;
        }
        else if (moveRight.IsPressed())
        {
            mouvement.x = 1;
            rotationFix = -1;
        }
        else
        {
            rotationFix = 1;
        }
        
        if (moveUp.IsPressed())
        {
            mouvement.y = 1;
        }
        else if (moveDown.IsPressed())
        {
            mouvement.y = - 1;
        }

        mouvement = Vector2.Normalize(mouvement) * statsDico["playerSpeed"]*0.5f * Time.deltaTime;

        if (moveLeft.IsPressed() || moveRight.IsPressed() || moveUp.IsPressed() || moveDown.IsPressed())
        {
            if (Time.timeScale != 0)
            {
                boatSprite.transform.rotation = Quaternion.Euler(0, 0, Vector2.Angle(new Vector2(0, 1), mouvement) * rotationFix);
            }
        }
        
        transform.position += new Vector3(mouvement.x,mouvement.y, 0);
    }

    public void PlayerTakeDamage(float damageForce)
    {
        if (invincibilityTimeRemaining < 0)
        {
            invincibilityTimeRemaining = invincibilityTime;
            
            health -= damageForce - statsDico["playerArmor"];
            boatSprite.GetComponent<Animation>().Play("player damage");
        }
    }

    void PlayerRegen()
    {
        regenTimeRemaining -= Time.deltaTime;
        if (regenTimeRemaining < 0 && health < statsDico["playerMaxHealth"])
        {
            regenTimeRemaining = regenTime;
            
            health += statsDico["playerRegeneration"];
            boatSprite.GetComponent<Animation>().Play("player regen");
        }
    }

    void NauseaPassiveIncome()
    {
        if (isOnFishingZone)
        {
            passiveIncomeWaitRemaining -= Time.deltaTime;
        }
        
        if (passiveIncomeWaitRemaining < 0)
        {
            passiveIncomeWaitRemaining = passiveIncomeWait;

            money += passiveIncomeMoney[gameManager.fishingManager.fishingUpgradeLevelsDico["nausea"]];
        }
    }
}
