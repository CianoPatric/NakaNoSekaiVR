using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaffleIronController : MonoBehaviour
{
    public GridManager gridManager;
    public Slider widthSlider;
    public Slider heightSlider;

    private int selectedWidth = 0;
    private int selectedHeight = 0;
    
    private bool gridIsActive = false;

    private void Start()
    {
        ResetSlider();
    }

    public void OpenWaffleIron()
    {
        if (gridIsActive)
        {
            gridManager.ClearGrid();
            gridIsActive = false;
        }
        ResetSlider();
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void CloseWaffleIron()
    {
        if (!gridIsActive && selectedWidth > 0 && selectedHeight > 0)
        {
            gridManager.GenerateGrid(selectedWidth, selectedHeight);
            gridIsActive = true;
        }
    }

    private void ResetSlider()
    {
        widthSlider.value = 0;
        heightSlider.value = 0;
        selectedWidth = 0;
        selectedHeight = 0;
    }

    public void OnWidthSliderChanged()
    {
        selectedWidth = (int)widthSlider.value;
    }

    public void OnHeightSliderChanged()
    {
        selectedHeight = (int)heightSlider.value;
    }

    public void ConfirmSizeAndClose()
    {
        CloseWaffleIron();
    }
}