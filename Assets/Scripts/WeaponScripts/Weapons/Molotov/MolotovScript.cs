using UnityEngine;

public class MolotovScript : WeaponShooterParent
{
    [SerializeField] private float frequencyDot;
    
    public bool canBurn;
    public float burnDuration;
    public int rebound = 0;
    public float delayBetweenRebound = 0.5f;

    private float tempDelayRebound;
    private int currentRebound;
    private GameObject oldShot;

    public override void Setup()
    {
        base.Setup();
        tempDelayRebound = 0;
        currentRebound = 0;
    }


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

            tempDelayRebound -= Time.fixedDeltaTime;
            if (tempDelayRebound > 0) return;
            
            ThrowMolo(currentRebound);
            currentRebound++;
            tempDelayRebound = delayBetweenRebound;

            if (currentRebound >= rebound)
            {
                    currentRebound = 0;
                    oldShot = null;
                    tempBulletRound--;
            }
        }
        else
        {
            if (isActive)
            {
                isActive = false;
                //reset
            }
            
            timer -= Time.fixedDeltaTime;
        }

        if (timer <= 0)
        {
            tempBulletRound = bulletRound;
        }
        
    }

    private void ThrowMolo(int tempRebound)
    {
        CreateProjectile();
        lastBulletShot.GetComponentInChildren<MolotovBullet>().frequency = frequencyDot;
        lastBulletShot.GetComponentInChildren<MolotovBullet>().canBurn = canBurn;
        lastBulletShot.GetComponentInChildren<MolotovBullet>().burnDuration = burnDuration;
        lastBulletShot.GetComponentInChildren<BulletParent>().ChangeDirectionToRandom(lastBulletShot.transform, detectionDistance);
        if (oldShot != null)
        {
            lastBulletShot.transform.position = oldShot.transform.position;
            lastBulletShot.GetComponentInChildren<BulletParent>().ChangeDirectionToRandom(lastBulletShot.transform, detectionDistance + tempRebound);
            lastBulletShot.transform.localScale += new Vector3(0.5f, 0.5f, 0.5f) * tempRebound;
        }
        oldShot = lastBulletShot;
    }
    
}
