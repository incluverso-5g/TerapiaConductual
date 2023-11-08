using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class CambioEscena : MonoBehaviour
{
    public string escenaACargar;
    public string escenaActual;

//#if UNITY_ANDROID && !UNITY_EDITOR
    public InputActionReference actionRef = null;
//#endif

    void Start()
    {
        if (string.IsNullOrEmpty(escenaACargar))
        {
            Debug.LogError("No existe nombre de la escena");
        }
    }


    void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        actionRef.action.started += CambiarEscena;   
#else
        if (Input.GetKeyDown(KeyCode.J))
        {
            Debug.Log("Entro en cambio escena");
            SceneManager.LoadScene(escenaACargar);
        }
#endif
    }

  

    public void CambiarEscena(InputAction.CallbackContext context)
    {
        //if (escenaCargada == false)
        //{
            SceneManager.LoadScene(escenaACargar);
            //SceneManager.UnloadScene(escenaActual);

        //StartCoroutine(Cambio(escenaACargar, escenaActual));
        //Debug.Log("Se va a cargar" + escenaACargar);
        //}
        //else if (escenaCargada == true)
        //{
            //SceneManager.LoadScene(escenaActual);
            //escenaCargada = false;
            //SceneManager.UnloadScene(escenaACargar);

            //StartCoroutine(SceneSwitch(escenaActual, escenaACargar));
        //}
    }
   

    /*
    IEnumerator Cambio(string escenaNueva, string escenaAnterior){
        SceneManager.LoadScene(escenaNueva, LoadSceneMode.Additive);
        yield return null;
        SceneManager.UnloadSceneAsync(escenaAnterior);
    }
    */
    

}

