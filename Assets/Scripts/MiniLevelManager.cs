using System.Collections;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;
using Assets.Scripts;


public class MiniLevelManager : MonoBehaviour
{
    public LevelManager levelManager;


    public HealthSystem healthSystem;
    public SceneSwitchManager sceneSwitchManager;

    public WeatherSystemConfig weatherSystemConfig;

    public LevelUI levelUI;

    void Start()
    {
        //look up scene managers only when a reference wasn't set in the inspector
        if (!levelManager)
        {
            levelManager = FindAnyObjectByType<LevelManager>();
        }

        if (!sceneSwitchManager)
        {
            sceneSwitchManager = FindAnyObjectByType<SceneSwitchManager>();
        }

        if (!weatherSystemConfig)
        {
            weatherSystemConfig = FindAnyObjectByType<WeatherSystemConfig>();
        }

        if (!levelUI)
        {
            levelUI = FindAnyObjectByType<LevelUI>();
        }
    }

    public void IncrementMiniLevel()
    {
        //playerprefs stores the current mini-level as a zero-based index
        int miniLevel = PlayerPrefs.GetInt("CurrentMiniLevel", 0);

        LevelConfig currentLevel = Config.config.levels[PlayerPrefs.GetInt("CurrentLevel", 0)];

        //once the last mini-level is done, wrap the index and move to the next level
        if (miniLevel >= currentLevel.miniLevels.Count - 1)
        {
            //the new level starts with its first mini-level
            miniLevel = 0;

            PlayerPrefs.SetInt("CurrentMiniLevel", miniLevel);

            levelManager.IncrementLevel();
            sceneSwitchManager.StartInterlude();
            return ;
        }

        miniLevel++;

        //save the next mini-level before starting its timer
        PlayerPrefs.SetInt("CurrentMiniLevel", miniLevel);


        StartCoroutine(StartMiniLevelTimeCount());
        
        
        
    }

    public IEnumerator StartMiniLevelBreakTimeCount()
    {
        //clear the label while weather is being turned off for the break
        levelUI.ClearMiniLevelUI();
        yield return StartCoroutine(weatherSystemConfig.weatherSystemManagers[PlayerPrefs.GetInt("CurrentLevel", 0)].DeactivateWeatherSpawners(Config.config.levels[PlayerPrefs.GetInt("CurrentLevel")].miniLevels[PlayerPrefs.GetInt("CurrentMiniLevel")].weatherSpawnerDeactivationInterval));
   
        //wait out the configured break before moving to the next mini-level
        yield return new WaitForSeconds(Config.config.levels[PlayerPrefs.GetInt("CurrentLevel")].miniLevels[PlayerPrefs.GetInt("CurrentMiniLevel")].intervalAfter);
        
        
        IncrementMiniLevel();
        
        
    }

    

    public IEnumerator StartMiniLevelTimeCount()
    {
        //show which section is active before starting its weather
        levelUI.UpdateMiniLevelUI();

        MiniLevelConfig currentMiniLevel = Config.config.levels[PlayerPrefs.GetInt("CurrentLevel")].miniLevels[PlayerPrefs.GetInt("CurrentMiniLevel")];

        float weatherActionIntervalMin = currentMiniLevel.weatherActionIntervalMin;
        float weatherActionIntervalMax = currentMiniLevel.weatherActionIntervalMax;
        float weatherActionLeftSpeed = currentMiniLevel.weatherActionLeftSpeed;
        float weatherActionFallSpeed = currentMiniLevel.weatherActionFallSpeed;
        float weatherSpawnerActivationInterval = currentMiniLevel.weatherSpawnerActivationInterval;   
        //pass this mini-level's timings and speeds to its weather manager
        StartCoroutine(weatherSystemConfig.weatherSystemManagers[PlayerPrefs.GetInt("CurrentLevel", 0)].GetComponent<WeatherSystemManager>().ActivateWeatherSpawners(
            weatherSpawnerActivationInterval,
            weatherActionIntervalMin,
            weatherActionIntervalMax,
            weatherActionLeftSpeed,
            weatherActionFallSpeed));
        yield return new WaitForSeconds(currentMiniLevel.duration);
        
        //close the round and refill health while the weather is inactive
        StartCoroutine(StartMiniLevelBreakTimeCount());
        healthSystem.StartCoroutine(healthSystem.SlideHealthBarToMax());
        
        
    }

    public void StopAllMiniLevelCoroutines()
    {
        //used when the round ends early, such as when health reaches zero
        StopAllCoroutines();
    }
}
