using UnityEngine;
using FMODUnity;


public class PauseMenuButtonManager : MenuButtonAbstractManager
{


    [SerializeField] private GameObject pauseMenuCanvas;

    //show the pause panel and stop the game clock.
    void OnOpenPauseMenu()
    {
        Debug.Log("Pause menu opened");
        base.DisableAllCanvases();
        base.ClickNewCanvasButton(pauseMenuCanvas);
        Time.timeScale = 0f;
    }

    //restore normal time before leaving the paused session.
    public void GoToMainMenu()
    {
        PlayOnClickSound();
        Time.timeScale = 1f;
        sceneSwitchManager.GoToMainMenu();
    }

    //close the pause panel and resume gameplay.
    public void ResumeGame()
    {
        PlayOnClickSound();
        base.DisableAllCanvases();
        pauseMenuCanvas.SetActive(false);
        Time.timeScale = 1f;
        
    }
    

    //reopen the pause panel and freeze the game clock.
    public void GoToPauseMenu()
    {
        PlayOnClickSound();
        base.DisableAllCanvases();
        base.ClickNewCanvasButton(pauseMenuCanvas);
        Time.timeScale = 0f;
    }

    //keep the pause panel available while restoring normal game speed.
    public override void DisableAllCanvases()
    {
        base.DisableAllCanvases();
        base.ClickNewCanvasButton(pauseMenuCanvas);
        Time.timeScale = 1f;
    }




}