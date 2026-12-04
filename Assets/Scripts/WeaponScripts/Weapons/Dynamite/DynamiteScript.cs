using UnityEngine;

public class DynamiteScript : WeaponShooterParent
{
    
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
