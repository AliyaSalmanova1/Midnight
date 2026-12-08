using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Assets.Scripts;



public class HealthSystem : MonoBehaviour
{
    public float playerHealth = 1f;


    public Slider healthSlider;

    public SceneSwitchManager sceneSwitchManager;

    public PlayerFallBehavior playerFallBehavior;
    

    public MiniLevelManager miniLevelManager;

    void Start()
    {
        //the mini-level manager may not be assigned in every scene
        if (!miniLevelManager)
        {
            miniLevelManager = FindAnyObjectByType<MiniLevelManager>();
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("WeatherObstacle"))
        {
            //a hit chips away at health; reaching zero starts the fall transition
            playerHealth -= .1f;
            healthSlider.value = playerHealth;

            if (playerHealth <= 0)
            {
                //stop the current round before the player starts falling
                miniLevelManager.StopAllMiniLevelCoroutines();

  
                playerFallBehavior.StartPlayerFall(() =>
                {

                    
                    sceneSwitchManager.StartFlyingGameplay();
                });
            }
        }
    }

    public void ResetHealth()
    {
        //restore both the value and the visible slider
        playerHealth = 1f;
        healthSlider.value = playerHealth;
    }

    public IEnumerator SlideHealthBarToMax()
    {
        //use the break duration configured for the current mini-level
        float duration = Config.config.levels[PlayerPrefs.GetInt("CurrentLevel", 0)].miniLevels[PlayerPrefs.GetInt("CurrentMiniLevel", 0)].intervalAfter;

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            //ease the remaining gap instead of jumping to full health
            healthSlider.value += Mathf.Lerp(healthSlider.value, 1f, Mathf.Clamp01(elapsedTime/ duration));
            
            yield return null;
        }
        ResetHealth();
    }



}