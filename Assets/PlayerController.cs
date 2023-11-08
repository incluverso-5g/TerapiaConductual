using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotationSpeed = 300f;
    public float maxStepHeight = 0.3f; // Adjust according to your stairs
    public float slopeLimit = 45f;
    public float stepSmooth = 0.1f;

    public CapsuleCollider capsuleCollider;
    public Rigidbody rigidBody;
    private bool isClimbing;

    void Update()
    {
        if (isClimbing)
        {
            // Handle stair climbing logic here
            HandleStairClimbing();
        }
        else
        {
            // Handle regular movement logic here
            HandleRegularMovement();
        }
    }

    void HandleRegularMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(horizontal, 0f, vertical).normalized;
        Vector3 rotatedDirection = transform.TransformDirection(moveDirection);


        // Check for stairs
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, capsuleCollider.height * 0.5f + 0.1f))
        {
            if (hit.collider!=null)
            {
                // If the character is near stairs, enable climbing
                isClimbing = true;
                Debug.Log("Choca");
            }
        }
    }

    void HandleStairClimbing()
    {
        // Adjust for slope
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, 0.1f))
        {
            rigidBody.position -= new Vector3(0f, -stepSmooth, 0f);
        }

        RaycastHit hit45;

        if (Physics.Raycast(transform.position, transform.TransformDirection(1.5f, 0, 1), out hit45, 0.1f))
        {
            rigidBody.position -= new Vector3(0f, -stepSmooth, 0f);
        }

        RaycastHit hitLower45;

        if (Physics.Raycast(transform.position, transform.TransformDirection(-1.5f, 0, 1), out hitLower45, 0.1f))
        {
            rigidBody.position -= new Vector3(0f, -stepSmooth, 0f);
        }

        // Move the character controller
        //capsuleCollider.SimpleMove(moveDirection * moveSpeed);

        // Check for the end of stairs
        RaycastHit groundHit;
        if (!Physics.Raycast(transform.position, Vector3.down, out groundHit, capsuleCollider.height * 0.5f + 0.1f))
        {
            isClimbing = false; // Exit climbing mode when not on stairs
        }
    }
}
