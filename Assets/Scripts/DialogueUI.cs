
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
       // daughterDialogueText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, imageWidth);
        //daughterDialogueText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, imageHeight);

        LayoutRebuilder.ForceRebuildLayoutImmediate(daughterDialogueText.GetComponent<RectTransform>());
        RectTransform rectTransform = daughterDialogueText.GetComponent<RectTransform>();
        float textWidth = rectTransform.rect.width;
        float textHeight = rectTransform.rect.height + 10;
        Debug.Log("Daughter dialogue text size: " + textWidth + "x" + textHeight);
        daughterDialogueWrapper.rectTransform.sizeDelta = new Vector2(textWidth, textHeight);
        daughterDialogueWrapper.enabled = true;
        fatherDialogueWrapper.enabled = false;
        //daughterDialogueWrapper.rectTransform.sizeDelta = new Vector2(imageWidth, imageHeight);

        
    }
    
    public void ChangeFatherDialogue(string text, float imageWidth, float imageHeight)
    {
        fatherDialogueText.text = text;
        daughterDialogueText.text = "";
        //fatherDialogueText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, imageWidth);
        //fatherDialogueText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, imageHeight);
        fatherDialogueWrapper.enabled = true;
        daughterDialogueWrapper.enabled = false;
        LayoutRebuilder.ForceRebuildLayoutImmediate(fatherDialogueText.GetComponent<RectTransform>());
        RectTransform rectTransform = fatherDialogueText.GetComponent<RectTransform>();
        float textWidth = rectTransform.rect.width;
        float textHeight = rectTransform.rect.height + 10;
        fatherDialogueWrapper.rectTransform.sizeDelta = new Vector2(textWidth, textHeight);
        Debug.Log("Father dialogue text size: " + textWidth + "x" + textHeight);
    }
}