using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DynamiteExplosion : BulletParent
{
    public override void Setup()
    {
        Destroy(gameObject,lifeTime);
    }
    
    public override void TriggerEnter(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
        
            weaponScript.Damage(ennemiScript);
        
            if (ennemiScript.ennemiLife <= 0)
            {
                ennemiScript.Death();
            }
            
        }
    }
    
}
