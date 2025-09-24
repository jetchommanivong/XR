using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WristSnap : MonoBehaviour
{
    public Transform snapTarget; // Assign LeftHand's WatchSnapTarget here
    private bool isSnapped = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isSnapped && other.CompareTag("WristSnap"))
        {
            // Snap to target
            transform.SetParent(snapTarget);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            isSnapped = true;
        }
    }
}
