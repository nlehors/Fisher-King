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

    public SaveData(SaveManager saveManager)
    {
        gameTime = saveManager.saveGameTime;
        ennemiKilled = saveManager.saveEnnemiKilled;
        numberOfGame = saveManager.saveNumberOfGame;
        numberOfwin = saveManager.saveNumberOfwin;
        
        volume = saveManager.saveVolume;
        
        fishCollection = saveManager.saveFishCollection;
    }
}
