using System;
using UnityEngine;

public class FishingZoneWeapon : WeaponParent
{
    public override void Setup()
    {
        base.Setup();
        collider.enabled = true;
        sprite.enabled = true;
        
    }

    private void Update()
    {
        if (tempDuration > 0)
        {
            timer = cooldown;
            isActive = true;
            collider.enabled = true;
            tempDuration -= Time.deltaTime;
        }
        else
        {
            isActive = false;
            collider.enabled = false;
            timer -= Time.deltaTime;
        }
        if (timer <= 0)
        {
            tempDuration = durationEffect;
        }
    }
    
    public override void TriggerEnter(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
            Damage(ennemiScript);
            Debug.Log("à tapé : " + ennemiScript.gameObject.name);
            if (ennemiScript.ennemiLife <= 0)
            {
                ennemiScript.Death();
            }
        }
    }
    
}
