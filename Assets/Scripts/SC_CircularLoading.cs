using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SC_CircularLoading : MonoBehaviour
{
    public Image loadingImage;
    [Range(0, 1)]
    public float loadingProgress = 0;

    public float totalTimeToFill; // Total time to fill the radial
    private float currentFillTime = 0; // Current time passed to fill the radial

    public bool shouldUpdate = false;

    public GameObject cubeTest;
    LogSaver LogComponent;

    void Start()
    {
        cubeTest = GameObject.Find("Object");
        LogComponent = cubeTest.GetComponent<LogSaver>();
        currentFillTime = 0;
        totalTimeToFill = float.Parse(LogComponent.tiempo_votacion);
    }

    void Update()
    {
        if (shouldUpdate)
        {
            if (loadingProgress < 1)
            {
                currentFillTime += Time.deltaTime;
                loadingProgress = currentFillTime / totalTimeToFill;
                Debug.Log("Loading Progress: " + loadingProgress);
                loadingImage.fillAmount = loadingProgress;
                if (loadingImage.fillAmount >= 0.99f) {
                    LogComponent.SetLogEvent("Votado,"+this.name);
                }
            }
            /*
            else if (loadingImage.fillAmount >= 0.99f)
            {
                LogComponent.SetLogEvent("Votado: " + this.name);
            }
            */
            else
            {
                loadingProgress = 1;
                loadingImage.fillAmount = 1;
                currentFillTime = totalTimeToFill;
            }
        }
        else
        {
            loadingProgress = 0;
            loadingImage.fillAmount = 0;
            currentFillTime = 0;
        }
    }
}
