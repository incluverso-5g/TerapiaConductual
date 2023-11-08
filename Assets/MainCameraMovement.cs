using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class MainCameraMovement : MonoBehaviour
{
    public Rigidbody rigidBody;
    public CapsuleCollider playerCol;
    public GameObject cameraOffset;

    public XROrigin XROrigin;

    private void Update()
    {
        UpdateCharacterController();
    }

    protected virtual void UpdateCharacterController()
    {

        //var height = Mathf.Clamp(XROrigin.CameraInOriginSpaceHeight, 2, 1); //Devuelve un valor en un rango entre el minimo y maximo

        Vector3 center = XROrigin.CameraInOriginSpacePos; //Coge el valor central de la camara
        //center.y = height / 2f + characterController.skinWidth; //


        //playerCol.height = height; //Actualizamos la altura del character controller
        playerCol.center = center;



        Debug.Log("Posicion collider" + playerCol.transform.position);
        Debug.Log("Posicion rigid body" + rigidBody.transform.position);
        Debug.Log("Posicion camera offset" + cameraOffset.transform.position);

        /*
        if (XROrigin == null || characterController == null)
            return;

        moveVector = Vector3.zero;
        if (characterController.isGrounded)
        {
            moveVector += Physics.gravity;
        }

        var height = Mathf.Clamp(XROrigin.CameraInOriginSpaceHeight, driver.minHeight, driver.maxHeight); //Devuelve un valor en un rango entre el minimo y maximo

        Vector3 center = XROrigin.CameraInOriginSpacePos; //Coge el valor central de la camara
        center.y = height / 2f + characterController.skinWidth; //


        characterController.height = height; //Actualizamos la altura del character controller
        colider.height = characterController.height; //Actualizamos la altura del collider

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
        colider.center = characterController.center; //Actualizamos el centro del collider
        */
    }
}
