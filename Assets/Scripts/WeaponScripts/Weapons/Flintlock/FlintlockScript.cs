using UnityEngine;

public class FlintlockScript : WeaponShooterParent
{
    public bool isSecondGun = false;
    public bool canSplitBullet = false;
    public float delayShot = 0f;

    //private bool hasShot = false;
    private float tempDelayShot;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Setup()
    {
        base.Setup();
        sprite.enabled = true;
        tempBulletRound = bulletRound;
        tempDelayShot = delayShot;
    }
    
   private void FixedUpdate()
    {

        if (tempBulletRound > 0)
        {
            GameObject shootingTarget;
            tempDelayShot -= Time.fixedDeltaTime;
            if (tempDelayShot <= 0)
            {
                if (!isSecondGun)
                {
                    GetNearestEnnemy();
                    shootingTarget = nearestEnnemy;
                }
                else
                {
                    GetSecondNearestEnnemy();
                    shootingTarget = secondNearestEnnemy;
                }

                if (TryShoot(shootingTarget))
                {
                    if (canSplitBullet)
                    {
                        lastBulletShot.GetComponentInChildren<FlintlockBullet>().canSplit = true;
                    }

                    lastBulletShot.GetComponentInChildren<BulletParent>().Shoot(shootingTarget.transform.position);

                    tempBulletRound--;
                    tempDelayShot = delayShot;
                }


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
