using UnityEngine;

public class SocketMovement : MonoBehaviour
{
    public GameObject hmdReference;

    // Update is called once per frame
    void Update()
    {
        transform.position = hmdReference.transform.position;
    }
}
