using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelingUp : MonoBehaviour
{
    public int level = 0;
    public float xpToLevelUp = 10;
    public float xpCount = 0;

    [SerializeField] private GameObject uiUpgrade;
    [SerializeField] private Image xpBar;
    
    private Player player;
    private bool canUpgrade = false;

    int randomButton1;
    int randomButton2;
    int randomButton3;

    //public TMP_Text button1;
    //public TMP_Text button2;
    //public TMP_Text button3;

    public BullshitFishCollection fishEncyclopedy;
    
    public List<GameObject> buttonList = new List<GameObject>();
    public List<TMP_Text> bonusIndicatorsList = new List<TMP_Text>();
    public List<TMP_Text> malusIndicatorsList = new List<TMP_Text>();
    
    List<int> indexMadness = new List<int>
    {
        0,1,2,3,4,5,6,7
    };
    
    public int weaponMaxLevel;
    
    List<int> randomButtonList = new List<int>{0,0,0};
    
    List<string> fishingUpgradeList = new List<string>
    {
        "nausea",
        "tangle",
        "turbulence",
        "bobber",
        
        "reel",
        "lowTide",
        "bigBait",
        "thunderStorm",
    };
    
    List<string> fUpNameList = new List<string>
    {
        "Nausea",
        "Tangle",
        "Turbulence",
        "Bobber",
        
        "Reel",
        "Low tide",
        "Big bait",
        "thunderstorm",
    };
    
    List<string> fUpBonusList = new List<string>
    {
        "Staying in a Fishing Zone grants money over time",
        "A minigame finish deals damage to all ennemis on the screen",
        "Fishing Zones are bigger",
        "Staying in a fishing zone grants temporary buffs until the player leaves it",
        
        "Fishing Zones regenerate faster",
        "Fishing Zones have a higher number of fish",
        "Fish grant more Money when caught",
        "Fish grant more Stats bonus when caught",
    };
    
    List<string> fUpMalusList = new List<string>
    {
        "The minigame move around th screen while you fish",
        "The minigame button input change",
        "The minigame goal shrinks and expands",
        "The minigame goal moves around",
        
        "The minigame pointer moves faster",
        "=)",
        "The minigame requires more successes to catch a fish",
        "The minigame misses do damage to the player",
    };
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Xp"))
        {
            Destroy(other.gameObject);
            xpCount++;
            if (xpCount >= xpToLevelUp)
            {
                level++;
                xpCount -= xpToLevelUp;
                IncreaseXpToLvlUp();
                canUpgrade = true;
            }
        }
    }

    void Start()
    {
        player = GetComponent<Player>();
        uiUpgrade.SetActive(false);
    }
    
    void Update()
    {
        xpBar.fillAmount = xpCount / xpToLevelUp;

        if (canUpgrade)
        {
            canUpgrade = false;

            //randomButton2 = Random.Range(1, playerScript.statsDico.Count - 1);
            //randomButton3 = Random.Range(randomButton2 + 1, playerScript.statsDico.Count);
            //randomButton1 = Random.Range(0, randomButton2);
            //
            //buttonList[0].GetComponentInChildren<TMP_Text>().text = fishEncyclopedy.buffTextList[randomButton1];
            //buttonList[1].GetComponentInChildren<TMP_Text>().text = fishEncyclopedy.buffTextList[randomButton2];
            //buttonList[2].GetComponentInChildren<TMP_Text>().text = fishEncyclopedy.buffTextList[randomButton3];
            
            UpgradeMenuActivation();
        }
    }

    void UpgradeMenuActivation()
    {
        Time.timeScale = 0;
        uiUpgrade.SetActive(true);
        
        List<int> indexMadnessInst = new List<int>();
        
        foreach (int progIsPain in indexMadness)
        {
            indexMadnessInst.Add(progIsPain);
        }
        
        for (int i = 0; i < randomButtonList.Count; i++)
        {
            if (indexMadnessInst.Count > 0)
            {
                randomButtonList[i] = indexMadnessInst[Random.Range(0, indexMadnessInst.Count)];
                indexMadnessInst.Remove(randomButtonList[i]);
            }
            else
            {
                randomButtonList[i] = -1;
            }

            if (randomButtonList[i] != -1)
            {
                buttonList[i].GetComponentInChildren<TMP_Text>().text = fUpNameList[randomButtonList[i]];
                bonusIndicatorsList[i].text = fUpBonusList[randomButtonList[i]];
                malusIndicatorsList[i].text = fUpMalusList[randomButtonList[i]];
            }
            else
            {
                buttonList[i].GetComponentInChildren<TMP_Text>().text = "out of stocks";
                bonusIndicatorsList[i].text = "like";
                malusIndicatorsList[i].text = "wtf";
            }
        }
    }

    void UpgradeMenuDesactivation()
    {
        Time.timeScale = 1;
        uiUpgrade.SetActive(false);
    }

    public void Button(int buttonIndex)
    {
        if (randomButtonList[buttonIndex] != -1)
        {
            player.fishingManager.fishingUpgradeLevelsDico[fishingUpgradeList[randomButtonList[buttonIndex]]]++;

            if (player.fishingManager.fishingUpgradeLevelsDico[fishingUpgradeList[randomButtonList[buttonIndex]]] >=
                weaponMaxLevel)
            {
                indexMadness.Remove(randomButtonList[buttonIndex]);
            }
        }
        UpgradeMenuDesactivation();
    }

    void IncreaseXpToLvlUp()
    {
        if (level < 5) xpToLevelUp *= 2;
        else if (level == 5) xpToLevelUp = 300;
        else if (level > 5) xpToLevelUp += 100;
    }
    
    
    
}


//So many times we rise and fall
//After awhile it's good and all together
//Together
//So many times we rise and fall
//Wondering if we'll find it all together
//Together
//
//Baby, but all the nights and days we spent together
//(Together)
//It's so easy to forget how to surrender
//But nothing's ever stopped
//Music and lines
//Rhythm and melodies
//
//(Take us to the top)
//So many nights
//So many memories
//Music and lines
//Rhythm and melodies
//(But nothing's ever stopped)
//So many nights
//So many memories
//
//So many times we rise and fall
//After awhile it's good and all together
//Together
//So many ways to lose it all
//Livin' with future, we won't have to give up
//Together
//Baby, but all the nights and days we spent together
//Together
//
//It's so easy to forget how to surrender
//But nothing's ever stopped
//Music and lines
//Rhythm and melodies
//(Take us to the top)
//So many nights
//So many memories
//Music and lines
//Rhythm and melodies
//(But nothing's ever stopped)
//
//So many nights
//So many memories
//But nothing's ever stopped
//Take us to the top
//But nothing's ever stopped
//Music and lines
//Rhythm and melodies
//(Take us to the top)
//
//So many nights
//So many memories
//Music and lines
//Rhythm and melodies
//(But nothing's ever stopped)
//So many nights
//So many memories
//Music and lines
//Rhythm and melodies
//(Take us to the top)
//
//So many nights
//So many memories
//Music and lines
//Rhythm and melodies
//(But nothing's ever stopped)
//So many nights
//So many memories