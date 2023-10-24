using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CapsuleColliderMovement : MonoBehaviour
{
    public CapsuleCollider colider;
    public Camera camara;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        colider.transform.position = camara.transform.position;
    }
}
