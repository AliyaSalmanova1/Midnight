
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


    //hide both speakers so no old line is left on screen
    public void ClearDialogue()
    {
        daughterDialogueText.text = "";
        fatherDialogueText.text = "";
        daughterDialogueWrapper.enabled = false;
        fatherDialogueWrapper.enabled = false;
    }

    public void ChangeDaughterDialogue(string text, float imageWidth, float imageHeight)
    {
        //only one speaker's text and wrapper should be visible at a time
        daughterDialogueText.text = text;
        fatherDialogueText.text = "";
       //the wrapper now sizes itself from the rendered text instead of fixed dimensions

       //rebuild first so the wrapper uses the text's current size
       LayoutRebuilder.ForceRebuildLayoutImmediate(daughterDialogueText.GetComponent<RectTransform>());
        RectTransform rectTransform = daughterDialogueText.GetComponent<RectTransform>();
        float textWidth = rectTransform.rect.width;
        float textHeight = rectTransform.rect.height + 10;
        Debug.Log("Daughter dialogue text size: " + textWidth + "x" + textHeight);
        daughterDialogueWrapper.rectTransform.sizeDelta = new Vector2(textWidth, textHeight);
        daughterDialogueWrapper.enabled = true;
        fatherDialogueWrapper.enabled = false;

        
    }
    
    public void ChangeFatherDialogue(string text, float imageWidth, float imageHeight)
    {
        //clear the other speaker before laying out this line
        fatherDialogueText.text = text;
        daughterDialogueText.text = "";
        //the rendered text determines the wrapper size rather than the supplied dimensions
        fatherDialogueWrapper.enabled = true;
        daughterDialogueWrapper.enabled = false;
        LayoutRebuilder.ForceRebuildLayoutImmediate(fatherDialogueText.GetComponent<RectTransform>());
        RectTransform rectTransform = fatherDialogueText.GetComponent<RectTransform>();
        //add a little room so the wrapper doesn't sit tight against the text
        float textWidth = rectTransform.rect.width;
        float textHeight = rectTransform.rect.height + 10;
        fatherDialogueWrapper.rectTransform.sizeDelta = new Vector2(textWidth, textHeight);
        Debug.Log("Father dialogue text size: " + textWidth + "x" + textHeight);
    }
}