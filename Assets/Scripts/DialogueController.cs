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
        //these references can be filled from the inspector, but find them if they weren't
        fatherDisappearingBehavior = FindAnyObjectByType<FatherDisappearingBehavior>();
        inputActionsController = FindAnyObjectByType<InputActionsController>();


        if (dialogueUI == null)
        {
            dialogueUI = FindAnyObjectByType<DialogueUI>();
        }
    }

    //start the conversation only when the player reaches this trigger
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Girl"))
        {
            StartDialogueCoroutine();
        }
    }


    void StartDialogueCoroutine()
    {
        //lock movement while the lines advance; it gets turned back on at the end
        inputActionsController.DisableInputActions();
        StartCoroutine(SwitchDialogueAutomatically());
    }

    

    

    IEnumerator SwitchDialogueAutomatically()
    {
        //playerprefs keeps track of which interlude's dialogue to show
        int interludeIndex = PlayerPrefs.GetInt("CurrentInterlude");
        

        while (dialogueModel.dialogueIndex < dialogueModel.dialogueGroups[interludeIndex].dialogues.Count)
        {
            //show the current line using the matching character's layout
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
                //clear the last line and restore walking before leaving the coroutine
                fatherDisappearingBehavior.DestroyFather();
                dialogueUI.ClearDialogue();
                inputActionsController.EnableGirlInterludeMovements();
                StopCoroutine(SwitchDialogueAutomatically());
                yield break;
                
            }
            else
            {
                //each line can have its own pause before the next one appears
                yield return new WaitForSeconds(dialogueModel.dialogueGroups[interludeIndex].dialogues[dialogueModel.dialogueIndex].seconds);

            }
    
            
            
        }
        
    }

    public void SwitchDialogueManually()
    {
        
    }






}