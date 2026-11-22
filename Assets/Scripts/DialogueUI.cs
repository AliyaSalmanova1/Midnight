
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Assets.Scripts;
using System;





public class DialogueUI : MonoBehaviour
{
    public TMP_Text daughterDialogueText;

    public TMP_Text fatherDialogueText;

    public Image daughterDialogueWrapper;
    public Image fatherDialogueWrapper;


    
    public void ClearDialogue()
    {
        daughterDialogueText.text = "";
        fatherDialogueText.text = "";
        daughterDialogueWrapper.enabled = false;
        fatherDialogueWrapper.enabled = false;
    }

    public void ChangeDaughterDialogue(string text, float imageWidth, float imageHeight)
    {
        daughterDialogueText.text = text;
        fatherDialogueText.text = "";
        daughterDialogueWrapper.enabled = true;
        fatherDialogueWrapper.enabled = false;
        daughterDialogueWrapper.rectTransform.sizeDelta = new Vector2(imageWidth, imageHeight);
    }
    
    public void ChangeFatherDialogue(string text, float imageWidth, float imageHeight)
    {
        fatherDialogueText.text = text;
        daughterDialogueText.text = "";
        fatherDialogueWrapper.enabled = true;
        daughterDialogueWrapper.enabled = false;
        fatherDialogueWrapper.rectTransform.sizeDelta = new Vector2(imageWidth, imageHeight);
    }
}