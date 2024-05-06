using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class PosCaritas : MonoBehaviour
{
    Camera cam;
    Vector3 pos;
    Quaternion rot;
    Quaternion rot_cam;

    public GameObject contenta;
    public GameObject media;
    public GameObject triste;

    void Start()
    {
        cam = Camera.main;

        contenta = GameObject.Find("CaraContenta");
        media = GameObject.Find("CaraMedia");
        triste = GameObject.Find("CaraTriste");
        transform.position += cam.transform.position;

        Quaternion cameraRotation = cam.transform.rotation;
        transform.rotation = cameraRotation;
        //transform.Rotate(new Vector3(0,cam.transform.eulerAngles.y,0));
        //transform
        /*pos = cam.transform.position;
        pos.z += 20.0f;
        this.transform.position = pos;

        transform.rotation = cam.transform.rotat*/
        /*
        rot_cam = cam.transform.rotation;
        this.transform.rotation = rot_cam;


        /*
        Vector3 contentaOffset = Quaternion.Euler(0, -45, 0) * cam.transform.forward * 20.0f;
        contenta.transform.position = cam.transform.position + contentaOffset;

        pos = cam.transform.position + cam.transform.forward * 20.0f;
        media.transform.position = pos;

        Vector3 tristeOffset = Quaternion.Euler(0, 45, 0) * cam.transform.forward * 20.0f;
        triste.transform.position = cam.transform.position + tristeOffset;
        

        pos = cam.transform.position + cam.transform.forward * 20.0f;
        media.transform.position = pos;

        Vector3 contentaOffset = Quaternion.Euler(0, -45, 0) * cam.transform.right * 20.0f;
        contenta.transform.position = cam.transform.position + contentaOffset;

        Vector3 tristeOffset = Quaternion.Euler(0, 45, 0) * -cam.transform.right * 20.0f;
        triste.transform.position = cam.transform.position + tristeOffset;
        */
    }

    void Update()
    {
        

    }

}
