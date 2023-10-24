using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR;

public class CharacterMovementHelper2 : MonoBehaviour
{
    private XROrigin XROrigin;
    private Camera mainCamera;
    private CharacterController characterController;
    private CharacterControllerDriver driver;
    //private TrackedReference track;
    //private CapsuleCollider capsuleColider;
    //private TrackedPoseDriver posInput;
    public InputAction positionAction;

    public Transform leftEyeAnchor { get; private set; }


    void Start()
    {
        XROrigin = GetComponent<XROrigin>(); //El XR Origin que hemos inicializado
        characterController = GetComponent<CharacterController>(); //Controlador
        driver = GetComponent<CharacterControllerDriver>(); //Controla la altura del CharacterController
        mainCamera = GetComponent<Camera>();
        //track = GetComponent<TrackedReference>();
        //capsuleColider = GetComponent<CapsuleCollider>();
        
        //posInput = GetComponent<TrackedPoseDriver>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCharacterController();
        //Debug.Log("Posicion de la camara es:" + transform.position);
    }


    // <summary>
    // Updates the <see cref="CharacterController.height"/> and <see cref="CharacterController.center"/>
    // based on the camera's position.
    // </summary>
    protected virtual void UpdateCharacterController()
    {
        //Vector3 centro = mainCamera.transform.position;

        //var height = Mathf.Clamp(XROrigin.CameraInOriginSpaceHeight, driver.minHeight, driver.maxHeight); //Devuelve un valor en un rango entre el minimo y maximo

        //Vector3 center = transform.position; //Coge el valor central de la camara
        //center.y = height / 2f + characterController.skinWidth; //

        //characterController.height = height;
        //characterController.transform.position = center;
        //characterController.center = center;

    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Colision");
    }

}
