using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;

[RequireComponent(typeof(GrabInteractable))]
public class RightHandOnlyGrab : MonoBehaviour
{
    private GrabInteractable grab;

    private void Awake()
    {
        grab = GetComponent<GrabInteractable>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only allow grab if right hand enters
        if (other.CompareTag("RightHand"))
        {
            grab.enabled = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Disable grabbing when right hand leaves
        if (other.CompareTag("RightHand"))
        {
            grab.enabled = false;
        }
    }
}
