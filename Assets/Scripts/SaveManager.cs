using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public float saveGameTime;
    public int saveEnnemiKilled;
    public int saveNumberOfGame;
    public int saveNumberOfwin;
    
    public float saveVolume;

    public bool[] saveFishCollection = new bool[48];
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChargeTheGame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void ChargeTheGame()
    {
        SaveData data = SaveSystem.LoadPlayer();
        
        saveGameTime = data.gameTime;
        saveEnnemiKilled = data.ennemiKilled;
        saveNumberOfGame = data.numberOfGame;
        saveNumberOfwin = data.numberOfwin;
        
        saveVolume = data.volume;
        
        saveFishCollection = data.fishCollection;
    }
    
    public void EraseSave()
    {
        SaveSystem.DestroySave();
        
        saveGameTime = 0;
        saveEnnemiKilled = 0;
        saveNumberOfGame = 0;
        saveNumberOfwin = 0;
        
        saveVolume = 0;
        
        saveFishCollection = new bool[48];
        
        SaveSystem.SaveData(this);
    }
}
