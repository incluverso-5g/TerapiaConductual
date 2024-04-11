using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandleChroma : MonoBehaviour
{
    [SerializeField]
    public List<GameObject> goList = new List<GameObject>();
    //public HandleOffloading handleOffloading; 
    private List<Material> materialList = new List<Material>();

    public bool chromaEnabled = false;
    public bool offloadingEnabled = true;
    public bool greenEnabled = true;
    public bool thresholdsEnabled = true;

    void ApplyAll()
    {
        ApplyChroma();
        ApplyOffloading();
        ApplyGreen();
        ApplyThresholds();
    }
    void OnValidate()
    {
        ApplyAll(); 
    }

    void GetMaterialList()
    {
        foreach (GameObject go in goList)
        {
            Material mat = go.GetComponent<Renderer>().material;
            if (mat != null) materialList.Add(mat);
        }
    }

    void Start()
    {
        GetMaterialList();
        ApplyAll(); 
    }

    void ApplyGreen()
    {
        foreach (Material mat in materialList)
        {
            mat.SetInt("_applyGreen", greenEnabled ? 1 : 0);
        }
    }

    void ApplyOffloading()
    {
        foreach (Material mat in materialList)
        {
            mat.SetInt("_applyOffloading", offloadingEnabled ? 1 : 0);
        }
        //handleOffloading.SetOffloading(offloadingEnabled);
    }

    void ApplyChroma()
    {
        foreach (Material mat in materialList)
        {
            mat.SetInt("_applyChroma", chromaEnabled ? 1 : 0);
        }
    }

    void ApplyThresholds()
    {
        foreach (Material mat in materialList)
        {
            mat.SetInt("_applyThreshold", thresholdsEnabled ? 1 : 0);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey("g"))
        {
            greenEnabled &= greenEnabled;
            ApplyGreen(); 
        }
        if (Input.GetKey("o"))
        {
            offloadingEnabled &= offloadingEnabled;
            ApplyOffloading();
        }
        if (Input.GetKey("c"))
        {
            chromaEnabled &= chromaEnabled;
            ApplyChroma();
        }
        if (Input.GetKey("t"))
        {
            thresholdsEnabled &= thresholdsEnabled;
            ApplyThresholds();
        }
    }
}
