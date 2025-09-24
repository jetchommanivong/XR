using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;

[RequireComponent(typeof(GrabInteractable))]
public class RightHandGrabAndSnap : MonoBehaviour
{
    private GrabInteractable grab;
    private bool snapped = false;

    public float snapSpeed = 10f;

    private void Awake()
    {
        grab = GetComponent<GrabInteractable>();
        grab.enabled = false; // initially disabled
    }

    private void OnTriggerEnter(Collider other)
    {
        // Enable grab only for right hand
        if (other.CompareTag("RightHand"))
            grab.enabled = true;

        // Snap to left wrist if watch is grabbed by right hand
        if (other.CompareTag("LeftWrist") && !snapped)
        {
            snapped = true;

            // Parent the watch to the wrist
            transform.SetParent(other.transform);

            // Align position and rotation exactly
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            grab.enabled = false; // disable further grabbing
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Disable grab when right hand leaves (if not snapped)
        if (other.CompareTag("RightHand") && !snapped)
            grab.enabled = false;
    }
}
