using System;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ToolSocketBehavior : MonoBehaviour
{
    public Transform socketReference;

    private XRGrabInteractable toolInteractableScript;
    private bool isHeld = false;
    private Rigidbody rb;

    void Start()
    {
        toolInteractableScript = gameObject.GetComponent<XRGrabInteractable>();
        rb = gameObject.GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        isHeld = toolInteractableScript.isSelected;
        //Debug.Log(isHeld);
        //If player doesnt hold object, teleport to socket
        if (!isHeld)
        {
            rb.MovePosition(socketReference.position);
            rb.MoveRotation(socketReference.rotation);
        }
    }
}
