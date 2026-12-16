using UnityEngine;

public class HarpoonScript : WeaponShooterParent
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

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
