using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using FMOD;
using FMODUnity;


public class MainMenuButtonBehavior : MenuButtonAbstractUI
{


    [SerializeField] private Color hoverColor = Color.white;

    private Color originalColor;
    

    void Start()
    {
        //preserve the label's scene color for the unhover state.
        originalColor = buttonText.color; 

    }

    //switch the label color and keep the shared hover sound.
    public override void OnHover()
    {
        SetToHoverColor();
        base.OnHover();
    }

    //restore the saved label color when the pointer leaves.
    public override void OnUnhover()
    {
        SetToOriginalColor();
        base.OnUnhover();
    }

    //apply the configured highlight color.
    void SetToHoverColor()
    {
        buttonText.color = hoverColor;
    }

    //restore the color captured when this component started.
    void SetToOriginalColor()
    {
        buttonText.color = originalColor;
    }

}