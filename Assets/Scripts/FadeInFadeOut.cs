
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class FadeInFadeOut : MonoBehaviour
{


    [SerializeField] private GameObject loadingScreen;
    
    public Volume volume; 

    private float elapsedTime = 0f;
    private float duration = 0.5f;

    Vignette vignette;

    void Start()
    {
        //the scene's volume profile holds the vignette used for transitions
        volume = FindFirstObjectByType<Volume>();


        volume.profile.TryGet<Vignette>(out var vignetteTemp);
        vignette = vignetteTemp;

        vignette.intensity.overrideState = true;

        StartCoroutine(VignetteOpen());
    }

  

  

    public void CloseVignette()
    {
        //restart the fade from the beginning if another transition is running
        elapsedTime = 0f;
        StopAllCoroutines();
        StartCoroutine(VignetteClose());

        
    }

    public IEnumerator VignetteClose()
    {
        
        vignette.intensity.overrideState = true;
        vignette.active = true;
        elapsedTime = 0f;
        vignette.intensity.value = 0f;

        //unscaled time keeps the transition moving even if gameplay is paused
        while (elapsedTime < duration)
        {
            Debug.Log("Vignette closing: " + vignette.intensity.value);
            elapsedTime += Time.unscaledDeltaTime;
            vignette.intensity.value = Mathf.Lerp(0f, 1f, Mathf.Clamp01(elapsedTime / duration));

            yield return null;
        }
        vignette.intensity.value = 1f;

        
    }

    public IEnumerator VignetteClose(Action callback)
    {
        //this overload runs the scene change after the screen is fully covered
        vignette.intensity.overrideState = true;
        vignette.active = true;
        elapsedTime = 0f;
        vignette.intensity.value = 0f;

        while (elapsedTime < duration)
        {
            Debug.Log("Vignette closing: " + vignette.intensity.value);
            elapsedTime += Time.unscaledDeltaTime;
            vignette.intensity.value = Mathf.Lerp(0f, 1f, Mathf.Clamp01(elapsedTime / duration));

            yield return null;
        }
        vignette.intensity.value = 1f;

        callback?.Invoke();

        
    }

    public IEnumerator VignetteOpenAsync()
    {

        //stopping a new enumerator won't stop an older fade; stop all coroutines if it needs replacing

        loadingScreen.SetActive(true);

        AsyncOperation operation = SceneManager.LoadSceneAsync("LoadingScreen");

        vignette.intensity.overrideState = true;
        vignette.active = true;
        elapsedTime = 0f;
        vignette.intensity.value = 1f;

        while (!operation.isDone)
        {
            elapsedTime += Time.unscaledDeltaTime;

            Debug.Log("Vignette opening: " + vignette.intensity.value);
            vignette.intensity.value = Mathf.Lerp(1f, 0f, Mathf.Clamp01(elapsedTime / duration));
            yield return null;
        }

        vignette.intensity.value = 0f;
        loadingScreen.SetActive(false);

    }


    public IEnumerator VignetteOpen()
    {

        //start fully covered, then lower the vignette until the scene is visible
        //this fade can be cancelled by stopping this component's coroutines

        vignette.intensity.overrideState = true;
        vignette.active = true;
        elapsedTime = 0f;
        vignette.intensity.value = 1f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            Debug.Log("Vignette opening: " + vignette.intensity.value);
            vignette.intensity.value = Mathf.Lerp(1f, 0f, Mathf.Clamp01(elapsedTime / duration));
            yield return null;
        }

        vignette.intensity.value = 0f;

    }
}