using UnityEngine;

public class FatherDisappearingBehavior : MonoBehaviour
{
    
    public GameObject father;

    public void DestroyFather()
    {
        //the dialogue controller calls this after the last father line
        Destroy(father);
    }
}