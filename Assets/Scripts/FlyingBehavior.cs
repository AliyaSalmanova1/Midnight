using System;

using UnityEngine;
using UnityEngine.InputSystem;
using Assets.Scripts;


[RequireComponent(typeof(Rigidbody2D))]
public class FlyingBehavior : MonoBehaviour
{

    [SerializeField] private InputActionReference flyVerticalAction;

    [SerializeField] private InputActionReference flyHorizontalAction;

    [SerializeField] private Rigidbody2D rigidbody2D;

    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    float flyVerticalInput;
    float flyHorizontalInput;



    
    
    private void OnEnable()
    {
        //these actions are read directly instead of going through playerinput messages
        flyVerticalAction.action.Enable();
        flyHorizontalAction.action.Enable();
    }

    private void Start()
    {
        //cache the visible edges once so movement can be clamped in fixedupdate
        Vector3 bottomLeft = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0));
        Vector3 topRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        
 
        minX = bottomLeft.x;
        maxX = topRight.x;
        minY = bottomLeft.y;
        maxY = topRight.y;

    }

    

    void Update()
    {
        //read input every frame and use the latest values on the physics tick
        GetFlyInput();
    }

    void FixedUpdate()
    {
        //ignore input that would keep pushing the player past the camera edges
        if (transform.position.y > maxY && flyVerticalInput > 0 ||
        transform.position.y < minY && flyVerticalInput < 0) flyVerticalInput = 0;

        if (transform.position.x > maxX && flyHorizontalInput > 0 ||
        transform.position.x < minX && flyHorizontalInput < 0) flyHorizontalInput = 0;

        //config holds the speed so it can be adjusted without changing this controller
        rigidbody2D.linearVelocity = new Vector2(flyHorizontalInput * Config.config.flySpeed, flyVerticalInput * Config.config.flySpeed);
    }

    void GetFlyInput()
    {
        //both actions are axes, so their values can go straight into velocity
        flyVerticalInput = flyVerticalAction.action.ReadValue<float>();
        flyHorizontalInput = flyHorizontalAction.action.ReadValue<float>();
        

    }

    private void OnDisable()
    {
        //don't leave actions enabled after the player object is disabled
        flyVerticalAction.action.Disable();
        flyHorizontalAction.action.Disable();
    }
}