using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FishingNetExplosion : BulletParent
{
    [SerializeField] private float boomDamage;
    [SerializeField] private bool giveMoney;
    
   public override void TriggerEnter(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
           
            FixedDamage(ennemiScript);
        
            if (ennemiScript.ennemiLife <= 0)
            {
                ennemiScript.Death();
                if (giveMoney)
                {
                    if (player == null) player = FindAnyObjectByType<Player>();
                    player.money ++;
                }
            }
            
        }
    }
    
    
    private void FixedDamage(Ennemi target)
    { 
        target.ennemiLife -= boomDamage + weaponScript.playerScript.statsDico["playerDamageModifier"];
    }
    
   
    
}
