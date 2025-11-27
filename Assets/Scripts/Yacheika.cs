using UnityEngine;

public class Yacheika : MonoBehaviour
{
    public bool isAvalableToBuild = true;
    public Vector3 dot;
    public GameObject yacheika;
    
    public VR_PlacableBuilding currentOverlappingBuilding;

    void OnTriggerEnter(Collider other)
    {
        var placable = other.GetComponent<VR_PlacableBuilding>();
        if (placable != null)
        {
            placable.AddOverlappingYacheika(this);
        }
    }

    void OnTriggerExit(Collider other)
    {
        var placable = other.GetComponent<VR_PlacableBuilding>();
        if (placable != null)
        {
            placable.RemoveOverlappingYacheika(this);
        }
    }
}
