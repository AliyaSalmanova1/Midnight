using UnityEngine;
using System.Collections.Generic;
using System;

public enum Character
{
    FATHER,
    DAUGHTER
}

//the controller can either advance lines itself or wait for player input
public enum DialogueState
{
    AUTO,
    MANUAL
}

//these serializable types hold the lines the dialogue controller steps through
[Serializable]
public class ItemData
{
    //image dimensions let the ui size the wrapper for each speaker
    public Character character;
    public string text;

    public float imageWidth;
    public float imageHeight;

    public float seconds;
}

[Serializable]
public class DialogueGroup
{
    //each group belongs to one interlude
    public List<ItemData> dialogues = new List<ItemData>();
}

public class DialogueModel : MonoBehaviour
{

    //the controller increments this as it moves through the current group
    public int dialogueIndex = 0;

    [SerializeField]
    public List<DialogueGroup> dialogueGroups = new List<DialogueGroup>();


    

}
