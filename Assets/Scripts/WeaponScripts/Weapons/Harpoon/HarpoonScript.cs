using UnityEngine;

public class HarpoonScript : WeaponShooterParent
{
    public float pierceCount = 5;
    public bool canGoBack;
    
    
    // Update is called once per frame
    void FixedUpdate()
    {
        if (tempBulletRound > 0)
        {
            GameObject shootingTarget;
            GetNearestEnnemy();
            shootingTarget = nearestEnnemy;
            
             if (TryShoot(shootingTarget))
             {
                 lastBulletShot.GetComponentInChildren<BulletParent>().Shoot(shootingTarget.transform.position);
                 lastBulletShot.GetComponentInChildren<HarpoonBullet>().pierceCount = pierceCount;
                 lastBulletShot.GetComponentInChildren<HarpoonBullet>().canGoBack = canGoBack;
                 tempBulletRound--;
             }
        }
        else
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                tempBulletRound = bulletRound;
                timer = cooldown;
            }
        }
    }
}
