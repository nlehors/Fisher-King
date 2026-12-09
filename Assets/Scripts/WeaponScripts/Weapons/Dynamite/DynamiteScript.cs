using UnityEngine;

public class DynamiteScript : WeaponShooterParent
{
    public float waitForBoom = 1f;
    public float delayBetweenBoom = 0.5f;
    
    
    private bool hasShot = false;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   private void FixedUpdate()
    {
        //Debug.Log(tempBulletRound);
        if (tempBulletRound > 0)
        {
            timer = cooldown;
            if (!isActive)
            {
                isActive = true;
            }
            CreateProjectile();
            lastBulletShot.GetComponentInChildren<DynamiteBullet>().waitForExplosion = waitForBoom;
            lastBulletShot.GetComponentInChildren<DynamiteBullet>().delayBetweenExplosion = delayBetweenBoom;
            lastBulletShot.GetComponentInChildren<BulletParent>().ChangeDirectionToRandom(lastBulletShot.transform,detectionDistance);

        
            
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
   
}
