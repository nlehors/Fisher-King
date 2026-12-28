using UnityEngine;
using System.Collections.Generic;

public class CannonBulletContainer : BulletParent
{
    [SerializeField]public List<GameObject> trueBulletList = new List<GameObject>();
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Setup()
    {
        base.Setup();
        this.GetComponent<SpriteRenderer>().enabled = false;
        this.GetComponent<Collider2D>().enabled = false;
        foreach (GameObject bullet in trueBulletList)
        {
            bullet.SetActive(true);
            bullet.GetComponentInChildren<FlintlockMiniBullet>().weaponScript = this.weaponScript;
            
        }
    }
}
