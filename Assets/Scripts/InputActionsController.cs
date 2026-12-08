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
        //the pause handler is under playerinput, so send action messages through its children
        playerInput.notificationBehavior = PlayerNotifications.BroadcastMessages;

        //choose the map from the scene name instead of relying on whichever map was last active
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
        //dialogue and fall sequences use the empty map to block player controls
        playerInput.SwitchCurrentActionMap(emptyAction);
    }

    public void EnableGirlInterludeMovements()
    {
        //restore walking after an interlude dialogue finishes
        playerInput.SwitchCurrentActionMap(girlInterludeMovementsActions);
    }

    public void EnableGirlFlying()
    {
        //restore flying controls when gameplay resumes
        playerInput.SwitchCurrentActionMap(girlFlyingActions);
    }
    
}