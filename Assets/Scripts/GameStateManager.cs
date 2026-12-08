using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D))]
public class GameStateManager : MonoBehaviour
{

    public PlayerInput playerInput;

    public enum GameState
    {
        INTERLUDE,
        FLYING
    }
    
    [SerializeField] GameState gameState = GameState.INTERLUDE;


    [SerializeField] string girlInterludeMovements;

    [SerializeField] InputActionReference girlFlying;

    void Start()
    {
        //the interlude starts with walking controls enabled
        playerInput.SwitchCurrentActionMap(girlInterludeMovements);
    }

    




}