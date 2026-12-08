using UnityEngine;
using TMPro;
using FMODUnity;


public abstract class MenuButtonAbstractUI : MonoBehaviour
{

    [SerializeField] public TMP_Text buttonText;


    public EventReference uiHoverSound; 

    void Start()
    {

    }

    //play the shared hover sound so subclasses can add their own visual feedback.
    public virtual void OnHover()
    {
       
        PlayOnHoverSound();
    }

    //subclasses can reset any hover visuals here.
    public virtual void OnUnhover()
    {
        
    }

    //route hover audio through one helper for every menu button.
    void PlayOnHoverSound()
    {
        RuntimeManager.PlayOneShot(uiHoverSound);
    }

}