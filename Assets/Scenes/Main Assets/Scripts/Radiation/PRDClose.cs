using UnityEngine;

public class PRDClose : MonoBehaviour
{

    public GameObject radiationSource;
    
    private float detectedDistance = 0.75f;

    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(radiationSource.transform.position, transform.position) < detectedDistance)
        {
            UIManager.uiManager.prdVerified();
        }
    }
}
