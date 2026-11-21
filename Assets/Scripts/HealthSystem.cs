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
        if (!miniLevelManager)
        {
            miniLevelManager = FindAnyObjectByType<MiniLevelManager>();
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("WeatherObstacle"))
        {

            playerHealth -= .1f;
            healthSlider.value = playerHealth;

            if (playerHealth <= 0)
            {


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
        playerHealth = 1f;
        healthSlider.value = playerHealth;
    }

    public IEnumerator SlideHealthBarToMax()
    {
        float duration = Config.config.levels[PlayerPrefs.GetInt("CurrentLevel", 0)].miniLevels[PlayerPrefs.GetInt("CurrentMiniLevel", 0)].intervalAfter;

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            healthSlider.value += Mathf.Lerp(healthSlider.value, 1f, Mathf.Clamp01(elapsedTime/ duration));
            
            yield return null;
        }
        ResetHealth();
    }



}