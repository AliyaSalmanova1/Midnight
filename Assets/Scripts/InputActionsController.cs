using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InputActionsController : MonoBehaviour
{
    public PlayerInput playerInput;




    [SerializeField] string girlInterludeMovementsActions = "GirlInterludeMovements";

    [SerializeField] string girlFlyingActions = "GirlFlying";

    [SerializeField] string emptyAction = "Empty";



    void Start()
    {
        playerInput.notificationBehavior = PlayerNotifications.BroadcastMessages;

        if (SceneManager.GetActiveScene().name == ConfigFile.SceneNames.Interludes)
        {
            playerInput.SwitchCurrentActionMap(girlInterludeMovementsActions);
        }
        else if (SceneManager.GetActiveScene().name == ConfigFile.SceneNames.FlyingGameplay)
        {
            playerInput.SwitchCurrentActionMap(girlFlyingActions);
        }
    }

    public void DisableInputActions()
    {
        playerInput.SwitchCurrentActionMap(emptyAction);
    }

    public void EnableGirlInterludeMovements()
    {
        playerInput.SwitchCurrentActionMap(girlInterludeMovementsActions);
    }

    public void EnableGirlFlying()
    {
        playerInput.SwitchCurrentActionMap(girlFlyingActions);
    }
    
}