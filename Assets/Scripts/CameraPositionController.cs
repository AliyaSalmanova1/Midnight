using UnityEngine;




public class CameraPositionController : MonoBehaviour
{
    public GameObject newCameraPosition;

    //each zone only moves the camera when the player enters it
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Girl"))
        {
            //the marker keeps camera positions easy to adjust in the scene
            Camera.main.transform.position = newCameraPosition.transform.position;
        }
    }
}