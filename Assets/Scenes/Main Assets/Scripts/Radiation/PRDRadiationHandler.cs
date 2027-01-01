using TMPro;
using UnityEngine;

public class PRDRadiationHandler : MonoBehaviour
{
    public RadiationSource radScript;
    public TMP_Text text;

    // Update is called once per frame
    void Update()
    {
        float roentogen = radScript.CalculateRoentgens(gameObject);
        roentogen = Mathf.Round(roentogen * 1000) / 1000;
        text.text = "mR/h " + roentogen.ToString();
    }
}
