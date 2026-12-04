using UnityEngine;

public class TurretScript : WeaponShooterParent
{
    public float pierceCount = 5;
    public float delayShot = 0f;

    private bool hasShot = false;
    private float tempDelayShot;
    private Vector3 shootingTargetPosition;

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
                Orientate(shootingTargetPosition);
                CreateProjectile();
                lastBulletShot.GetComponentInChildren<TurretBullet>().pierceCount = pierceCount;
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
    
    
    
    
                        

