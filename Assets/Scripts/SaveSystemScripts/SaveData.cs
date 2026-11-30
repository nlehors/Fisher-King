using UnityEngine;

using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public float gameTime;
    public int ennemiKilled;
    public int numberOfGame;
    public int numberOfwin;
    
    public float volume;

    public bool[] fishCollection = new bool[48];

    public SaveData(GameManager gameManager)
    {
        gameTime = gameManager.saveGameTime;
        ennemiKilled = gameManager.saveEnnemiKilled;
        numberOfGame = gameManager.sveNumberOfGame;
        numberOfwin = gameManager.saveNumberOfwin;
        
        volume = gameManager.saveVolume;
        
        fishCollection = gameManager.saveFishCollection;
    }
}
