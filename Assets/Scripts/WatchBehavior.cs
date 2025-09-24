using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WatchBehavior : MonoBehaviour
{
    [Header("Dial Glow Settings")]
    public MeshRenderer watchRenderer;   // Drag Mesh Renderer from WatchPrefab
    public int dialMaterialIndex = 1;    // The White material slot (index 1)
    public Material normalDial;          // White material
    public Material glowDial;            // New glowing material

    private bool isSnapped = false;

    void Start()
    {
        // Make sure dial starts with normal material
        if (watchRenderer != null && normalDial != null)
        {
            Material[] mats = watchRenderer.materials;
            mats[dialMaterialIndex] = normalDial;
            watchRenderer.materials = mats;
        }
    }

    // 👇 Call this when the watch snaps to the wrist
    public void OnSnap()
    {
        if (isSnapped) return;
        isSnapped = true;

        if (watchRenderer != null && glowDial != null)
        {
            Material[] mats = watchRenderer.materials;
            mats[dialMaterialIndex] = glowDial;
            watchRenderer.materials = mats;
        }

        Debug.Log("✅ Watch snapped — dial glowing now!");
    }
}
