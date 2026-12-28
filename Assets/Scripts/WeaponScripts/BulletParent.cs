using System.Collections.Generic;
using UnityEngine;

public class BulletParent : MonoBehaviour
{
    public WeaponParent weaponScript;
    public float lifeTime = 10f;


    [SerializeField]protected float bulletSpeed = 1f;
    protected Vector3 dirVector;


    protected Player player;

    private Vector3 originalScale;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalScale = transform.localScale;
        Setup();
    }

    // Update is called once per frame
  
    void OnTriggerEnter2D(Collider2D collision)
    {
       TriggerEnter(collision);
    }

    public virtual void Setup()
    {
        player = FindAnyObjectByType<Player>();
        Destroy(gameObject,lifeTime);
    }

    public virtual void TriggerEnter(Collider2D collision)
    {
        if (collision.CompareTag("Ennemi"))
        {
            Ennemi ennemiScript = collision.GetComponent<Ennemi>();
        
            weaponScript.Damage(ennemiScript);
            ennemiScript.timerKB = weaponScript.knockbackTimer;
            ennemiScript.ApplyKnockback(transform.position,weaponScript.knockbackForce + player.statsDico["playerKnockback"]);
            if (ennemiScript.ennemiLife <= 0)
            {
                ennemiScript.Death();
            }
            Destroy(gameObject);
        }
    }
    
    // ReSharper disable Unity.PerformanceAnalysis
    public virtual void Shoot(Vector3 target)
    {
        if (player == null) player = FindAnyObjectByType<Player>();
        dirVector = new Vector2(target.x - transform.position.x, target.y - transform.position.y);
        dirVector = Vector2.Normalize(dirVector) * (bulletSpeed * player.statsDico["playerSpeed"]);
        //print(dirVector);
    }

    public void Move(Transform target)
    {
        target.position += new Vector3(dirVector.x,dirVector.y,0) * Time.deltaTime;
    }

    public void ChangeDirectionToRandom(Transform target, float range)
    {
        Vector3 tempPos = new Vector3(Random.Range(-range, range), Random.Range(-range, range),0);
        transform.position = target.position + Vector3.ClampMagnitude(tempPos, range);
    }
    
}
