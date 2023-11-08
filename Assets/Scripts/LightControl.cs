using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightControl : MonoBehaviour
{
    public float intensityChangeSpeed = 1.0f;
    private Light directionalLight;

    void Start()
    {
        directionalLight = GetComponent<Light>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.H)) {
            directionalLight.intensity += intensityChangeSpeed * Time.deltaTime;
        } else if (Input.GetKey(KeyCode.N)) {
            directionalLight.intensity -= intensityChangeSpeed * Time.deltaTime;
        }
    }
}
