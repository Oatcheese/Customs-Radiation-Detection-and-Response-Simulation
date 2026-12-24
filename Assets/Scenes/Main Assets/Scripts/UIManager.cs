using TMPro;
using UnityEditor.PackageManager;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager uiManager {get; private set;}

    public GameObject prdVerificationUI;
    public TMP_Text cameraUI;

    //Singleton for UIManager
    void Awake()
    {
        //If multiple of same instance, destroy.
        if(uiManager != null && uiManager != this)
        {
            Destroy(this);
        }
        else
        {
            uiManager = this;
        }
    }

    public void prdVerified()
    {
        cameraUI.text = "You verified the source! Now go ahead and use the RIID to identify the isotope!";
    }
}
