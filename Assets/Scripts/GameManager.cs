using UnityEngine;

using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using Random = UnityEngine.Random;

using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public Player player;

    //ennemi management
    [Header("ennemi management")]
    public List<GameObject> ennemiList = new List<GameObject>();
    
    public Ennemi crawlerPrefab;
    public Ennemi spitterPrefab;
    public Ennemi chargerPrefab;
    
    public Ennemi eliteCrawlerPrefab;
    public Ennemi eliteSpitterPrefab;
    public Ennemi eliteChargerPrefab;
    
    public Ennemi Boss1Prefab;
    
    public int numberOfEnnemiKilled;
    
    public bool isBossKilled;
    bool isBossAlive;
    
    public float waveIntervalTime;
    
    public int waveNumber;
    int waveNumberMemory = -1;
    
    Vector2 ennemiSpawningRadius;

    public int lastWaveNumber;
    
    public float ennemiDespawnRadius;
    
    public Dictionary<string, List<int>> wavesData = new Dictionary<string, List<int>>
    {
        {"ennemiNumber",       new List<int>{3 ,10,15,25,35,50,60,70,80,90,50}},
        {"interval",           new List<int>{15,15,10,10,10,10,10,10,10,10,15}},
        {"numberOfEnnemiTypes",new List<int>{1 ,1 ,1 ,2 ,2 ,2 ,3 ,3 ,3 ,3 ,3 }},
        {"numberOfElite1",     new List<int>{0 ,0 ,1 ,0 ,0 ,1 ,0 ,2 ,0 ,0 ,1 }},
        {"numberOfElite2",     new List<int>{0 ,0 ,0 ,0 ,0 ,1 ,0 ,1 ,2 ,0 ,1 }},
        {"numberOfElite3",     new List<int>{0 ,0 ,0 ,0 ,0 ,0 ,0 ,0 ,0 ,1 ,1 }},
    };
    
    [Space(20f)]
    public TMP_Text moneyDisplay;
    
    public TMP_Text timeOfRunDisplay;
    
    float timeOfRun;

    public FishingManager fishingManager;

    public Camera mainCamera;

    public SaveManager saveManager;

    public NewShopManager shopManager;
    
    public GameObject endOfRunUI;
    public TMP_Text winOrLose;

    string secondsDisplay;
    string minutesDisplay;

    public GameObject pauseUi;
    
    InputAction pauseButton = InputSystem.actions.FindAction("Pause");

    public float lifeScalingFactor;
    public float damageScalingFactor;
    public float speedScalingFactor;
    
    //fonctions
    void Start()
    {
        pauseUi.SetActive(false);
        
        endOfRunUI.SetActive(false);

        ennemiSpawningRadius = new Vector2((float)Screen.width / (float)Screen.height * mainCamera.orthographicSize, mainCamera.orthographicSize);
    }
    
    void Update()
    {
        moneyDisplay.text = "Money : " + player.money;
        
        timeOfRun += Time.deltaTime;
        
        CleanTimeDisplay();
        
        EnnemiSpawnPatern();

        if (isBossKilled)
        {
            EndOfRun();
        }

        if (waveNumber < lastWaveNumber)
        {
            waveNumber = (int)timeOfRun / (int)waveIntervalTime;
        }

        if (pauseButton.IsPressed())
        {
            Pause();
        }
    }
    
    void SpawnEnnemi(Ennemi ennemiPrefab, Vector3 spawnPosition)
    {
        ennemiList.Add(Instantiate(ennemiPrefab.gameObject, spawnPosition, Quaternion.identity));
        ennemiList[ennemiList.Count-1].transform.SetParent(transform);

        ennemiList[ennemiList.Count-1].GetComponent<Ennemi>().ennemiLife/* <- nom de valeur probablement incorrect, à remplacer*/*=lifeScalingFactor*waveNumber+1;
        ennemiList[ennemiList.Count-1].GetComponent<Ennemi>().ennemiContactDamage/* <- nom de valeur probablement incorrect, à remplacer*/*=damageScalingFactor*waveNumber+1;
        ennemiList[ennemiList.Count-1].GetComponent<Ennemi>().ennemiSpeed/* <- nom de valeur probablement incorrect, à remplacer*/*=speedScalingFactor*waveNumber+1;
    }

    void EnnemiSpawnPatern()
    {
        if ((int)timeOfRun % waveIntervalTime == 0 && waveNumber > waveNumberMemory)
        {
            for (int i = 0; i < wavesData["numberOfElite1"][waveNumber]; i++)
            {
                EnnemiSpawnPlacement(eliteCrawlerPrefab);
            }
            for (int i = 0; i < wavesData["numberOfElite2"][waveNumber]; i++)
            {
                EnnemiSpawnPlacement(eliteSpitterPrefab);
            }
            for (int i = 0; i < wavesData["numberOfElite3"][waveNumber]; i++)
            {
                EnnemiSpawnPlacement(eliteChargerPrefab);
            }
            
            if (waveNumber == lastWaveNumber)
            {
                EnnemiSpawnPlacement(Boss1Prefab);
            }

            waveNumberMemory = waveNumber;
            
            shopManager.ShopActivateFromAnywhere();
            shopManager.rerollPrice = shopManager.baseRerollPrice;
        }
        
        if ((int)timeOfRun % wavesData["interval"][waveNumber] == 0 || (int)timeOfRun % waveIntervalTime == 0)
        {
            if (ennemiList.Count < wavesData["ennemiNumber"][waveNumber])
            {
                for (int i = 0; i < wavesData["ennemiNumber"][waveNumber] - ennemiList.Count; i++)
                {
                    Ennemi ennemiToSpawn = null;
                    switch (Random.Range(1,wavesData["numberOfEnnemiTypes"][waveNumber]+1))
                    {
                        case 1:
                            ennemiToSpawn = crawlerPrefab;
                            break;
                        case 2:
                            ennemiToSpawn = spitterPrefab;
                            break;
                        case 3:
                            ennemiToSpawn = chargerPrefab;
                            break;
                    }
                    
                    EnnemiSpawnPlacement(ennemiToSpawn);
                }
                
            }
            //else
            //{
            //    for (int i = 1; i < wavesData["numberOfEnnemiTypes"][waveNumber]; i++)
            //    {
            //        Ennemi ennemiToSpawn = null;
            //        switch (i)
            //        {
            //            case 1:
            //                ennemiToSpawn = crawlerPrefab;Debug.Log("hop là");
            //                break;
            //            case 2:
            //                ennemiToSpawn = spitterPrefab;Debug.Log("hop là");
            //                break;
            //            case 3:
            //                ennemiToSpawn = chargerPrefab;Debug.Log("hop là");
            //                break;
            //        }
            //
            //        EnnemiSpawnPlacement(ennemiToSpawn);
            //    }
            //}
        }
    }

    public void EnnemiSpawnPlacement(Ennemi ennemiToSpawn)
    {
        switch (Random.Range(1,5))
        {
            case 1: //up
                SpawnEnnemi(ennemiToSpawn, new Vector3(Random.Range(-ennemiSpawningRadius.x, ennemiSpawningRadius.x) + player.transform.position.x, ennemiSpawningRadius.y + ennemiToSpawn.ennemiSize.y + player.transform.position.y, 0));
                break;
            case 2: //down
                SpawnEnnemi(ennemiToSpawn, new Vector3(Random.Range(-ennemiSpawningRadius.x, ennemiSpawningRadius.x) + player.transform.position.x, -ennemiSpawningRadius.y - ennemiToSpawn.ennemiSize.y + player.transform.position.y, 0));
                break;
            case 3: //left
                SpawnEnnemi(ennemiToSpawn, new Vector3(-ennemiSpawningRadius.x - ennemiToSpawn.ennemiSize.x + player.transform.position.x, Random.Range(-ennemiSpawningRadius.y, ennemiSpawningRadius.y) + player.transform.position.y, 0));
                break;
            case 4: //right
                SpawnEnnemi(ennemiToSpawn, new Vector3(ennemiSpawningRadius.x + ennemiToSpawn.ennemiSize.x + player.transform.position.x, Random.Range(-ennemiSpawningRadius.y, ennemiSpawningRadius.y) + player.transform.position.y, 0));
                break;
        }
    }

    public void NukeMe(GameObject ennemi)
    {
        ennemiList.Remove(ennemi);
        numberOfEnnemiKilled++;
    }
    
    public void SaveTheGame()
    {
        saveManager.saveGameTime += timeOfRun;
        saveManager.saveEnnemiKilled += numberOfEnnemiKilled;
        saveManager.saveNumberOfGame++;
        if (isBossKilled)
        {
            saveManager.saveNumberOfwin++;
        }

        foreach (int fishedFish in fishingManager.gottenFishList)
        {
            saveManager.saveFishCollection[fishedFish] = true;
        }
        
        SaveSystem.SaveData(saveManager);
    }

    public void EndOfRun()
    {
        Time.timeScale = 0;
        
        if (isBossKilled)
        {
            winOrLose.text = "You Won !";
        }
        else
        {
            winOrLose.text = "You Lost";
        }
        endOfRunUI.SetActive(true);
    }

    public void CleanTimeDisplay()
    {
        secondsDisplay = "" + (int)timeOfRun % 60;
        if (secondsDisplay.Length == 1)
        {
            secondsDisplay = "0" + secondsDisplay;
        }

        minutesDisplay = "" + (int)timeOfRun / 60;
        if (minutesDisplay.Length == 1)
        {
            minutesDisplay = "0" + minutesDisplay;
        }
        
        timeOfRunDisplay.text = minutesDisplay + ":" + secondsDisplay;
    }

    public void Pause()
    {
        Time.timeScale = 0;
        
        pauseUi.SetActive(true);
    }
    
    public void EndPause()
    {
        Time.timeScale = 1;
        
        pauseUi.SetActive(false);
    }
}

