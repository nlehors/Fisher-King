using UnityEngine;

public class TorpedoSchrapnell : BulletParent
{
    [HideInInspector]public bool canIrradiate = false;
    [HideInInspector]public float radDuration;
    [HideInInspector]public float frequencyDot;
    [HideInInspector]public int radDamage;
    
    private void FixedUpdate()
    {
        transform.localPosition += new Vector3(0, 1, 0) * (bulletSpeed * player.GetComponent<Player>().statsDico["playerSpeed"]) * Time.fixedDeltaTime;
    }

    public override void TriggerEnter(Collider2D collision)
    {
        // à modif après manger pour que ça déclenche le hasSplit une fois l'ennemi touché puis que ça détruise
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();

            if (canIrradiate)
            {
                ennemiScript.Irradiate(radDuration + (radDuration * player.statsDico["playerEffectDuration"]/100),radDamage);
            }
            
            
            
            weaponScript.Damage(ennemiScript);
        
            if (ennemiScript.ennemiLife <= 0)
            {
                ennemiScript.Death();
            }
            Destroy(gameObject);
        }
    }
}
