using UnityEngine;

public class MolotovBullet : BulletParent
{
    
    [HideInInspector] public float frequency;
    [HideInInspector] public bool canBurn;
    [HideInInspector] public float burnDuration;
    
    private bool isActive;
    private float tempFrequency;
    

    private void FixedUpdate()
    {
        if (!isActive)
        {
            tempFrequency -= Time.fixedDeltaTime;
        }
        else
        {
            tempFrequency = frequency;
        }

        if (tempFrequency <= 0)
        {
            isActive = true;
        }
        else
        {
            isActive = false;
        }
        
    }
    
    public override void Setup()
    {
        base.Setup();
        tempFrequency = frequency;
    }

    public override void TriggerEnter(Collider2D collision)
    {
        return;
    }


    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi") && canBurn)
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
            ennemiScript.burnDuration = burnDuration;
            ennemiScript.burnDamage = weaponScript.damage;
            ennemiScript.isBurned = true;
        }
    }
    

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
            if (isActive)
            {
                weaponScript.Damage(ennemiScript);
                if (ennemiScript.ennemiLife <= 0)
                {
                    ennemiScript.Death();
                }
            }
            

        }
    }
}
