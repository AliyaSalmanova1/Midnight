


using UnityEngine;
using UnityEngine.InputSystem;
using Assets.Scripts;
using System.Collections;



[RequireComponent(typeof(Rigidbody2D))]

public class WeatherMovementBehavior : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigidbody2D;




    public virtual void Start()
    {
        
    }

    public virtual void MakeWeatherMove(float weatherActionLeftSpeed, float weatherActionFallSpeed)
    {
        //start the shared movement coroutine; subclasses can replace this behavior.
        StartCoroutine(MoveWeatherAction(weatherActionLeftSpeed, weatherActionFallSpeed));
    }
    

    //keep the weather piece moving at the supplied speed until it is destroyed.
    public IEnumerator MoveWeatherAction(float weatherActionLeftSpeed, float weatherActionFallSpeed)
    {
  
        if (!rigidbody2D)
        {
            //cache the component on first use if it wasn't assigned in the inspector.
            rigidbody2D = GetComponent<Rigidbody2D>();
        }
        while (true)
        {
            //reapply velocity each frame so the configured motion stays consistent.
            Debug.Log("Moving weather action with left speed: " + weatherActionLeftSpeed + " and fall speed: " + weatherActionFallSpeed);
            rigidbody2D.linearVelocity = new Vector2(weatherActionLeftSpeed, weatherActionFallSpeed);
            yield return null;
        }
    }

    void OnDestroy()
    {
        //stop the movement loop when this object goes away.
        StopAllCoroutines();
    }
}
