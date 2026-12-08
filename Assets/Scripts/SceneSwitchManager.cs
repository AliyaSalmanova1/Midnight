
using UnityEngine;
using UnityEngine.SceneManagement; 
using Assets.Scripts;


public class SceneSwitchManager : MonoBehaviour
{

    public FadeInFadeOut fadeInFadeOut;

    

    void Start()
    {
        //find the fade controller if the scene did not wire it up
        if (fadeInFadeOut == null)
        {
            fadeInFadeOut = FindAnyObjectByType<FadeInFadeOut>();
        }
    }

    
    public void StartInterlude()
    {
        //fade first so the scene change doesn't happen in the middle of the screen
        Debug.Log("in start interlude");
        fadeInFadeOut.StartCoroutine(fadeInFadeOut.VignetteClose(() => SceneManager.LoadScene(Config.config.interludeScene)));
        
    }

    public void StartFlyingGameplay()
    {
        //use the same fade for the handoff into flying gameplay
        Debug.Log("in start flying gameplay");

        fadeInFadeOut.StartCoroutine(fadeInFadeOut.VignetteClose(() => SceneManager.LoadScene(Config.config.flyingGameplayScene)));
    }

    public void GoToMainMenu()
    {
        //return to the menu only after the screen is covered
        fadeInFadeOut.StartCoroutine(fadeInFadeOut.VignetteClose(() => SceneManager.LoadScene(Config.config.mainmenuScene)));
    }



    public void ExitGame()
    {
        //close the game after the transition finishes
        fadeInFadeOut.StartCoroutine(fadeInFadeOut.VignetteClose(() => CloseGame()));
 
    }

    public void CloseGame()
    {
        #if UNITY_EDITOR
        //stop play mode in the editor instead of quitting the editor itself
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        //standalone builds can quit directly
        Application.Quit();
        #endif
    }


}