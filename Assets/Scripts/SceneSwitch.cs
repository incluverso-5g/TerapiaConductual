using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
//using UnityEngine.XR.Interaction.Toolkit;

public class SceneSwitch : MonoBehaviour
{
    public string escenaACargar;
    public string escenaActual;
    private bool escenaCargada = false;

    public InputActionReference actionRef = null;

    void Start()
    {
        if (string.IsNullOrEmpty(escenaACargar))
        {
            Debug.LogError("No existe nombre de la escena");
        }
    }

    private void Awake()
    {
        actionRef.action.started += CambiarEscena;
    }

    void Update()
    {
    }

    public void CambiarEscena(InputAction.CallbackContext context)
    {
        if (escenaCargada == false)
        {
            SceneManager.LoadScene(escenaACargar);
            escenaCargada = true;
            SceneManager.UnloadScene(escenaActual);

            //StartCoroutine(SceneSwitch(escenaACargar, escenaActual));
        }
        else if (escenaCargada == true)
        {
            SceneManager.LoadScene(escenaActual);
            escenaCargada = false;
            SceneManager.UnloadScene(escenaACargar);

            //StartCoroutine(SceneSwitch(escenaActual, escenaACargar));
        }
    }

    /*
    IEnumerator Cambio(string escenaNueva, string escenaAnterior){
        SceneManager.LoadScene(escenaNueva, LoadSceneMode.Additive);
        yield return null;
        SceneManager.UnloadSceneAsync(escenaAnterior);
    }
    */

}

