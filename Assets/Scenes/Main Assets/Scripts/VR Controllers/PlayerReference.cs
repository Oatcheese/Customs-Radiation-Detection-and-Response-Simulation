using UnityEngine;

public class PlayerReference : MonoBehaviour
{
    //Uses private set property to prevent outside classes from editing.
    public static PlayerReference instance { get; private set; }

    private void Awake()
    {
        //If multiple of same instance, destroy.
        if(instance != null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }
}
