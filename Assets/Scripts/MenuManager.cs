using UnityEngine;

using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public string gameSceneName = "Main";
    public string CollectionSceneName;
    public string MainMenuSceneName = "MainMenu";

    public GameManager gameManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    
    public void LoadCollection()
    {
        SceneManager.LoadScene(CollectionSceneName);
    }
    
    public void ReturnToMenu()
    {
        SceneManager.LoadScene(MainMenuSceneName);
    }

    public void Save()
    {
        gameManager.SaveTheGame();
    }
    
    public void Quit()
    {
        Debug.Log("so long");
        Application.Quit();
    }
}
