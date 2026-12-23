using UnityEngine;

public class RadiationSource : MonoBehaviour
{
    [Header("For Calculating Radiation")]

    [Tooltip("Bwah")]
    public float initialIntensity = 0;

    [Tooltip("In Meters pls")]
    public float initialDistance = 0;

    private float playerDistance = 0;
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = PlayerReference.instance.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        //Note its in meters
        playerDistance = Vector3.Distance(player.transform.position, transform.position);
    }
}
