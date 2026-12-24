using System;
using System.Diagnostics;
using UnityEngine;

public class FishingNetScript : WeaponShooterParent
{
    [SerializeField] private Transform boatTransform;
    [SerializeField] private float frequencyDot;
    
    
    private void FixedUpdate()
    {
        RotateWithBoat();
        if (tempBulletRound > 0)
        {
            timer = cooldown;
            if (!isActive)
            {
                isActive = true;
            }
            CreateProjectile();
            lastBulletShot.GetComponentInChildren<FishingNetBullet>().frequency = frequencyDot;
    
            tempBulletRound --;
        }
        else
        {
            if (isActive)
            {
                isActive = false;
                //reset
            }
        
            timer -= Time.deltaTime;
        }
    
        if (timer <= 0)
        {
            tempBulletRound = bulletRound;
        }
    
    }


    void RotateWithBoat()
    {
        parent.transform.rotation = boatTransform.rotation;
    }
    
   
   
        
}
