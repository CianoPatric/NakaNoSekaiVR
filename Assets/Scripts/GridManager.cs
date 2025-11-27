using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridManager : MonoBehaviour
{
    public float _width, _height;
    public GameObject _Yacheika;
    public static Yacheika[,] yacheikas;
    public List<GameObject> spawnedAttractions = new();
    public TextMeshProUGUI widthValue;
    public TextMeshProUGUI heightValue;
    public Slider widthSlider;
    public Slider heightSlider;

    private const float _step = 0.09f;
    public GameObject centerPos;

    private void Update()
    {
        widthValue.text = "" + widthSlider.value;
        heightValue.text = "" + heightSlider.value;
    }
    public void GenerateGrid(int width, int height)
    {
        _width = width;
        _height = height;
        float totalSizeX = (width - 1) * _step;
        float totalSizeZ = (height - 1) * _step;
        
        float offsetX = totalSizeX / 2f;
        float offsetZ = totalSizeZ / 2f;
        
        Vector3 centr = centerPos.transform.position;
        float startX = centr.x - offsetX;
        float startZ = centr.z - offsetZ;
        yacheikas = new Yacheika[width, height];
        float xCod = startX;
        float zCod = startZ;
        
        for (int x = 0; x < _width; x++)
        {
            for (int  z = 0; z < _height; z++)
            {
                GameObject Build = Instantiate(_Yacheika, new Vector3(xCod, 0.76f, zCod), Quaternion.identity);
                var buildDot = Build.GetComponent<Yacheika>();
                yacheikas[x, z] = buildDot;
                buildDot.yacheika = Build;
                buildDot.isAvalableToBuild = true;
                buildDot.dot = Build.transform.position; 
                zCod += _step;
            }
            xCod += _step;
            zCod = startZ;
        }
    }

    public void ClearGrid()
    {
        foreach (GameObject attraction in spawnedAttractions)
        {
            if (attraction != null)
            {
                Destroy(attraction.gameObject);
            }
        }
        spawnedAttractions.Clear();

        if (yacheikas != null)
        {
            foreach (Yacheika yacheika in yacheikas)
            {
                if (yacheika != null && yacheika.yacheika != null)
                {
                    Destroy(yacheika.yacheika);
                }
            }

            yacheikas = null;
        }
    }
}