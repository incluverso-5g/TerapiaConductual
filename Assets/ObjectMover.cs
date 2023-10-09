using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ObjectMover : MonoBehaviour
{

    public float speed = 2.0f;
    public float maxHeight = 5.0f; // Maximum height the object can reach
    public float minHeight = 0.0f; // Minimum height the object can reach
    private bool movingUp = true; // Whether the object is currently moving up or down
    private static float altura;
    private GameObject Plane;
    private Plane plano;


    void Update()
    {
        
        // Move the object up or down
        if (movingUp)
            transform.Translate(Vector3.up * speed * Time.deltaTime);
        else
            transform.Translate(Vector3.down * speed * Time.deltaTime);
        // Check if the object has reached the maximum or minimum height
        if (transform.position.y >= maxHeight)
        {
            movingUp = false;
        }
        else if (transform.position.y <= minHeight)
        {
            movingUp = true;
        }
    }
}