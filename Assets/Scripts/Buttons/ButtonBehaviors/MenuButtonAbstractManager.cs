using UnityEngine;
using FMODUnity;


public class MenuButtonAbstractManager : MonoBehaviour
{
    [SerializeField] protected EventReference uiClickSound; 

    [SerializeField] protected SceneSwitchManager sceneSwitchManager;


    [SerializeField] protected GameObject volumeCanvas;

    [SerializeField] protected GameObject creditsCanvas;


    //use a scene-level fallback when the inspector reference is empty.
    void Start()
    {
        if (!sceneSwitchManager)
        {
            sceneSwitchManager = FindAnyObjectByType<SceneSwitchManager>();
        }
    }

    //start the intro flow after giving the click some audio feedback.
    public virtual void StartNewGame()
    {
        PlayOnClickSound();
        sceneSwitchManager.StartInterlude();
    }

    //keep click feedback here while the continue flow is still pending.
    public virtual void ContinueGame()
    {
        PlayOnClickSound();
    }

    //open the requested panel; menu-specific managers can close other panels first.
    public virtual void ClickNewCanvasButton(GameObject canvasToOpen)
    {
        PlayOnClickSound();
        
  
        canvasToOpen.SetActive(true);
        
    }

    //close the shared settings panels.
    public virtual void DisableAllCanvases()
    {
        
        volumeCanvas.SetActive(false);
        creditsCanvas.SetActive(false);
    }

    //leave through the scene manager so the platform-specific exit stays centralized.
    public void ExitGame()
    {
        PlayOnClickSound();
        sceneSwitchManager.ExitGame();
    }

    //keep all menu click sounds on the same event.
    protected void PlayOnClickSound()
    {
        RuntimeManager.PlayOneShot(uiClickSound);
    }

}