using System.Collections;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;
using Assets.Scripts;
using System;


public class PlayerFallBehavior : MonoBehaviour
{
    
    public float playerRotationSpeed = 100f;
    public InputActionsController inputActionsController;

    public GameObject player;

    void Start()
    {
        //find the player and input controller if they weren't assigned in the scene
        if (inputActionsController == null)
        {
            inputActionsController = FindObjectOfType<InputActionsController>();
        }

        if (player == null)
        {
            player = GameObject.FindWithTag("Girl");
        }
    }

    public void StartPlayerFall(Action onFallComplete)
    {
        //keep the caller's callback until the full fall animation has finished
        StartCoroutine(RotatePlayer(onFallComplete));
    }

    public IEnumerator RotatePlayer(Action onRotationComplete)
    {
        //stop steering before the fall animation starts
        inputActionsController.DisableInputActions();
        //rotate the player upright before switching to gravity
        while (player.transform.eulerAngles.z < 90f)
        {
            player.transform.Rotate(Vector3.forward * Time.deltaTime * playerRotationSpeed);
            yield return null;
        }
        StartCoroutine(PlayerFall(onRotationComplete));
    }

    public IEnumerator PlayerFall(Action onFallComplete)
    {
        //let physics take over once the rotation is done
        player.GetComponent<Rigidbody2D>().gravityScale = 11f;
        while(player.transform.position.y > -10f)
        {
            yield return null;
        }
        //reset gravity before letting the caller move on
        player.GetComponent<Rigidbody2D>().gravityScale = 0;
        onFallComplete?.Invoke();
    }

    

}