using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Assets.Scripts;




public class DialogueController : MonoBehaviour
{

    public InputActionsController inputActionsController;
    public FatherDisappearingBehavior fatherDisappearingBehavior;

    

    public DialogueUI dialogueUI;

    public DialogueModel dialogueModel;

    

    void Start()
    {
        fatherDisappearingBehavior = FindAnyObjectByType<FatherDisappearingBehavior>();
        inputActionsController = FindAnyObjectByType<InputActionsController>();


        if (dialogueUI == null)
        {
            dialogueUI = FindAnyObjectByType<DialogueUI>();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Girl"))
        {
            StartDialogueCoroutine();
        }
    }


    void StartDialogueCoroutine()
    {
        inputActionsController.DisableInputActions();
        StartCoroutine(SwitchDialogueAutomatically());
    }

    

    

    IEnumerator SwitchDialogueAutomatically()
    {

        int interludeIndex = PlayerPrefs.GetInt("CurrentInterlude");
        

        while (dialogueModel.dialogueIndex < dialogueModel.dialogueGroups[interludeIndex].dialogues.Count)
        {
            
            switch (dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].character)
            {
                case Character.DAUGHTER: 
                    dialogueUI.ChangeDaughterDialogue(dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].text,
                    dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].imageWidth,
                    dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].imageHeight);
                    break;
                case Character.FATHER: 
                    dialogueUI.ChangeFatherDialogue(dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].text,
                    dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].imageWidth,
                    dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].imageHeight);
                    break;

            }
            dialogueModel.dialogueIndex++;

            if (dialogueModel.dialogueIndex == dialogueModel.dialogueGroups[interludeIndex].dialogues.Count)
            {
                fatherDisappearingBehavior.DestroyFather();
                dialogueUI.ClearDialogue();
                inputActionsController.EnableGirlInterludeMovements();
                StopCoroutine(SwitchDialogueAutomatically());
                yield break;
                
            }
            else
            {
                yield return new WaitForSeconds(dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].seconds);

            }
    
            
            
        }
        
    }

    public void SwitchDialogueManually()
    {
        
    }






}