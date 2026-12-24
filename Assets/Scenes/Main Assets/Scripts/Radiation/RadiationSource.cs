using System;
using UnityEngine;

public class RadiationSource : MonoBehaviour
{
    [Header("For Calculating Radiation")]

    [Tooltip("In Roentgens pls")]
    public float initialIntensity = 0;

    [Tooltip("In Meters pls")]
    public float initialDistance = 0;

    public GameObject prdObject;
  
    private float prdDistance;
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = PlayerReference.instance.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        CalculateRoentgens();
    }

    private float CalculateRoentgens()
    {
        float roentogens;

        //Note its in meters
        prdDistance = Vector3.Distance(prdObject.transform.position, transform.position);
        
        float initialDistanceSqr = initialDistance * initialDistance;
        float prdDistanceSqr = prdDistance * prdDistance;

        roentogens = (initialIntensity * initialDistanceSqr) / prdDistanceSqr;

        return roentogens;
    }
}
