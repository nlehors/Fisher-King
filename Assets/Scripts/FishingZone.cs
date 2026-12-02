using System;
using UnityEngine;

public class FishingZone : MonoBehaviour
{
    public int fishingZoneColorType;
    public float deactivationTimer;
    public int numberOfUtilisationUsed;
    public bool isActive = true;
    
    public FishingManager fishingManager;

    private void Start()
    {
        fishingManager = GetComponentInParent<FishingManager>();
    }

    public void Update()
    {
        gameObject.GetComponent<SpriteRenderer>().enabled = isActive;
        gameObject.GetComponent<CircleCollider2D>().enabled = isActive;
        gameObject.transform.GetChild(0).gameObject.SetActive(isActive);
        
        if (numberOfUtilisationUsed >= fishingManager.FishZoneNumberOfUse && isActive)
        {
            isActive = false;
            deactivationTimer = fishingManager.fishingZoneCooldown;
        }

        if (!isActive)
        {
            deactivationTimer -= Time.deltaTime;
            
            if (deactivationTimer <= 0)
            {
                numberOfUtilisationUsed = 0;
                isActive = true;
            }
        }
    }
}

