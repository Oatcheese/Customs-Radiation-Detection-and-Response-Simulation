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
        handAnim.SetFloat("Grip", triggerValue);
    }
}
