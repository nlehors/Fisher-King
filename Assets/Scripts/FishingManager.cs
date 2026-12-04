using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

using System;
using UnityEngine;

using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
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
    
    public BullshitFishCollection fishEncyclopedy;
    
    public List<int> gottenFishList = new List<int>();

    public int commonChances;
    public int rareChances;
    public int epicChances;
    public int legendaryChances;

    public List<int> GoldLootList = new List<int>();
    
    //public List<Texture> fishImageList = new List<Texture>();
    public GameObject fishImage;

    public int FishZoneNumberOfUse;
    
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
    }

    public void GotAFishInterfaceActivate(int fishIndex)
    {
        Time.timeScale = 0;
        gotAfishUi.SetActive(true);
    }
    
    public void FishInterfaceDeactivate()
    {
        Time.timeScale = 1;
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

        player.playerMoney += GoldLootList[fishRarity];
        
        int fishIndex = (12 * fishRarity) + (3 * fishingZone.fishingZoneColorType) + Random.Range(0, 3);
        
        gottenFishList.Add(fishIndex);
        
        Debug.Log(fishEncyclopedy.FishDictionary["fishStatBuffed"][fishIndex]);
        Debug.Log(fishEncyclopedy.fishBuffNameList.Count);
        
        fishImage.GetComponent<RawImage>().texture = fishEncyclopedy.fishImagesList[fishIndex];
        fishName.text = fishEncyclopedy.fishNameList[fishIndex];
        upgradeText.text = fishEncyclopedy.fishBuffNameList[fishEncyclopedy.FishDictionary["fishStatBuffed"][fishIndex]];
        
        player.playerStatsDictionary[player.upgradeNames[fishEncyclopedy.FishDictionary["fishStatBuffed"][fishIndex]]]++;
        
        GotAFishInterfaceActivate(fishIndex);

        fishingZone.numberOfUtilisationUsed++;
    }
}