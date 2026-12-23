using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHands : MonoBehaviour
{
    public InputActionProperty leftTrigger;
    public InputActionProperty leftGrip;
    public InputActionProperty rightTrigger;
    public InputActionProperty rightGrip;

    public Animator leftHandAnimator;
    public Animator rightHandAnimator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float leftTriggerVal = leftTrigger.action.ReadValue<float>();
        float rightTriggerVal = rightTrigger.action.ReadValue<float>();
        AnimateHand(leftHandAnimator, leftTriggerVal);
        AnimateHand(rightHandAnimator, rightTriggerVal);
    }

    void AnimateHand(Animator handAnim, float triggerValue)
    {
        handAnim.SetFloat("Trigger", triggerValue);
    }
}
