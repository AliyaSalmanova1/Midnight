using UnityEngine;
using UnityEngine.InputSystem;
using Assets.Scripts;



public class GirlInterludeMovements : MonoBehaviour
{
    
    [SerializeField] private InputActionReference girlMovementAction;



    [SerializeField] private new Rigidbody2D rigidbody2D;



    float walkInput;



    
    
    private void OnEnable()
    {
        //the walking action is read directly while this component is active
        girlMovementAction.action.Enable();
  
    }

    void Update()
    {
        //cache input here, then apply it during the physics update
        GetWalkInput();
    }

    void FixedUpdate()
    {
        //apply the cached input on the physics tick
        rigidbody2D.linearVelocity = new Vector2(walkInput * Config.config.walkSpeed, 0f);
    }

    void GetWalkInput()
    {
        //this action is a one-dimensional axis, so only its float value is needed
        walkInput = girlMovementAction.action.ReadValue<float>();


    }

    private void OnDisable()
    {
        //turn the action back off when walking is no longer active
        girlMovementAction.action.Disable();

    }



}