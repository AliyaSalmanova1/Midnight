using System;
using UnityEngine;
using Assets.Scripts;

public class FlyingGameplayStarter : MonoBehaviour
{

    public SceneSwitchManager sceneSwitchManager;

    public LevelManager levelManager;

    public event Action OnFlyingLevelStart;


    

    void Start()
    {
        //find scene references when they haven't been wired in the inspector
        sceneSwitchManager = FindAnyObjectByType<SceneSwitchManager>();

        if (!levelManager)
        {
            levelManager = FindAnyObjectByType<LevelManager>();
        }

    }



    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Girl"))
        {
            //the final interlude returns to the menu; otherwise continue into flight
            int currentInterludeIndex = PlayerPrefs.GetInt("CurrentInterlude");

            if (currentInterludeIndex == Config.config.maxInterludeIndex)
            {
                sceneSwitchManager.GoToMainMenu();
            }
            else
            {
                currentInterludeIndex++;
                PlayerPrefs.SetInt("CurrentInterlude", currentInterludeIndex);
                sceneSwitchManager.StartFlyingGameplay(); 
            }
                
        }
    }
}
