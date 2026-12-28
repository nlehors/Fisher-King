using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;


public class WeaponShooterParent : WeaponParent
{
    
    [SerializeField] public GameObject bulletPrefab;
    
    public float bulletRound; //nb bullet
    
    
    protected float tempBulletRound;
    protected GameObject lastBulletShot;
    
    
    public override void Setup()
    {
        base.Setup();
        sprite.enabled = true;
        tempBulletRound = bulletRound;
    }
    
    
    
    // fonction globales :
    public void CreateProjectile()
    {
        lastBulletShot = Instantiate(bulletPrefab, transform.position, transform.rotation);
        lastBulletShot.GetComponentInChildren<BulletParent>().weaponScript = this;
        lastBulletShot.transform.localScale += Vector3.one * (playerScript.statsDico["playerAttackAreaSize"]/100);

    }

    public bool TryShoot(GameObject target)
    {
        if (target == null) return false;
        Orientate(target.transform.position);
        CreateProjectile();
        return true;
    }
    
}