//[Verse 1]
//Somebody once told me the world is gonna roll me
//I ain't the sharpest tool in the shed
//She was looking kind of dumb with her finger and her thumb
//In the shape of an "L" on her forehead
//
//[Pre-Chorus]
//Well, the years start comin' and they don't stop comin'
//Fed to the rules and I hit the ground runnin'
//Didn't make sense not to live for fun
//Your brain gets smart but your head gets dumb
//So much to do, so much to see
//So what's wrong with taking the backstreets?
//You'll never know if you don't go
//You'll never shine if you don't glow
//
//[Chorus]
//Hey now, you're an all star
//Get your game on, go play
//Hey now, you're a rock star
//Get the show on, get paid
//(And all that glitters is gold)
//Only shootin' stars break the mold
//
//[Verse 2]
//It's a cool place, and they say it gets colder
//You're bundled up now, wait 'til you get older
//But the meteor men beg to differ
//Judging by the hole in the satellite picture
//The ice we skate is gettin' pretty thin
//The water's gettin' warm so you might as well swim
//My world's on fire, how 'bout yours?
//That's the way I like it and I'll never get bored
//You might also like
//Family Matters
//Drake
//Big Foot (A Cappella)
//Nicki Minaj
//Demons
//Doja Cat
//[Chorus]
//Hey now, you're an all star
//Get your game on, go play
//Hey now, you're a rock star
//Get the show on, get paid
//(All that glitters is gold)
//Only shootin' stars break the mold
//
//[Interlude]
//Go for the moon
//G-g-g-go for the moon
//Go for the moon
//Go-go-go for the moon
//
//[Chorus]
//Hey now, you're an all star
//Get your game on, go play
//Hey now, you're a rock star
//Get the show on, get paid
//(And all that glitters is gold)
//Only shooting stars
//
//[Bridge]
//Somebody once asked, "Could I spare some change for gas?
//I need to get myself away from this place"
//I said, "Yep, what a concept
//I could use a little fuel myself and we could all use a little change"
//[Pre-Chorus]
//Well, the years start comin' and they don't stop comin'
//Fed to the rules and I hit the ground runnin'
//Didn't make sense not to live for fun
//Your brain gets smart but your head gets dumb
//So much to do, so much to see
//So what's wrong with taking the backstreets?
//You'll never know if you don't go (Go)
//You'll never shine if you don't glow
//
//[Chorus]
//Hey now, you're an all star
//Get your game on, go play
//Hey now, you're a rock star
//Get the show on, get paid
//(And all that glitters is gold)
//Only shootin' stars break the mold
//
//[Outro]
//(And all that glitters is gold)
//Only shootin' stars break the mold


//shrek is love, shrek is life