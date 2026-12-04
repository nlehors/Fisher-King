using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TurretBullet : BulletParent
{
    public float pierceCount;
    
    
    private void FixedUpdate()
    {
        Move(transform);
    }

    public override void TriggerEnter(Collider2D collision)
    {
        // à modif après manger pour que ça déclenche le hasSplit une fois l'ennemi touché puis que ça détruise
            if (collision.CompareTag("Ennemi"))
            {
                Ennemi ennemiScript = collision.GetComponent<Ennemi>();
        
                weaponScript.Damage(ennemiScript);
        
                if (ennemiScript.ennemiLife <= 0)
                {
                    ennemiScript.Death();
                }

                pierceCount--;
                
                if (pierceCount <= 0)
                {
                    Destroy(gameObject);
                }
                
            }
    }
    
}
