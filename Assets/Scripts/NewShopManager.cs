using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using TMPro;
using UnityEngine.InputSystem.HID;
using UnityEngine.UI;

public class NewShopManager : MonoBehaviour
{
    public GameObject shopUI;
    
    public GameObject openShopUI;

    public Player player;

    public bool shopActive;
    GameObject activeShop;
    
    InputAction callShop = InputSystem.actions.FindAction("CallShop");
    
    public List<GameObject> buttonList = new List<GameObject>();
    public List<TMP_Text> costIndicatorsList = new List<TMP_Text>();
    
    List<bool> buttonWasUsedList = new List<bool> { false, false, false };
    
    List<int> randomButtonList = new List<int>{ 0, 0, 0 };
    
    public Dictionary <string,float> weaponsDico = new Dictionary <string,float> {
        { "katana", 0 },
        { "harpoonGun", 0 },
        { "dynamite", 0 }, 
        { "fishingNet", 0 },
        
        { "molotov", 0 },
        { "cutlass", 0 },
        { "flintlock", 0 },
        { "canon", 0 },
        
        { "turret", 0 },
        { "torpedo", 0 },
        { "seaMine", 0 },
        { "propeller", 0 }
    };//si vous changez les noms de ça le jeu explose
    
    public Dictionary <string,List<int>> weaponsSynDico = new Dictionary <string,List<int>> {
        // fisherman, pirate, military, melee, ranged, explosive, precision, splash, hazard
        { "katana", new List<int>    {1,0,0, 1,0,0, 1,0,0}},
        { "harpoonGun", new List<int>{1,0,0, 0,1,0, 1,0,0}},
        { "dynamite", new List<int>  {1,0,0, 0,0,1, 0,1,0}}, 
        { "fishingNet", new List<int>{1,0,0, 1,0,0, 0,0,1}},
        
        { "molotov", new List<int>   {0,1,0, 0,1,0, 1,0,0}},
        { "cutlass", new List<int>   {0,1,0, 0,1,0, 0,1,0}},
        { "flintlock", new List<int> {0,1,0, 0,0,1, 0,0,1}},
        { "canon", new List<int>     {0,1,0, 1,0,0, 0,1,0}},
        
        { "turret", new List<int>    {0,0,1, 0,1,0, 1,0,0}},
        { "torpedo", new List<int>   {0,0,1, 0,0,1, 0,1,0}},
        { "seaMine", new List<int>   {0,0,1 ,0,0,1, 0,0,1}},
        { "propeller", new List<int> {0,0,1, 1,0,0 ,0,0,1}}
    };//si vous changez les noms de ça le jeu explose
    
    Dictionary <string,int> weaponsCostDico = new Dictionary <string,int> {
        { "katana", 1 },
        { "harpoonGun", 2 },
        { "dynamite", 3 }, 
        { "fishingNet", 4 },
        
        { "molotov", 5 },
        { "cutlass", 6 },
        { "flintlock", 7 },
        { "canon", 8 },
        
        { "turret", 9 },
        { "torpedo", 10 },
        { "seaMine", 11 },
        { "propeller", 12 }
    };//si vous changez les noms de ça le jeu explose
    
    List<string> weaponsNames = new List<string>
    {
        "katana",
        "harpoonGun",
        "dynamite",
        "fishingNet",
        
        "molotov",
        "cutlass",
        "flintlock",
        "canon",
        
        "turret",
        "torpedo",
        "seaMine",
        "propeller"
    };
    
    List<string> shopWeaponTextList = new List<string>
    {
        "Katana",
        "Harpoon Gun",
        "Dynamite",
        "Fishing Net",
        
        "Molotov",
        "Cutlass",
        "Flintlock",
        "Canon",
        
        "Turret",
        "Torpedo",
        "SeaMine",
        "Propeller"
    };

    List<int> indexMadness = new List<int>
    {
        0,1,2,3,4,5,6,7,8,9,10,11
    };

    List<int> classLevelList = new List<int>
    {
        // fisherman, pirate, military
        -1,-1,-1,
        
        // melee, ranged, explosive
        -1,-1,-1,
        
        // precision, splash, hazard
        -1,-1,-1,
    };
    
    List<string> classStatSynList = new List<string>
    {
        // fisherman, pirate, military
        "playerCritChance","playerDamageModifier","playerAttackSpeedModifer",
        
        // melee, ranged, explosive
        "playerArmor","playerSpeed","playerAttackAreaSize",
        
        // precision, splash, hazard
        "playerCritDamage","playerKnockback","playerEffectDuration"
    };

