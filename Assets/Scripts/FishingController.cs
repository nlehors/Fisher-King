using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class FishingController : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public RectTransform SafeZoneRectTransform;
    public float shrinkFactor;
    public float moveSpeed;
    public GameObject fishingUI;
    public FishingManager fishingManager;
    public Transform spawnPosition;

    public int numberOfSteps;
    public int numberOfErrorsAllowed;
    int numberOfErrors;
    
    public float bufferTime;
    float bufferTimeLeft;
    
    Vector3 targetPosition;
    private int successCount;
    
    public Player player;
    
    InputAction interaction = InputSystem.actions.FindAction("Interaction");

    private List<InputAction> interactionList = new List<InputAction>
    {
        InputSystem.actions.FindAction("Interaction"),
        InputSystem.actions.FindAction("Interaction 2"),
        InputSystem.actions.FindAction("Interaction 3"),
        InputSystem.actions.FindAction("Interaction 4"),
    };
    
    List<float> thunderStormLevelStrenghtList = new List<float>
    {
        0,10,20,30
    };
    
    List<float> reelLevelStrenghtList = new List<float>
    {
        1,1.25f,1.5f,2f
    };
    
    void Start()
    {
        Restart();
    }
    
   public void QTE (FishingZone fishingZone)
    {
        //mouvement
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPosition,
            moveSpeed * reelLevelStrenghtList[fishingManager.fishingUpgradeLevelsDico["reel"]] * Time.deltaTime);
        
        if (Vector3.Distance(transform.localPosition, pointA.localPosition) < 1f) 
        {
            targetPosition = pointB.localPosition;
        }
        else if (Vector3.Distance(transform.localPosition, pointB.localPosition) < 1f) 
        {
            targetPosition = pointA.localPosition;
        }
        //mouvement
        
        bufferTimeLeft -= Time.deltaTime;
        if (bufferTimeLeft < 0)
        {
            if (interactionList[fishingManager.inputIndex].WasReleasedThisDynamicUpdate())
            {
                bufferTimeLeft = bufferTime;
            
                if (RectTransformUtility.RectangleContainsScreenPoint(SafeZoneRectTransform, transform.position, null))
                {
                    if (successCount <= numberOfSteps)
                    {
                        SafeZoneRectTransform.localScale = new Vector3(SafeZoneRectTransform.localScale.x*shrinkFactor,
                            SafeZoneRectTransform.localScale.y, SafeZoneRectTransform.localScale.z);
                    }
                    
                    successCount++;
                    
                    SafeZoneRectTransform.GetComponent<Animation>().Play("qte success");

                    fishingManager.inputIndex =
                        Random.Range(0, fishingManager.fishingUpgradeLevelsDico["tangle"] + 1);
                }
                else
                {
                    numberOfErrors++;

                    if (numberOfErrors >= numberOfErrorsAllowed)
                    {
                        fishingUI.SetActive(false);
                        player.isFishing = false;
                        Restart();
                    }
                
                    SafeZoneRectTransform.GetComponent<Animation>().Play("qte fail");

                    if (fishingManager.fishingUpgradeLevelsDico["thunderStorm"] > 0)
                    {
                        player.PlayerTakeDamage(thunderStormLevelStrenghtList[fishingManager.fishingUpgradeLevelsDico["thunderStorm"]]);
                    }
                }

                if (successCount >= numberOfSteps + fishingManager.fishingUpgradeLevelsDico["bigBait"])
                {
                    fishingManager.FishingSucess(fishingZone);
                
                    fishingUI.SetActive(false);
                    player.isFishing = false;
                    Restart();
                }
            }
        }
    }
    
    public void Restart()
    {
        transform.localPosition = spawnPosition.localPosition;
        targetPosition = pointB.localPosition;

        numberOfErrors = 0;
        successCount = 0;
        
        SafeZoneRectTransform.localScale = new Vector3(1, SafeZoneRectTransform.localScale.y, SafeZoneRectTransform.localScale.z);
    }
}

//[Intro]
//Life could be a dream
//Life could be a dream
//Doo doo doo doo, sh-boom
//
//[Chorus]
//Life could be a dream (Sh-boom)
//If I could take you up in paradise up above (Sh-boom)
//If you would tell me I'm the only one that you love
//Life could be a dream, sweetheart
//Hello, hello again, sh-boom and hopin' we'll meet again, boom (Ba-boom)
//
//[Refrain]
//Day dong da ding-dong
//A-lang-da-lang-da-lang
//Ah, woah, woah, bip
//Ah bi-ba-do-da-dip, woah
//
//[Verse]
//Life could be a dream (Sh-boom)
//If only all my precious plans would come true (Sh-boom)
//If you would let me spend my whole life lovin' you
//Life could be a dream, sweetheart
//(Doo doo doo doo, sh-boom)
//
//[Bridge]
//Every time I look at you
//Something is on my mind
//If you do what I want you to
//Baby, we'd be so fine
//You might also like
//The Tortured Poets Department
//Taylor Swift
//loml
//Taylor Swift
//thanK you aIMee
//Taylor Swift
//[Chorus]
//Oh, life could be a dream, sh-boom
//If I could take you up in paradise up above, sh-boom
//You'd tell me, darlin', I'm the only one that you love
//Life could be a dream, sweetheart
//Hello, hello again, sh-boom and hope we'll meet again, boom (Ba-boom)
//
//[Refrain]
//Day dong da ding-dong
//Sha-lang-a-la-lang-a-la-lang-a-la-lang-a-la
//Woah, woah, bip
//Ah bo da do da dip, woah
//
//[Bridge]
//Life could be a dream
//Life could be a dream, sweetheart
//(Doo doo doo doo, sh-boom)
//(Doo doo doo doo, sh-boom)
//(Doo doo doo doo, sh-boom)
//(Doo doo doo doo, sh-boom)
//(Doo doo doo doo, sh-boom)
//(Doo doo doo doo, sh-boom)
//(Doo doo doo doo, sh-boom)
//
//[Chorus]
//Woah, life could be a dream, sh-boom
//If I could take you up in paradise up above, sh-boom
//You'd tell me, darlin', I'm the only one that you love
//Life could be a dream, sweetheart
//Hello, hello again, sh-boom and hope we'll meet again, boom (Ba-boom)
//[Outro]
//Day dong da ding-dong
//A-lang-a-la-lang-a-la-lang-a-la-lang-a-la
//Woah, woah, bip
//Ah bo da do da dip, woah
//Life could be a dream, life could be a dream
//Do do do do, sh-boom