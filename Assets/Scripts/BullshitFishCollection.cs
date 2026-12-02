using System;
using UnityEngine;
using System.Collections.Generic;

public class BullshitFishCollection : MonoBehaviour
{
    public Dictionary<string, List<int>> FishDictionary = new Dictionary<string, List<int>>
    {
        {"fishIndex",new List<int>
        {
            0 , 1, 2, 3, 4, 5, 6, 7, 8, 9,10,11,
            12,13,14,15,16,17,18,19,20,21,22,23,
            24,25,26,27,28,29,30,31,32,33,34,35,
            36,37,38,39,40,41,42,43,44,45,46,47
        }},
            
        //green 0, red 1, blue 2, yellow 3
        {"fishSource",new List<int>
        {
            0,0,0,1,1,1,2,2,2,3,3,3,
            0,0,0,1,1,1,2,2,2,3,3,3,
            0,0,0,1,1,1,2,2,2,3,3,3,
            0,0,0,1,1,1,2,2,2,3,3,3
        }},
        
        //0"playerMaxHealth",
        //1"playerSpeed",
        //2"playerDamageModifier",
        //3"playerAttackSpeedModifer",
        //4"playerCritChance",
        //5"playerCritDamage",
        //6"playerAttackAreaSize",
        //7"playerKnockback",
        //8"playerRegeneration",
        //9"playerArmor",
        //10"playerEffectDuration",
        //11"playerLuck"
        {"fishStatBuffed",new List<int>
        {
            9,8,0,7,2,5,1,4,3,10,11,6,
            9,8,0,7,2,5,1,4,3,10,11,6,
            9,8,0,7,2,5,1,4,3,10,11,6,
            9,8,0,7,2,5,1,4,3,10,11,6
        }},
        
        //common 0, rare 1, epic 2, legendary 3
        {"fishRarity",new List<int>
        {
            0,0,0,0,0,0,0,0,0,0,0,0,
            1,1,1,1,1,1,1,1,1,1,1,1,
            2,2,2,2,2,2,2,2,2,2,2,2,
            3,3,3,3,3,3,3,3,3,3,3,3
        }},
    };

    public List<string> fishNameList = new List<string>
    {
        "Cat Fish", "Flounder", "Tuna", "Pufferfish", "Lionfish", "piranha", "Flying Fish", "Swordfish", "Tiger Shark", "Grouper", "anglerfish", "Sunfish",
        "Cat Fish RARE", "Flounder RARE", "Tuna RARE", "Pufferfish RARE", "Lionfish RARE", "piranha RARE", "Flying Fish RARE", "Swordfish RARE", "Tiger Shark RARE", "Grouper RARE", "anglerfish RARE", "Sunfish RARE",
        "Cat Fish EPIC", "Flounder EPIC", "Tuna EPIC", "Pufferfish EPIC", "Lionfish EPIC", "piranha EPIC", "Flying Fish EPIC", "Swordfish EPIC", "Tiger Shark EPIC", "Grouper EPIC", "anglerfish EPIC", "Sunfish EPIC",
        "Cat Fish LEGENDARY", "Flounder LEGENDARY", "Tuna LEGENDARY", "Pufferfish LEGENDARY", "Lionfish LEGENDARY", "piranha LEGENDARY", "Flying Fish LEGENDARY", "Swordfish LEGENDARY", "Tiger Shark LEGENDARY", "Grouper LEGENDARY", "anglerfish LEGENDARY", "Sunfish LEGENDARY",
    };
}
