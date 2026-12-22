using UnityEngine;
using System.Collections.Generic;
using UnityEditor;

public class TorpedoBullet : BulletParent
{
    
    [SerializeField]public List<GameObject> miniBulletList = new List<GameObject>();
    
    
  [HideInInspector] public bool canIrradiate;
  [HideInInspector]public float radDuration;
  [HideInInspector]public int radDamage;
  
  private bool hasSplit = false;
  private bool splitDone = false;

    private void FixedUpdate()
    {
        //Debug.Log(weaponScript != null);
        if (!hasSplit)
        {
            Move(transform);
        }
        else
        {
            if (splitDone) return;
            splitDone = true;
            
            this.GetComponent<SpriteRenderer>().enabled = false;
            this.GetComponent<Collider2D>().enabled = false;
            
            foreach (GameObject minibullet in miniBulletList)
            {
                if (minibullet != null)
                {
                    minibullet.SetActive(true);
                    if (minibullet.GetComponentInChildren<BulletParent>() != null)
                    {
                        minibullet.GetComponentInChildren<BulletParent>().weaponScript = this.weaponScript;
                    }

                    if (minibullet.GetComponentInChildren<TorpedoSchrapnell>() != null)
                    {
                        minibullet.GetComponentInChildren<TorpedoSchrapnell>().canIrradiate = canIrradiate;
                        minibullet.GetComponentInChildren<TorpedoSchrapnell>().radDuration = radDuration;
                        minibullet.GetComponentInChildren<TorpedoSchrapnell>().radDamage = radDamage;
                    }
                }
            }
        }
    }

    public override void TriggerEnter(Collider2D collision)
    {
        // à modif après manger pour que ça déclenche le hasSplit une fois l'ennemi touché puis que ça détruise
        if (!hasSplit)
        {
            if (collision.CompareTag("Ennemi"))
            {
                Ennemi ennemiScript = collision.GetComponent<Ennemi>();
        
                weaponScript.Damage(ennemiScript);
        
                if (ennemiScript.ennemiLife <= 0)
                {
                    ennemiScript.Death();
                }

                hasSplit = true;
            }
        }
        //else
        //{
        //    if (collision.CompareTag("Ennemi"))
        //    {
        //        Ennemi ennemiScript = collision.GetComponent<Ennemi>();
        //
        //        weaponScript.Damage(ennemiScript);
        //
        //        if (ennemiScript.ennemiLife <= 0)
        //        {
        //            ennemiScript.Death();
        //        }
        //        Destroy(gameObject);
        //    }
        //}
    }
}