    public Dictionary<string,List<int>> classSynBuff = new Dictionary<string,List<int>> {
        // fisherman, pirate, military
        {"playerCritChance",new List<int>{2,5,15,25}},
        {"playerDamageModifier",new List<int>{5,10,20,30}},
        {"playerAttackSpeedModifer",new List<int>{5,15,30,50}},
        
        // melee, ranged, explosive
        {"playerArmor",new List<int>{5,10,15,25}},
        {"playerSpeed",new List<int>{5,15,30,50}},
        {"playerAttackAreaSize",new List<int>{5,10,15,}},
        
        // precision, splash, hazard
        {"playerCritDamage",new List<int>{20,50,100,200}},
        {"playerKnockback",new List<int>{5,10,15,25}},
        {"playerEffectDuration",new List<int>{5,10,30,50}},
    };

    bool poorShaming;
    public GameObject poorShamingDisplay;

    public List<int> buyedWeaponsList = new List<int>();
    public int maxNumberOfWeapons;
    public bool IsMaxNumberOfWeaponsReached;

    public int weaponMaxLevel;

    void Start()
    {
        shopUI.SetActive(false);
        openShopUI.SetActive(false);
    }
    
    void Update()
    {
        //openShopUI.SetActive(player.isOnShop);
        
        /*
        if (shopActive)
        {
            openShopUI.SetActive(false);
        }
        else
        {
            openShopUI.SetActive(Player.isOnShop);
        }

        if (interaction.WasPerformedThisFrame() && Player.isOnShop && !shopActive)
        {
            ShopActivate(Player.zoneWhereIam.gameObject);
        }*/

        if (callShop.WasPerformedThisFrame() && !shopActive)
        {
            shopActive = true;
            ShopActivateFromAnywhere();
        }

        poorShamingDisplay.SetActive(shopActive && poorShaming);
    }

