using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CharacterMovementHelper : MonoBehaviour
{
    public XROrigin XROrigin;
    public CharacterController characterController;
    public CharacterControllerDriver driver;
    public CapsuleCollider colider;

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCharacterController();
    }


    protected virtual void UpdateCharacterController()
    {
        if (XROrigin == null || characterController == null)
            return;

        var height = Mathf.Clamp(XROrigin.CameraInOriginSpaceHeight, driver.minHeight, driver.maxHeight); //Devuelve un valor en un rango entre el minimo y maximo

        Vector3 center = XROrigin.CameraInOriginSpacePos; //Coge el valor central de la camara
        center.y = height / 2f + characterController.skinWidth; //
        
        characterController.height = height; //Actualizamos la altura del character controller
        colider.height = characterController.height; //Actualizamos la altura del collider

        characterController.center = center; //Actualizamos el centro del character controller
        colider.center = characterController.center; //Actualizamos el centro del collider
    }


    private void OnTriggerEnter(Collider other)
    {
        
    }

}
