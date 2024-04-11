using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CharacterMovementHelper1 : MonoBehaviour
{
    public XROrigin XROrigin;
    public CharacterController characterController;
    public CharacterControllerDriver driver;
    public CapsuleCollider colider;
    public GameObject cameraOffset;

    Vector3 moveVector;
    private float playerSpeed = 2.0f;
    private float gravityValue = -9.81f;

    private Vector3 headsetposAnt;
    private Vector3 headsetposAct;
    private Vector3 controllerposAnt;
    private Vector3 controllerposAct;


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

        moveVector = Vector3.zero;
        if (characterController.isGrounded) {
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
    }


    private void OnTriggerEnter(Collider other)
    {
        characterController.detectCollisions = true;
        //Debug.Log("Choca");

    }

}
