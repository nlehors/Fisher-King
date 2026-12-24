using UnityEngine;

public class CannonScript : WeaponShooterParent
{
    public float delayShot = 0f;
    public bool isBackCannon = false;
    

    private bool hasShot = false;
    private float tempDelayShot;
    private Vector3 shootingTargetPosition;
    
    private void FixedUpdate()
    {

        if (tempBulletRound > 0)
        {
            tempDelayShot -= Time.fixedDeltaTime;
            if (tempDelayShot <= 0)
            {
                if (!hasShot)
                {
                    GetNearestEnnemy();
                    if (nearestEnnemy == null)
                    {
                        return;
                    }

                    
                    
                    hasShot = true;
                }

                if (nearestEnnemy != null)
                {
                    shootingTargetPosition = nearestEnnemy.transform.position;
                }
                if (!isBackCannon) Orientate(shootingTargetPosition);
                CreateProjectile();
                
                lastBulletShot.GetComponentInChildren<BulletParent>().Shoot(shootingTargetPosition);

                tempBulletRound--;
                tempDelayShot = delayShot;
                


            }
        }
        else
        {
            timer -= Time.fixedDeltaTime;
            if (timer <= 0)
            {
                tempBulletRound = bulletRound;
                timer = cooldown;
                hasShot = false;
            }
        }
    }
}
