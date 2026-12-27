using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Random = UnityEngine.Random;

public class FishingManager : MonoBehaviour
{
    public GameObject fishingUI;
    public GameObject fishingInterface;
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
    
    public Dictionary <string,int> fishingUpgradeLevelsDico = new Dictionary <string,int> {
        { "nausea", 0 },
        { "tangle", 0 },
        { "turbulence", 0 },
        { "bobber", 0 },
        
        { "reel", 0 },
        { "lowTide", 0 },
        { "bigBait", 0 },
        { "thunderStorm", 0 }
    };//si vous changez les noms de ça le jeu explose

    List<float> nauseaLevelStrenghtList = new List<float>
    {
        0,100,200,500
    };

    List<float> turbulenceLevelStrenghtList = new List<float>
    {
        0,0.1f,0.2f,0.5f
    };

    List<float> bobberLevelStrenghtList = new List<float>
    {
        0,25,50,100
    };
    
    public List<float> reelBonusList = new List<float>
    {
        1,1.25f,1.5f,2f
    };
    
    List<float> bigBaitBonusList = new List<float>
    {
        1,1.5f,1.75f,2f
    };
    
    List<float> thunderstormBonusList = new List<float>
    {
        1,1.5f,2f,2.5f
    };
    
    public List<float> turbulenceBonusList = new List<float>
    {
        1,1.25f,1.5f,2f
    };
    
    public List<float> bobberBonusList = new List<float>
    {
        1,1.10f,1.20f,1.5f
    };

    public List<Transform> nauseaPointList = new List<Transform>(3);
    Vector3 nauseaTargetPosition;
    
    public Transform safeZoneParent;
    
    public float turbulenceScaleMin;
    bool shrinking;

    public int bobberRadius;
    bool goingRight;
    
    public int inputIndex;

    public List<GameObject> inputDisplayList = new List<GameObject>();
    
    private void Start()
    {
        gotAfishUi.SetActive(false);
    }

    void Update()
    {
        fishingUI.SetActive(player.isFishing);
        for (int i = 0; i < inputDisplayList.Count; i++)
        {
            inputDisplayList[i].SetActive(i == inputIndex);
        }
        
        if (player.isFishing)
        {
            fishingController.QTE(player.zoneWhereIam.gameObject.GetComponent<FishingZone>());
            
            Nausea();
            Turbulence();
            Bobber();
        }
        else
        {
            fishingController.Restart();
            SideEffectsReset();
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

    public void FishInterfaceDeactivate()
    {
        gotAfishUi.SetActive(false);
    }

    public void FishingSucess(FishingZone fishingZone)
    {
        int fishRarity = Random.Range(0, commonChances + rareChances + epicChances + legendaryChances);

        if (fishRarity < commonChances)
        {
            fishRarity = 0; //play Common VFX, Money VFX, etc.;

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

        player.money += (int)(GoldLootList[fishRarity] * bigBaitBonusList[fishingUpgradeLevelsDico["bigBait"]]);

        player.statsDico[fish.upgradeNames[fish.dictionary["fishStatBuffed"][fishIndex]]] +=
            fish.buffStrenghtByRarity[fish.upgradeNames[fish.dictionary["fishStatBuffed"][fishIndex]]][fishRarity] *
            thunderstormBonusList[fishingUpgradeLevelsDico["thunderStorm"]];
        
        gottenFishList.Add(fishIndex);
        
        fishImage.GetComponent<RawImage>().texture = fish.imagesList[fishIndex];
        fishName.text = fish.nameList[fishIndex];
        upgradeText.text = fish.buffTextList[fish.dictionary["fishStatBuffed"][fishIndex]];
        
        gotAfishUi.SetActive(true);
        
        fishingInterfaceTimer = fishingInterfaceTimeOnScreen;
        
        fishingZone.numberOfUtilisationUsed++;
    }

    void Nausea()
    {
        fishingInterface.transform.localPosition = Vector3.MoveTowards(fishingInterface.transform.localPosition, nauseaTargetPosition,
            nauseaLevelStrenghtList[fishingUpgradeLevelsDico["nausea"]] * Time.deltaTime);
        
        if (Vector3.Distance(fishingInterface.transform.localPosition, nauseaPointList[0].localPosition) < 0.1f)
        {
            nauseaTargetPosition = nauseaPointList[1].localPosition;
        }
        else if (Vector3.Distance(fishingInterface.transform.localPosition, nauseaPointList[1].localPosition) < 0.1f) 
        {
            nauseaTargetPosition = nauseaPointList[2].localPosition;
        }
        else if (Vector3.Distance(fishingInterface.transform.localPosition, nauseaPointList[2].localPosition) < 0.1f) 
        {
            nauseaTargetPosition = nauseaPointList[0].localPosition;
        }
    }

    void Turbulence()
    {
        if (shrinking)
        {
            if (safeZoneParent.localScale.x >= turbulenceScaleMin)
            {
                safeZoneParent.localScale -= new Vector3(turbulenceLevelStrenghtList[fishingUpgradeLevelsDico["turbulence"]] * Time.deltaTime, 0, 0);
            }
            else
            {
                shrinking = false;
            }
        }
        else
        {
            if (safeZoneParent.localScale.x <= 1)
            {
                safeZoneParent.localScale += new Vector3(turbulenceLevelStrenghtList[fishingUpgradeLevelsDico["turbulence"]] * Time.deltaTime, 0, 0);
            }
            else
            {
                shrinking = true;
            }
        }
    }
    
    void Bobber()
    {
        if (goingRight)
        {
            if (safeZoneParent.localPosition.x <= bobberRadius)
            {
                safeZoneParent.localPosition += new Vector3(bobberLevelStrenghtList[fishingUpgradeLevelsDico["bobber"]] * Time.deltaTime, 0, 0);
            }
            else
            {
                goingRight = false;
            }
        }
        else
        {
            if (safeZoneParent.localPosition.x >= -bobberRadius)
            {
                safeZoneParent.localPosition -= new Vector3(bobberLevelStrenghtList[fishingUpgradeLevelsDico["bobber"]] * Time.deltaTime, 0, 0);
            }
            else
            {
                goingRight = true;
            }
        }
    }
    
    void SideEffectsReset()
    {
        fishingInterface.transform.localPosition = new Vector3(0, 0, 0);
        nauseaTargetPosition = nauseaPointList[Random.Range(0,3)].localPosition;
        
        safeZoneParent.localScale = new Vector3(1, 1, 1);
        shrinking = false;
        
        safeZoneParent.localPosition = new Vector3(0, 0, 0);
    }
}