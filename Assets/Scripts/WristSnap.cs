using UnityEngine;
using Oculus.Interaction;

public class WristSnap : MonoBehaviour
{
    [SerializeField] private Transform leftArmTarget;   // Your left wrist
    [SerializeField] private Grabbable grabbable;       // The watch's Grabbable
    [SerializeField] private bool onlyRightHand = true;

    private void OnEnable()
    {
        if (grabbable != null)
            grabbable.WhenPointerEventRaised += OnPointerEvent;
    }

    private void OnDisable()
    {
        if (grabbable != null)
            grabbable.WhenPointerEventRaised -= OnPointerEvent;
    }

    private void OnPointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select) // Grab started
        {
            // Try to cast evt.Data into something usable
            var interactorObj = evt.Data as MonoBehaviour;
            if (interactorObj != null)
            {
                string interactorName = interactorObj.gameObject.name;
                Debug.Log("Grabbed by: " + interactorName);

                if (onlyRightHand && !interactorName.Contains("Right"))
                {
                    // Ignore left hand grabs
                    return;
                }
            }

            // Snap to left wrist
            transform.SetParent(leftArmTarget);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;

            // Lock it in place (optional)
            grabbable.enabled = false;
        }
    }
}
