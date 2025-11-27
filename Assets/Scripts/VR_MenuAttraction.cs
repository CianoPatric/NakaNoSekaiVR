using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class VR_MenuAttraction : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Animator animator;
    public GameObject yacheikas;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        animator = GetComponent<Animator>();
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnAttractionGrabbed);
        }
    }

    private void OnAttractionGrabbed(SelectEnterEventArgs args)
    {
        Vector3 spawnPos = transform.position;
        Quaternion spawnRot = transform.rotation;
        Transform parent = transform.parent;
        GameObject replacement = Instantiate(gameObject, spawnPos, spawnRot, parent);
        replacement.name = gameObject.name + "_Replacement";
        replacement.transform.SetParent(yacheikas.transform);
        grabInteractable.selectEntered.RemoveListener(OnAttractionGrabbed);
        Destroy(this);
        if (animator != null)
        {
            animator.enabled = false;
        }
        gameObject.AddComponent<VR_PlacableBuilding>();
    }
}