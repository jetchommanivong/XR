using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;

public class WristSnapTransformer : MonoBehaviour, ITransformer
{
    private IGrabbable _grabbable;
    private Pose _startGrabPose;
    private Vector3 _startObjectPos;
    private Vector3 _grabOffset;

    public Transform snapTarget; // Assign LeftWristBone (the cylinder)
    private Rigidbody rb;

    private bool isSnapped = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Initialize(IGrabbable grabbable)
    {
        _grabbable = grabbable;
    }

    public void BeginTransform()
    {
        // Reset snapping if the watch is picked up again
        isSnapped = false;
        transform.SetParent(null);
        rb.isKinematic = false;

        var grabPoint = _grabbable.GrabPoints[0];
        _startGrabPose = grabPoint;
        _startObjectPos = transform.position;
        _grabOffset = _startObjectPos - _startGrabPose.position;
    }

    public void UpdateTransform()
    {
        var grabPoint = _grabbable.GrabPoints[0];
        Vector3 targetPos = grabPoint.position + _grabOffset;
        transform.position = targetPos;
        transform.rotation = grabPoint.rotation;
    }

    public void EndTransform()
    {
        if (isSnapped)
        {
            SnapToBone();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform == snapTarget)
        {
            isSnapped = true;
            SnapToBone(); // Stick immediately on collision
        }
    }

    private void SnapToBone()
    {
        // Store current world scale
        Vector3 originalWorldScale = transform.lossyScale;

        // Snap position & rotation to target
        transform.position = snapTarget.position;
        transform.rotation = snapTarget.rotation;

        // Parent to snap target
        transform.SetParent(snapTarget);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;



        // Lock rigidbody
        rb.isKinematic = true;
    }
}


