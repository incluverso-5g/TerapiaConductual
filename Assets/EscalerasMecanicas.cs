using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EscalerasMecanicas : MonoBehaviour
{
    public float velocidadRotacion = 30f;

    void Update()
    {
        RotarEscaleras();
    }

    void RotarEscaleras() { 
    
        float rotacionEsteFrame = velocidadRotacion * Time.deltaTime;
        transform.Rotate(Vector3.up * rotacionEsteFrame);
    }
}
