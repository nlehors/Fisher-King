using System;
using UnityEngine;

public class FishingZone : MonoBehaviour
{
    public int fishingZoneColorType;
    public float deactivationTimer;
    
    public void Update()
    {
        deactivationTimer -= Time.deltaTime;
        //gameObject.SetActive(deactivationTimer <= 0);
        gameObject.GetComponent<SpriteRenderer>().enabled = deactivationTimer <= 0;
        gameObject.GetComponent<CircleCollider2D>().enabled = deactivationTimer <= 0;
        gameObject.transform.GetChild(0).gameObject.SetActive(deactivationTimer <= 0);
    }
}

