using TMPro;
using UnityEngine;

public class PRDRadiationHandler : MonoBehaviour
{
    public RadiationSource radScript;
    public TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float roentogen = radScript.CalculateRoentgens(gameObject);
        text.text = roentogen.ToString();
    }
}
