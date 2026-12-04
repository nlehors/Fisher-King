using UnityEngine;

public class SpitterWeapon : WeaponShooterParent
{
    public override void Setup()
    {
        base.Setup();
        sprite.enabled = false;
        collider.enabled = false;
        tempBulletRound = bulletRound;
    }
    
    
    private void FixedUpdate()
    {
        sprite.enabled = false;
        collider.enabled = false;
        if (tempBulletRound > 0)
        {
            if (TryShoot(playerScript.gameObject))
            {
                lastBulletShot.GetComponentInChildren<SpitterBullet>().Shoot(playerScript.transform.position);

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
