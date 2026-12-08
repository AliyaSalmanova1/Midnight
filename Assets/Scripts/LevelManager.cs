using System.Collections;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;
using Assets.Scripts;


public class LevelManager : MonoBehaviour
{
    public MiniLevelManager miniLevelManager;


    public int currentLevel = 0;



    public SceneSwitchManager sceneSwitchManager;

    public FlyingGameplayStarter flyingGameplayStarter;





    public LevelUI levelUI;

    
    void Start()
    {
        //fill any scene references that were left empty in the inspector
        if (!levelUI)
        {
            levelUI = FindAnyObjectByType<LevelUI>();
        }
        if (!sceneSwitchManager)
        {
            sceneSwitchManager = FindAnyObjectByType<SceneSwitchManager>();
        }

        if (!flyingGameplayStarter)
        {
            flyingGameplayStarter = FindAnyObjectByType<FlyingGameplayStarter>();
        }
        

        

        //mini-level timers only run during the flying part of a level
        if (SceneManager.GetActiveScene().name == Config.config.flyingGameplayScene)
        {
            //pick the matching weather manager and turn the others off first
            miniLevelManager.StopAllMiniLevelCoroutines();
            levelUI.UpdateLevelUI();

            WeatherSystemConfig weatherSystemConfig = FindAnyObjectByType<WeatherSystemConfig>();

            foreach (var manager in weatherSystemConfig.weatherSystemManagers)
            {
                manager.gameObject.SetActive(false);
            }

            weatherSystemConfig.weatherSystemManagers[PlayerPrefs.GetInt("CurrentLevel", 0)].gameObject.SetActive(true);



          
            //the first mini-level begins as soon as the flying scene is ready
            StartCoroutine(miniLevelManager.StartMiniLevelTimeCount());
        }
        Debug.Log(SceneManager.GetActiveScene().name);
        
    }






    public void IncrementLevel()
    {
        //level indexes are stored in playerprefs and advance after a full level
        int level = PlayerPrefs.GetInt("CurrentLevel");

        

        level++;


        levelUI.UpdateLevelUI();
        

        PlayerPrefs.SetInt("CurrentLevel", level);
    }

    public void IncrementInterlude()
    {
        //keep the config object and saved progression in sync
        Config.config.currentInterlude++;
        PlayerPrefs.SetInt("CurrentInterlude", Config.config.currentInterlude);
    }


    
}