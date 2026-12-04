using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpitterBullet : BulletParent
{
    private void FixedUpdate()
    {
        Move(transform);
    }
    
    public override void TriggerEnter(Collider2D collision)
    {
        return;
    }
    
    
    
    public override void Shoot(Vector3 target)
    {
        dirVector = new Vector2(target.x - transform.position.x, target.y - transform.position.y);
        dirVector = Vector2.Normalize(dirVector) * bulletSpeed * 5;
        
       
        //print(dirVector);
        
    }


}
