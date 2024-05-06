using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CopyTransform : MonoBehaviour
{
    void Start()
    {
        //this.transform.SetPositionAndRotation(Camera.main.transform.position, Camera.main.transform.rotation);


        this.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(this.transform.rotation.eulerAngles.x, Camera.main.transform.eulerAngles.y, Camera.main.transform.eulerAngles.z));
        
    }

}

