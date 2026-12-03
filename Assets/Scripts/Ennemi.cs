using System;
using Unity.VisualScripting;
using UnityEngine;

public class Ennemi : MonoBehaviour
{
    public float ennemiSpeed;
    public float ennemiLife;
    public float ennemiContactDamage;

    public GameObject xpPrefab;
    
    public GameManager gameManager;

    public bool doItTurn;
    public bool lookRight;

    public Vector2 ennemiSize;

    public bool dropMoney;
    public int moneyLoot;
    
    void Start()
    {
        gameManager = GetComponentInParent<GameManager>();
    }

    void Update()
    {
        GoThere(gameManager.player.transform.position,ennemiSpeed);

        if (doItTurn)
        {
            if (lookRight)
            {
                transform.localScale = new Vector3(-Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                transform.localScale = new Vector3(Math.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }
        
        if ( new Vector2(transform.position.x - gameManager.player.transform.position.x, transform.position.y - gameManager.player.transform.position.y).magnitude > gameManager.ennemiDespawnRadius)
        {
            Despawn();
        }
    }

    void GoThere(Vector3 target, float speed)
    {
        Vector2 vector = new Vector2(target.x - transform.position.x, target.y - transform.position.y);

        vector = Vector2.Normalize(vector) * speed * Time.deltaTime;

        transform.position += new Vector3(vector.x, vector.y, 0);

        lookRight = doItTurn && vector.x > 0;
    }

    void Despawn()
    {
        gameManager.ennemiList.Remove(gameObject);
        Destroy(gameObject);
    }

    public virtual void Death()
    {
        gameManager.numberOfEnnemiKilled++;

        if (dropMoney)
        {
            gameManager.player.playerMoney += moneyLoot;
        }
        
        Instantiate(xpPrefab,transform.position,transform.rotation); //j'ai ajouté un truc pour que ça spawn aux pos de l'ennemi
        gameManager.NukeMe(gameObject);
        Destroy(gameObject);
    }
}