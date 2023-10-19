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
    //private CapsuleCollider capsuleColider;

    private float playerSpeed = 2.0f;
    private float gravityValue = -9.81f;

    private Vector3 headsetposAnt;
    private Vector3 headsetposAct;
    private Vector3 controllerposAnt;
    private Vector3 controllerposAct;


    // Start is called before the first frame update
    void Start()
    {
        XROrigin = GetComponent<XROrigin>(); //El XR Origin que hemos inicializado
        characterController = GetComponent<CharacterController>(); //Controlador
        driver = GetComponent<CharacterControllerDriver>(); //Controla la altura del CharacterController
        //capsuleColider = GetComponent<CapsuleCollider>();

        headsetposAnt = XROrigin.CameraInOriginSpacePos;
        controllerposAnt = characterController.transform.position;
        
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

        //headsetposAct = XROrigin.CameraInOriginSpacePos;

        var height = Mathf.Clamp(XROrigin.CameraInOriginSpaceHeight, driver.minHeight, driver.maxHeight); //Devuelve un valor en un rango entre el minimo y maximo
        //Vector3 posXROrigin = XROrigin.transform.position;

        //Vector3 move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        //characterController.Move(move * playerSpeed * Time.deltaTime);

        Vector3 center = XROrigin.CameraInOriginSpacePos; //Coge el valor central de la camara
        //Vector3 center = XROrigin.transform.position;
        center.y = height / 2f + characterController.skinWidth; //

        //Vector3 direction = XROrigin;
        //characterController.transform.position = center;
        
        characterController.height = height;
        //capsuleColider.height = characterController.height;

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

    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        characterController.detectCollisions = true;
        Debug.Log("Choca");
    }
}
