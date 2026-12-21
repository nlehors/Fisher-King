using UnityEngine;

public class MolotovScript : WeaponShooterParent
{
    [SerializeField] private float frequencyDot;
    
    public bool canBurn;
    public float burnDuration;
    public float delayBetweenRebound = 0.5f;
    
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
            lastBulletShot.GetComponentInChildren<MolotovBullet>().frequency = frequencyDot;
            lastBulletShot.GetComponentInChildren<MolotovBullet>().canBurn = canBurn;
            lastBulletShot.GetComponentInChildren<MolotovBullet>().burnDuration = burnDuration;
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
