using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class VR_PlacableBuilding : MonoBehaviour
{
    private List<Yacheika> _overlappingYacheikas = new();
    private Yacheika _targetYacheika = null;
    private XRGrabInteractable grabInteractable;
    private Quaternion _finalRotation;
    public GridManager gridManager;

    public float destructionDelay = 1.5f;

    private void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable != null)
        {
            grabInteractable.selectExited.AddListener(OnObjectReleased);
            if (GetComponent<Rigidbody>() != null)
            {
                GetComponent<Rigidbody>().isKinematic = true;
            }
        }
        else
        {
            Debug.LogWarning("VR_PlacableBuilding requires a grab interactable component");
        }
        gridManager = FindFirstObjectByType<GridManager>();
    }
    
    public void AddOverlappingYacheika(Yacheika yacheika)
    {
        if (!_overlappingYacheikas.Contains(yacheika))
        {
            _overlappingYacheikas.Add(yacheika);
            UpdateTargetYacheika();
        }
    }

    public void RemoveOverlappingYacheika(Yacheika yacheika)
    {
        _overlappingYacheikas.Remove(yacheika);
        UpdateTargetYacheika();
    }

    private void UpdateTargetYacheika()
    {
        _targetYacheika = null;
        
        float minDistance = float.MaxValue;
        Yacheika bestYacheika = null;

        foreach (var yacheika in _overlappingYacheikas)
        {
            if (yacheika.isAvalableToBuild)
            {
                float distance = Vector3.Distance(transform.position, yacheika.dot);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    bestYacheika = yacheika;
                }
            }
        }
        _targetYacheika = bestYacheika;
    }
    
    private void OnObjectReleased(SelectExitEventArgs obj)
    {
        Vector3 currentEuler = transform.rotation.eulerAngles;
        float roundedY = Mathf.Round(currentEuler.y / 90f) * 90f;
        _finalRotation = Quaternion.Euler(0f, roundedY, 0f);
        if (_targetYacheika != null && _targetYacheika.isAvalableToBuild)
        {
            SnapToGrid(_targetYacheika);
        }
        else
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }
            Destroy(gameObject, destructionDelay);
        }
    }

    private void SnapToGrid(Yacheika yacheika)
    {
        transform.position = yacheika.dot;
        transform.rotation = _finalRotation;
        GetComponent<XRGrabInteractable>().enabled = false;
        GetComponent<Collider>().enabled = false;
        yacheika.isAvalableToBuild = false;
        _targetYacheika = null;
        if (gridManager != null)
        {
            gridManager.spawnedAttractions.Add(gameObject);
        }
    }
}