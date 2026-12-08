using UnityEngine;
using TMPro;


public class PauseMenuButtonUI : MenuButtonAbstractUI
{




    void Start()
    {


    }

    //pause buttons keep the shared hover sound without changing label color.
    public override void OnHover()
    {

        base.OnHover();
    }

    //forward the callback so the shared unhover hook stays in the chain.
    public override void OnUnhover()
    {
        base.OnUnhover();
    }

}