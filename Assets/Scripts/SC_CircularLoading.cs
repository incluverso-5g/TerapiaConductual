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

    public float totalTimeToFill = 5; 
    private float currentFillTime = 0; 

    public bool shouldUpdate = false;

    public GameObject cubeTest;
    LogSaver LogComponent;

    public bool votado = false;

    //Para el rayo
    public GameObject rayCamera;
    RayCamera scriptRay;

    void Start()
    {
        scriptRay = rayCamera.GetComponent<RayCamera>();

        cubeTest = GameObject.Find("Object");
        LogComponent = cubeTest.GetComponent<LogSaver>();
        currentFillTime = 0;

        if (LogComponent.tiempo_votacion != "")
        {
            totalTimeToFill = float.Parse(LogComponent.tiempo_votacion);
        }
        else 
        {
            totalTimeToFill = 5;
        }
    }

    void Update()
    {
        if (votado == false)
        {
            if (shouldUpdate)
            {
                if (loadingProgress < 1)
                {
                    currentFillTime += Time.deltaTime;
                    loadingProgress = currentFillTime / totalTimeToFill;
                    //Debug.Log("Loading Progress: " + loadingProgress);
                    loadingImage.fillAmount = loadingProgress;

                    if (loadingImage.fillAmount >= 1f && votado == false)
                    {
                        votado = true;
                        LogComponent.SetLogEvent("Votado," + this.name);
                        scriptRay.rayoSi = false;
                    }
                }
                else
                {
                    loadingProgress = 1;
                    loadingImage.fillAmount = 1;
                    currentFillTime = totalTimeToFill;
                }
            }
            else
            {
                if (loadingProgress < 1)
                {
                    loadingProgress = 0;
                    loadingImage.fillAmount = 0;
                    currentFillTime = 0;
                }
                else
                {
                    loadingProgress = 1;
                    loadingImage.fillAmount = 1;
                    currentFillTime = totalTimeToFill;
                }
            }
        }
        
    }
}
