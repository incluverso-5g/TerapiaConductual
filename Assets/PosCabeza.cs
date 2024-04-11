using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PosCabeza : MonoBehaviour
    {

    public GameObject cabeza;
    public Camera camara;

    // Update is called once per frame
    void Update()
    {
        //cabeza.transform.eulerAngles = camara.transform.eulerAngles;
        Vector3 pos = cabeza.transform.eulerAngles;
        //Quaternion trackingSpace = Quaternion.Euler(cabeza.transform.rotation.x, cabeza.transform.rotation.y, cabeza.transform.rotation.z);
        print("Posicion de la cabeza es: " + pos);
    }
}

