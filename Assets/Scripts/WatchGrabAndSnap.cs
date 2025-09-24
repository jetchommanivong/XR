using UnityEngine;
using Oculus.Interaction;

[RequireComponent(typeof(GrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class WatchGrabAndSnap : MonoBehaviour
{
    private GrabInteractable grab;
    private Rigidbody rb;

    [Header("References")]
    public GameObject rightHand;     // Drag the GameObject with HandGrabInteractor (Right)
    public Transform snapTarget;     // Drag your WatchSocket (empty under LeftWrist, scale 1,1,1, with trigger collider)

    [Header("Offsets")]
    public Vector3 positionOffset;
    public Vector3 rotationOffset;

    private bool isSnapped = false;   // ✅ now declared here

    private void Awake()
    {
        grab = GetComponent<GrabInteractable>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        grab.WhenPointerEventRaised += OnPointerEvent;
    }

    private void OnDisable()
    {
        grab.WhenPointerEventRaised -= OnPointerEvent;
    }

    private void OnPointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select) // Grab started
        {
            var interactorObj = evt.Data as MonoBehaviour;
            if (interactorObj != null)
            {
                Debug.Log("Grabbed by: " + interactorObj.gameObject.name);

                if (rightHand != null && interactorObj.gameObject != rightHand)
                {
                    Debug.Log("❌ Left hand tried to grab — blocked");
                    isSnapped = false;
                    return; // Ignore left hand
                }

                // If right hand grabbed, detach from wrist
                isSnapped = false;
                transform.SetParent(null);
                rb.isKinematic = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isSnapped && other.transform == snapTarget)
        {
            SnapToWrist();
        }
    }

    private void SnapToWrist()
    {
        if (snapTarget == null) return;

        isSnapped = true;
        rb.isKinematic = true;

        Debug.Log("✅ Watch snapped to wrist (follow mode, no shrink).");
    }

    private void Update()
    {
        if (isSnapped && snapTarget != null)
        {
            // Follow the snap target without parenting (so no shrink)
            transform.position = snapTarget.position + snapTarget.TransformVector(positionOffset);
            transform.rotation = snapTarget.rotation * Quaternion.Euler(rotationOffset);
        }
    }
}
