using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CharacterMovementHelper : MonoBehaviour
{
    public OVRCameraRig XROrigin;
    //public GameObject XROrigin;
    public CharacterController characterController;
    public CharacterControllerDriver driver;

    // Start is called before the first frame update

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

        var height = Mathf.Clamp(XROrigin.transform.position.y, driver.minHeight, driver.maxHeight); //Devuelve un valor en un rango entre el minimo y maximo

        Vector3 center = XROrigin.transform.position; //Coge el valor central de la camara
        center.y = height / 2f + characterController.skinWidth; //

        characterController.height = height; //Actualizamos la altura del character controller
        characterController.center = center;
        //capsuleColider.center = characterController.center;
        //capsuleColider.transform.position = characterController.center;

        //Debug.Log("La posicion es: " + characterController.center);
        //Debug.Log(startPos);

        //Debug.Log("Posicion: " + characterController.transform.position);
        //Debug.Log("Headset: " + XROrigin.transform.position);
        //Debug.Log("Centro: " + startPos);
        //Debug.Log("Centro Capsule: " + capsuleColider.center);
        //Debug.Log("Posicion Capsule: " + capsuleColider.transform.position);

        characterController.center = center; //Actualizamos el centro del character controller

    }
}
