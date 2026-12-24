using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DynamiteBullet : BulletParent
{
    [SerializeField]public List<GameObject> explosionList = new List<GameObject>();
    public float waitForExplosion;
    public float delayBetweenExplosion;


    private bool CanBoom;
    private float tempWait;
    private float tempDelay;
    
    private Collider2D collider;
    private SpriteRenderer sprite;
    
    private void FixedUpdate()
    {
        //Debug.Log(explosionList.Count);
        if (tempWait <= 0)
        {
            CanBoom = true;
        }

        if (CanBoom)
        {
            if (explosionList.Count > 1)
            {
                if (tempDelay > 0)
                {
                    if (explosionList[0] != null)
                    {
                        explosionList[0].SetActive(true);
                        explosionList[0].GetComponent<BulletParent>().weaponScript = this.weaponScript;
                    }
                    tempDelay -= Time.fixedDeltaTime;
                }
                else
                {
                    if (explosionList[1] != null)
                    {
                        explosionList[1].SetActive(true);
                        explosionList[1].GetComponent<BulletParent>().weaponScript = this.weaponScript;
                    }
                }
            }
            else
            {
                explosionList[0].SetActive(true);
                explosionList[0].GetComponent<BulletParent>().weaponScript = this.weaponScript;
            }
        }
        
        //if (explosionList.Count == 1)
        //{
        //    explosionList[0].SetActive(true);
        //    explosionList[0].GetComponent<BulletParent>().weaponScript = this.weaponScript;
        //}
        
        tempWait -= Time.fixedDeltaTime;

    }
    
    public override void Setup()
    {
        lifeTime = (waitForExplosion + delayBetweenExplosion + (0.2f * explosionList.Count));
        base.Setup();
        collider = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
        tempWait = waitForExplosion;
        tempDelay = delayBetweenExplosion;
        Destroy(gameObject, lifeTime);
    }
    
}
