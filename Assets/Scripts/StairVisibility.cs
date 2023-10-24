using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StairVisibility : MonoBehaviour
{
    //private bool visibilityEnabled = true;
    public GameObject barandilla1;
    public GameObject barandilla2;
    public GameObject barandilla3;
    public GameObject barandilla4;

    public Material materialEscalera;
    private float VelocidadCambioTransparencia = 0.005f;

    private void Start()
    {
        Color colorEscalera = materialEscalera.color;
    }

    void Update()
    {
        //Visibilidad o no barandilla

        if (Input.GetKeyDown(KeyCode.I) && barandilla1.activeSelf==true) 
        {
            barandilla1.SetActive(false);
        } 
        else if (Input.GetKeyDown(KeyCode.I) && barandilla1.activeSelf == false) 
        {
            barandilla1.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.I) && barandilla2.activeSelf == true)
        {
            barandilla2.SetActive(false);
        }
        else if (Input.GetKeyDown(KeyCode.I) && barandilla2.activeSelf == false)
        {
            barandilla2.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.G) && barandilla3.activeSelf == true)
        {
            barandilla3.SetActive(false);
        }
        else if (Input.GetKeyDown(KeyCode.G) && barandilla3.activeSelf == false)
        {
            barandilla3.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.G) && barandilla4.activeSelf == true)
        {
            barandilla4.SetActive(false);
        }
        else if (Input.GetKeyDown(KeyCode.G) && barandilla4.activeSelf == false)
        {
            barandilla4.SetActive(true);
        }

        //Calmbio transparencia escalera

        Color colorEscalera = materialEscalera.color;

        if (Input.GetKey(KeyCode.P))
        {
            colorEscalera.a = Mathf.Clamp01(colorEscalera.a-VelocidadCambioTransparencia);
            materialEscalera.color = colorEscalera;
        }
        else if (Input.GetKey(KeyCode.O))
        {
            colorEscalera.a = Mathf.Clamp01(colorEscalera.a + VelocidadCambioTransparencia);
            materialEscalera.color = colorEscalera;
        }
    }
}
