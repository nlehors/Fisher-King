using UnityEngine;

public class TorpedoScript : WeaponShooterParent
{
    public bool canIrradiate = false;
    public float radDuration;
    public int radDamage;
    public bool isSecondGun = false;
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
                    lastBulletShot.GetComponentInChildren<BulletParent>().Shoot(shootingTarget.transform.position);
                    lastBulletShot.GetComponentInChildren<TorpedoBullet>().canIrradiate = canIrradiate;
                    if (canIrradiate)
                    {
                        lastBulletShot.GetComponentInChildren<TorpedoBullet>().radDuration = radDuration;
                        lastBulletShot.GetComponentInChildren<TorpedoBullet>().radDamage = radDamage;
                    }
                    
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
