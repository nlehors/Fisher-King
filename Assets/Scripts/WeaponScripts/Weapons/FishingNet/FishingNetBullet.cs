using System;
using UnityEngine;

public class FishingNetBullet : BulletParent
{
    [SerializeField] private GameObject explosion;
    [SerializeField] private float ennemiTicking;
    [SerializeField] private bool canTick;
    
    [HideInInspector] public float timeBeforeBoom;
    [HideInInspector] public float frequency;
    
    private bool isActive;
    private float tempFrequency;
    private float tempTicking;

    private void FixedUpdate()
    {
        if (!isActive)
        {
            tempFrequency -= Time.fixedDeltaTime;
        }
        else
        {
            tempFrequency = frequency;
        }

        if (tempFrequency <= 0)
        {
            isActive = true;
        }
        else
        {
            isActive = false;
        }

        if (explosion != null)
        {
            if (!canTick)
            {
                timeBeforeBoom -= Time.fixedDeltaTime;
                if (timeBeforeBoom <= 0)
                {
                    explosion.GetComponent<FishingNetExplosion>().weaponScript = weaponScript;
                    explosion.SetActive(true);
                    GetComponent<Collider2D>().enabled = false;
                    GetComponent<SpriteRenderer>().enabled = false;
                }
            }
            else
            {
                if (tempTicking >= ennemiTicking)
                {
                    explosion.GetComponent<FishingNetExplosion>().weaponScript = weaponScript;
                    explosion.SetActive(true);
                    GetComponent<Collider2D>().enabled = false;
                    GetComponent<SpriteRenderer>().enabled = false;
                }
            }
            
        }
        
        
    }
    
    public override void Setup()
    {
        base.Setup();
        tempFrequency = frequency;
        tempTicking = 0;
        timeBeforeBoom = lifeTime - 0.2f;
    }

    public override void TriggerEnter(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
            ennemiScript.isSlowed = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
            ennemiScript.isSlowed = false;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
            if (isActive)
            {
                weaponScript.Damage(ennemiScript);
                if (ennemiScript.ennemiLife <= 0)
                {
                    ennemiScript.Death();
                }
            }
            
            tempTicking += Time.deltaTime;


        }
    }
}
