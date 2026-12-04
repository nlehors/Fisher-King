using System.Collections.Generic;
using UnityEngine;
using TMPro;

using Unity.Mathematics;
using UnityEngine.UI;

public class EncyclopediaManager : MonoBehaviour
{
    public SaveManager saveManager;
    public BullshitFishCollection fishEncyclopedy;
    
    public TMP_Text completionPourcentageText;

    public TMP_Text gameTimeDisplay;
    public TMP_Text ennemiKilledDisplay;
    public TMP_Text numberOfGameDisplay;
    public TMP_Text numberOfWinDisplay;
    
    public TMP_Text pageDisplay;
    
    public List<GameObject> fishPanelList = new List<GameObject>();

    public GameObject previousButton;
    public GameObject nextButton;

    public int page;

    public string fishNotFishedText;
    
    void Start()
    {
        completionPourcentageText.text = (int)CompletionCalCulculation() + "%";

        gameTimeDisplay.text = (int)saveManager.saveGameTime / 3600 + ":" + math.round((int)saveManager.saveGameTime / 60) % 60;
        ennemiKilledDisplay.text = saveManager.saveEnnemiKilled + "";
        numberOfGameDisplay.text = saveManager.saveNumberOfGame + "";
        numberOfWinDisplay.text = saveManager.saveNumberOfwin + "";
    }

    void Update()
    {
        previousButton.SetActive(page != 0);
        nextButton.SetActive(page != 3);

        pageDisplay.text = page + 1 + "";

        for (int i = 0; i < fishPanelList.Count; i++)
        {
            fishPanelList[i].GetComponentInChildren<RawImage>().texture = fishEncyclopedy.fishImagesList[i + page * fishPanelList.Count];
            
            TMP_Text[] textList = fishPanelList[i].GetComponentsInChildren<TMP_Text>();
            
            if (saveManager.saveFishCollection[i + page * fishPanelList.Count])
            {
                fishPanelList[i].GetComponentInChildren<RawImage>().color = new Color(1, 1, 1, 1);
                //fishPanelList[i].GetComponentInChildren<TMP_Text>().text = fishEncyclopedy.fishNameList[i + page * fishPanelList.Count];
                textList[0].text = fishEncyclopedy.fishNameList[i + page * fishPanelList.Count];
                textList[1].text = fishEncyclopedy.fishSourceNameList[fishEncyclopedy.FishDictionary["fishSource"][i + page * fishPanelList.Count]];
                textList[1].text = fishEncyclopedy.fishBuffNameList[fishEncyclopedy.FishDictionary["fishStatBuffed"][i + page * fishPanelList.Count]];
                textList[1].text = fishEncyclopedy.fishRarityNameList[fishEncyclopedy.FishDictionary["fishRarity"][i + page * fishPanelList.Count]];
            }
            else
            {
                fishPanelList[i].GetComponentInChildren<RawImage>().color = new Color(0, 0, 0, 1);
                //fishPanelList[i].GetComponentInChildren<TMP_Text>().text = fishNotFishedText;
                textList[0].text = fishNotFishedText;
                textList[1].text = fishNotFishedText;
                textList[2].text = fishNotFishedText;
                textList[3].text = fishNotFishedText;
            }
        }
    }

    float CompletionCalCulculation()
    {
        float pourcentage = 0;
        
        foreach (bool fish in saveManager.saveFishCollection)
        {
            if (fish)
            {
                pourcentage += 100 / saveManager.saveFishCollection.Length;
            }
        }

        return pourcentage;
    }

    public void ChangePage(int numberOfPageTochange)
    {
        page += numberOfPageTochange;
    }
}
