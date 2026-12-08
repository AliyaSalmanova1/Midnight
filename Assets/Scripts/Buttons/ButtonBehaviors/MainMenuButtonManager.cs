using UnityEngine;
using FMODUnity;


public class MainMenuButtonManager : MenuButtonAbstractManager
{




    [SerializeField] protected GameObject mainMenuCanvas;





    [SerializeField] protected SaveSystem saveSystem;


    //fill any missing references before showing the default screen.
    void Start()
    {
        //resolve scene changes at runtime when no scene switcher is assigned.
        if (!sceneSwitchManager)
        {
            sceneSwitchManager = FindAnyObjectByType<SceneSwitchManager>();
        }
        //the menu also needs save data to reset or continue a run.
        if (!saveSystem)
        {
            saveSystem = FindAnyObjectByType<SaveSystem>();
        }

        OpenMainMenu();

    }

    //reset the old run before handing off to the intro scene.
    public override void StartNewGame()
    {
        saveSystem.ResetGameStats();
        PlayOnClickSound();
        sceneSwitchManager.StartInterlude();
        
    }

    //continue through the same interlude used to start a new run.
    public override void ContinueGame()
    {
        PlayOnClickSound();
        sceneSwitchManager.StartInterlude();
    }

    //return to the main panel after closing the other menu panels.
    public virtual void OpenMainMenu()
    {
        DisableAllCanvases();
        ClickNewCanvasButton(mainMenuCanvas);
    }

    //keep only the selected panel open.
    public override void ClickNewCanvasButton(GameObject canvasToOpen)
    {
        PlayOnClickSound();
        DisableAllCanvases();
        canvasToOpen.SetActive(true);
        
    }

    //the main menu owns all three panels, so close each one before switching.
    public override void DisableAllCanvases()
    {
        mainMenuCanvas.SetActive(false);
        volumeCanvas.SetActive(false);
        creditsCanvas.SetActive(false);
    }




}