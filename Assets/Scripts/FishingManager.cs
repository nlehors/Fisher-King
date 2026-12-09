using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Random = UnityEngine.Random;

public class FishingManager : MonoBehaviour
{
    public GameObject fishingUI;
    public FishingController fishingController;
    
    [SerializeField] private List<FishData> fishDataList;

    public Player player;

    public GameObject gotAfishUi;

    public TMP_Text upgradeText;
    public TMP_Text fishName;

    public float fishingZoneCooldown;
    
    GameObject activeFishingZone;
    
    public BullshitFishCollection fish;
    
    public List<int> gottenFishList = new List<int>();

    public int commonChances;
    public int rareChances;
    public int epicChances;
    public int legendaryChances;

    public List<int> GoldLootList = new List<int>();
    
    //public List<Texture> fishImageList = new List<Texture>();
    public GameObject fishImage;

    public int FishZoneNumberOfUse;

    public float fishingInterfaceTimeOnScreen;
    float fishingInterfaceTimer;
    
    private void Start()
    {
        gotAfishUi.SetActive(false);
    }

    void Update()
    {
        fishingUI.SetActive(player.isOnFishingZone);
        if (player.isOnFishingZone)
        {
            fishingController.QTE(player.zoneWhereIam.gameObject.GetComponent<FishingZone>());
        }
        else
        {
            fishingController.Restart();
        }
        
        if (gotAfishUi.activeInHierarchy)
        {
            fishingInterfaceTimer -= Time.deltaTime;
        }

        if (fishingInterfaceTimer < 0)
        {
            FishInterfaceDeactivate();
        }
    }

    public void GotAFishInterfaceActivate(int fishIndex)
    {
        gotAfishUi.SetActive(true);
        
        fishingInterfaceTimer = fishingInterfaceTimeOnScreen;
    }
    
    public void FishInterfaceDeactivate()
    {
        gotAfishUi.SetActive(false);
    }

    public void FishingSucess(FishingZone fishingZone)
    {
        int fishRarity = Random.Range(1, commonChances + rareChances + epicChances + legendaryChances + 1);

        if (fishRarity < commonChances)
        {
            fishRarity = 0;
            
        }
        else if (fishRarity < commonChances + rareChances)
        {
            fishRarity = 1;
        }
        else if (fishRarity < commonChances + rareChances + epicChances)
        {
            fishRarity = 2;
        }
        else if (fishRarity < commonChances + rareChances + epicChances + legendaryChances)
        {
            fishRarity = 3;
        }
        else
        {
            Debug.Log("bizarre : " + fishRarity);
        }
        int fishIndex = (12 * fishRarity) + (3 * fishingZone.fishingZoneColorType) + Random.Range(0, 3);
        
        player.money += GoldLootList[fishRarity];
        
        player.statsDico[fish.upgradeNames[fish.dictionary["fishStatBuffed"][fishIndex]]] +=
            fish.buffStrenghtByRarity[fish.upgradeNames[fish.dictionary["fishStatBuffed"][fishIndex]]][fishRarity];
        
        gottenFishList.Add(fishIndex);
        
        fishImage.GetComponent<RawImage>().texture = fish.imagesList[fishIndex];
        fishName.text = fish.nameList[fishIndex];
        upgradeText.text = fish.buffTextList[fish.dictionary["fishStatBuffed"][fishIndex]];
        
        GotAFishInterfaceActivate(fishIndex);

        fishingZone.numberOfUtilisationUsed++;
    }
}