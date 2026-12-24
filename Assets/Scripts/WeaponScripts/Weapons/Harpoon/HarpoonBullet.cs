using System;
using UnityEngine;

public class HarpoonBullet : BulletParent
{

    [HideInInspector] public bool canGoBack;
    [HideInInspector] public float pierceCount;
    
    private bool leavesCamera;
    private bool hasGoBack;
    private int killCount;
    private Transform moveTransform;
    
    public override void Setup()
    {
        player = FindAnyObjectByType<Player>();
        leavesCamera = false;
        if(!canGoBack) Destroy(gameObject,lifeTime);
    }

    
    private void FixedUpdate()
    {
        
        if (canGoBack)
        {
           if (leavesCamera)
           {
                Shoot(player.transform.position);
                hasGoBack = true;
           }
        }
        Move(transform);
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
                killCount++;
            }
            pierceCount--;
            
            if (!canGoBack && pierceCount <= 0) Destroy(gameObject);
        }

        if (hasGoBack)
        {
            if (collision.CompareTag("Player"))
            {
                player.money += killCount;
                Destroy(gameObject);
            }
        }
        
    }

    private void OnBecameInvisible()
    {
        leavesCamera = true;
    }
}
