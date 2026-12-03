using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SeaMineBullet : BulletParent
{
    [SerializeField]public List<GameObject> explosionList = new List<GameObject>();
    
    private Collider2D collider;
    private SpriteRenderer sprite;
    
    private void FixedUpdate()
    {
        if (explosionList.Count == 0)
        {
            Destroy(this);
        }
    }
    
    public override void Setup()
    {
        base.Setup();
        collider = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
    }
    
    
    public override void TriggerEnter(Collider2D collision)
    {
        // 
            if (collision.CompareTag("Ennemi"))
            {
                collider.enabled = false;
                sprite.enabled = false;
                foreach (var explosion in explosionList)
                {
                    explosion.SetActive(true);
                    explosion.GetComponent<BulletParent>().weaponScript = this.weaponScript;
                }
            }
    }
    
}
