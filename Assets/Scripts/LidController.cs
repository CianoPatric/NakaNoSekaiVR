using UnityEngine;

public class LidController : MonoBehaviour
{
    public HingeJoint _hingeJoint;
    
    public WaffleIronController waffleIronController;

    public float openAngleThreshold;
    public float closeAngleThreshold;

    private bool isLidOpen = false;

    private void Start()
    {
        if (_hingeJoint == null)
        {
            Debug.LogError("HJ не назначен");
        }

        if (waffleIronController == null)
        {
            Debug.LogError("WIC не назначен");
        }
    }

    private void Update()
    {
        float currentAngle = _hingeJoint.angle;
        if (currentAngle >= openAngleThreshold && !isLidOpen)
        {
            isLidOpen = true;
            waffleIronController.OpenWaffleIron();
        }
        else if(currentAngle <= closeAngleThreshold && isLidOpen)
        {
            isLidOpen = false;
            waffleIronController.CloseWaffleIron();
        }
    }
}