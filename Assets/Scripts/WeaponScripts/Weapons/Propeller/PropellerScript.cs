using System;
using Unity.Cinemachine;
using UnityEngine;

public class PropellerScript : WeaponParent
{
    public float rotationSpeed;
    public float knockbackForce = 5f;
    public float knockbackTimer = 0.5f;
    
    
    
    
    private Vector3 tempPos;
    private Vector3 tempParentAngle;
    
    
    private void FixedUpdate()
    {
        if (tempDuration > 0)
        {
            timer = cooldown;
            if (!isActive)
            {
                ActivateHitbox();
            }
            Rotation(rotationSpeed * Time.deltaTime);
            tempDuration -= Time.deltaTime;
        }
        else
        {
            if (isActive)
            {
                DesactivateHitbox();
                parent.transform.eulerAngles = tempParentAngle;
            }
            timer -= Time.deltaTime;
        }
        if (timer <= 0)
        {
            tempDuration = durationEffect;
        }
        else
        {
            transform.localPosition = tempPos;
        }
        
    }

    public override void Setup()
    {
        base.Setup();
        
        tempPos = transform.localPosition;
        tempParentAngle = parent.transform.eulerAngles;
    }

    public override void TriggerEnter(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
            Damage(ennemiScript);
            ennemiScript.timerKB = knockbackTimer;
            ennemiScript.ApplyKnockback(transform.position,knockbackForce);
            if (ennemiScript.ennemiLife <= 0)
            {
                ennemiScript.Death();
            }
        }
    }


    private void Rotation(float angle)
    { 
        parent.transform.Rotate(parent.transform.forward,angle); 
    }
    
}
