using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


public class PlayerMovement : MonoBehaviour
{
    public CharacterController characterController;

    private Vector3 playerVelocity;
    private float playerSpeed = 5f;
    private bool groundedPlayer;
    //private float jumpHeight = 1f;
    private float gravityValue;

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        groundedPlayer = characterController.isGrounded;
        if (groundedPlayer && playerVelocity.y <0) {
            playerVelocity.y = 0f;
        }

        Vector3 move = new Vector3(horizontal, 0f, vertical).normalized;
        characterController.Move(move * playerSpeed * Time.deltaTime);

        if (move != Vector3.zero) {
            gameObject.transform.forward = move;
        }

        playerVelocity.y += gravityValue * Time.deltaTime;
        characterController.SimpleMove(playerVelocity * Time.deltaTime);

        /*
        if (characterController.isGrounded) {
            Debug.Log("Esta en el suelo");
        }
        */
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Debug.Log("Choca con " + hit.gameObject);
    }

}
