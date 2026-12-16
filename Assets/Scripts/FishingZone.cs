using System;
using UnityEngine;

public class FishingZone : MonoBehaviour
{
    public int fishingZoneColorType;
    public float deactivationTimer;
    public int numberOfUtilisationUsed;
    public bool isActive = true;
    
    public FishingManager fishingManager;

    Vector3 originalScale;

    private void Start()
    {
        fishingManager = GetComponentInParent<FishingManager>();

        originalScale = new Vector3(transform.localScale.x, transform.localScale.x,transform.localScale.z);
    }

    public void Update()
    {
        gameObject.GetComponent<SpriteRenderer>().enabled = isActive;
        gameObject.GetComponent<CircleCollider2D>().enabled = isActive;
        gameObject.transform.GetChild(0).gameObject.SetActive(isActive);
        
        if (numberOfUtilisationUsed >= fishingManager.FishZoneNumberOfUse + fishingManager.fishingUpgradeLevelsDico["lowTide"] && isActive)
        {
            isActive = false;
            deactivationTimer = fishingManager.fishingZoneCooldown;
        }

        if (!isActive)
        {
            deactivationTimer -= Time.deltaTime *
                                 fishingManager.reelBonusList[fishingManager.fishingUpgradeLevelsDico["reel"]];
            
            if (deactivationTimer <= 0)
            {
                numberOfUtilisationUsed = 0;
                isActive = true;
            }
        }

        transform.localScale =
            new Vector3(
                originalScale.x * fishingManager.turbulenceBonusList[fishingManager.fishingUpgradeLevelsDico["turbulence"]],
                originalScale.y * fishingManager.turbulenceBonusList[fishingManager.fishingUpgradeLevelsDico["turbulence"]],
                originalScale.z);
    }
}

