using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class EscenaCambio : MonoBehaviour
{
    public List<string> escenas = new List<string>();

    public InputActionReference actionRef = null;

    void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        actionRef.action.started += CambiarEscena;   
#else
        if (Input.GetKeyDown(KeyCode.J))
        {
            Debug.Log("Entro en cambio escena");

            foreach (string scn in escenas) {
                if (scn == "EscenaBase")
                {
                    SceneManager.LoadScene("EscenariosNeutros");
                }
                else if (scn == "EscenariosNeutros")
                {
                    SceneManager.LoadScene("CapturasEscaleras");
                }
                else if (scn == "CapturasEscaleras")
                {
                    SceneManager.LoadScene("Escaleras_Cristal");
                }
                else if (scn == "Escaleras_Cristal")
                {
                    SceneManager.LoadScene("EscalerasMetro");
                }
                else if (scn == "EscalerasMetro")
                {
                    SceneManager.LoadScene("EscenariosNeutros");
                }
            }

        }
        //SceneManager.LoadScene(escenaACargar);
#endif
    }

    public void CambiarEscena(InputAction.CallbackContext context)
    {
        //if (escenaCargada == false)
        //{
        //SceneManager.LoadScene(escenaACargar);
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