    public void ShopActivateFromAnywhere()//not tested
    {
        List<int> indexMadnessInst = new List<int>();
        
        if (IsMaxNumberOfWeaponsReached)
        {
            foreach (int progIsPain in buyedWeaponsList)
            {
                indexMadnessInst.Add(progIsPain);
            }
        }
        else
        {
            foreach (int progIsPain in indexMadness)
            {
                indexMadnessInst.Add(progIsPain);
            }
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
                buttonList[i].GetComponentInChildren<TMP_Text>().text = shopWeaponTextList[randomButtonList[i]];
                costIndicatorsList[i].text = weaponsCostDico[weaponsNames[randomButtonList[i]]] + "$";
            }
            else
            {
                buttonList[i].GetComponentInChildren<TMP_Text>().text = "nothing";
                costIndicatorsList[i].text = "out of order";
            }

            Time.timeScale = 0;
            shopUI.SetActive(true);
            openShopUI.SetActive(false);
        }
    }
    
    /*
    public void ShopActivate(GameObject shop)
    {
        randomButton1 = Random.Range(0, weaponsDictionary.Count);
        randomButton2 = Random.Range(0, weaponsDictionary.Count);
        //while (randomButton1 == randomButton2)
        //{
        //    randomButton2 = Random.Range(0, weaponsDictionary.Count);
        //}
        randomButton3 = Random.Range(0, weaponsDictionary.Count);
        //while (randomButton1 == randomButton3 | randomButton2 == randomButton3)
        //{
        //    randomButton2 = Random.Range(0, weaponsDictionary.Count);
        //}
            
        button1.text = shopWeaponTextList[randomButton1] + " cost : "+ weaponsCostDictionary[weaponsNames[randomButton1]];
        button2.text = shopWeaponTextList[randomButton2] + " cost : "+ weaponsCostDictionary[weaponsNames[randomButton2]];
        button3.text = shopWeaponTextList[randomButton3] + " cost : "+ weaponsCostDictionary[weaponsNames[randomButton3]];
        
        Time.timeScale = 0;
        shopUI.SetActive(true);
        openShopUI.SetActive(false);
        activeShop = shop;
    }*/
    
    public void ShopDeactivate()
    {
        Time.timeScale = 1;
        
        shopUI.SetActive(false);

        if (!(activeShop == null))
        {
            activeShop.SetActive(false);
            activeShop = null;
        }
        
        player.isOnShop = false;
        
        shopActive = false;

        poorShaming = false;

        buttonWasUsedList = new List<bool> { false, false, false };
    }

    public void BuyingButton(int buttonNumber)
    {
        if (!buttonWasUsedList[buttonNumber] && randomButtonList[buttonNumber] != -1)
        {
            if (player.money >= weaponsCostDico[weaponsNames[randomButtonList[buttonNumber]]])
            {
                weaponsDico[weaponsNames[randomButtonList[buttonNumber]]]++;
                
                player.money -= weaponsCostDico[weaponsNames[randomButtonList[buttonNumber]]];

                costIndicatorsList[buttonNumber].text = "buyed";

                buttonWasUsedList[buttonNumber] = true;
                
                //removing items from the shop
                if (IsMaxNumberOfWeaponsReached)
                {
                    if (weaponsDico[weaponsNames[randomButtonList[buttonNumber]]] >= weaponMaxLevel)
                    {
                        buyedWeaponsList.Remove(randomButtonList[buttonNumber]);
                    }
                }
                else
                {
                    if (weaponsDico[weaponsNames[randomButtonList[buttonNumber]]] == 1)//premier achat d'un item
                    {
                        buyedWeaponsList.Add(randomButtonList[buttonNumber]);
                        
                        for (int i = 0; i < weaponsSynDico[weaponsNames[randomButtonList[buttonNumber]]].Count; i++)
                        {
                            if (weaponsSynDico[weaponsNames[randomButtonList[buttonNumber]]][i] == 1)
                            {
                                classLevelList[i]++;
                                
                                player.statsDico[classStatSynList[i]] += classSynBuff[classStatSynList[i]][classLevelList[i]];
                                
                                if (classLevelList[i] > 0)
                                {
                                    player.statsDico[classStatSynList[i]] -= classSynBuff[classStatSynList[i]][classLevelList[i]-1];
                                }
                            }
                        }
                    }
                    else if (weaponsDico[weaponsNames[randomButtonList[buttonNumber]]] >= weaponMaxLevel)
                    {
                        indexMadness.Remove(randomButtonList[buttonNumber]);
                    }
                }

                if (buyedWeaponsList.Count >= maxNumberOfWeapons)
                {
                    if (!IsMaxNumberOfWeaponsReached)
                    {
                        ShopDeactivate();//je trouverais une vrai solution plus tard
                    }
                    
                    IsMaxNumberOfWeaponsReached = true;
                }
            }
            else
            {
                poorShaming = true;
            }
        }
    }

    public void buttonQuitShop()
    {
        ShopDeactivate();
    }
}

//You walk along the edge of danger
//And it will change you
//Why would you let this voice set in your head
//It is meant to destroy you
//You summon storms
//You play with nature
//Now watch it hurt you
//Why would you want to shape the world in your hands
//You will never make it through
//Catch the fire burning out your soul
//Just make it die or you will turn it all
//To ashes and blood
//To ashes and blood
//You waste your life to gain power
//You shift the game rules
//How does it feel to reach the line that no one ever got to cross?
//Does it make you a god now?
//Every sin will be forgiven
//If you lay down your weapons to the ground
//Catch the fire burning out your soul
//Just make it die or you will fall
//Catch the fire burning out your soul
//Just make it die or you will turn it all
//To ashes and blood
//To ashes and blood
//To ashes and blood
//To ashes and blood
//To ashes and blood
//(hey, hey)
//
//–
//
//Shuriman chant translated from an old prayer to the goddess Jan’ahrem:
//Beyond these walls, the storm's fury grows
//Over land and sea, the storm's fury grows
//But I have nothing to fear!
//For the blue bird is with me
//
//Performed by Woodkid
//Written by Tanguy Destable, Yoann Lemoine, Alex Seaver
//Produced by Tanguy Destable, Alex Seaver, Woodkid 
//Additional Production Support by Hollywood Scoring       
//Mixed by Chris Tabron        
//Mastered by Joe LaPorta at Sterling Sound
//
//Executive Music Producer: Alex Seaver
//Executive in Charge of Music: Maria Egan
//Music Supervision: Riot Games Music Team, Jen Malone, Nicole Weisberg
//Senior Soundtrack Project Manager: Kerianne Pinkstaff
//A&R: Evan Lipschutz, Bob DeBelina