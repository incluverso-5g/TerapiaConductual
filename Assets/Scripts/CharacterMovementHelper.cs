using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CharacterMovementHelper : MonoBehaviour
{
    private XROrigin XROrigin;
    private CharacterController characterController;
    private CharacterControllerDriver driver;


    // Start is called before the first frame update
    void Start()
    {
        XROrigin = GetComponent<XROrigin>(); //El XR Origin que hemos inicializado
        characterController = GetComponent<CharacterController>(); //Controlador
        driver = GetComponent<CharacterControllerDriver>(); //Controla la altura del CharacterController

    }

    // Update is called once per frame
    void Update()
    {
        UpdateCharacterController();
    }

    // <summary>
    // Updates the <see cref="CharacterController.height"/> and <see cref="CharacterController.center"/>
    // based on the camera's position.
    // </summary>
    protected virtual void UpdateCharacterController()
    {
        if (XROrigin == null || characterController == null)
            return;

        var height = Mathf.Clamp(XROrigin.CameraInOriginSpaceHeight, driver.minHeight, driver.maxHeight); //Devuelve un valor en un rango entre el minimo y maximo

        Vector3 center = XROrigin.CameraInOriginSpacePos; //Coge el valor central de la camara
        center.y = height / 2f + characterController.skinWidth; //+

        characterController.height = height;
        characterController.center = center;
    }


}
