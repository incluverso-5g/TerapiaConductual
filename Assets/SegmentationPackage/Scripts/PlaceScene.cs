using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlaceScene : MonoBehaviour
{
    public int id = 100;
    public float size = 0.14f;
    public GameObject referenceCamera;
    public int target = 100; 
    private int count = 0;
    private Vector3 meanTVec = Vector3.zero;
    private Vector3 meanRVec = Vector3.zero;
    private bool reset = false;
    public GameObject arucoSprite;
    public GameObject arucoOrigin;
    public GameObject scanMe;

    [SerializeField]
    public UnityEvent OnArucoDetected;

    [SerializeField]
    public UnityEvent OnReset;

    void Start()
    {
        if (referenceCamera == null) this.enabled = false; 
    }

    void Update()
    {
        if (Input.GetKeyDown("m")) Reset(); 
    }

    public Quaternion ToRotation(Vector3 rvec)
    {
        // Convert the vector from left-handed to right-handed
        Vector3 angleAxis = new Vector3(rvec.x, rvec.y, rvec.z);
        Vector3 unitVector = angleAxis.normalized;
        float angle = -angleAxis.magnitude;

        // Convert from axis-angle to quaternion
        Quaternion rotation;
        float sinHalfAngle = Mathf.Sin(angle / 2);
        rotation.x = unitVector.x * sinHalfAngle;
        rotation.y = unitVector.y * sinHalfAngle;
        rotation.z = unitVector.z * sinHalfAngle;
        rotation.w = Mathf.Cos(angle / 2);

        // Re-orient to put the y axis up
        rotation *= Quaternion.Euler(90f, 0f, 0f);

        return rotation;
    }

    void UpdateObjectPos(GameObject obj, Vector3 tvec, Vector3 rvec)
    {
        var parent = obj.transform.parent;
        Vector3 originalRot = obj.transform.localEulerAngles;
        //Vector3 rvec = new Vector3(-pose.rx, pose.ry, -pose.rz);

        obj.transform.SetParent(referenceCamera.transform);
        obj.transform.localRotation = ToRotation(rvec);

        // The extrensics we get from the AruCo library are relative to the left camera. We have to 
        // get the corresponding ones relative to the HMD (zigRoot)
        obj.transform.localPosition = tvec;// + new Vector3(-0.030f, 0f, -0.10f);

        obj.transform.SetParent(parent);
        obj.transform.localEulerAngles = new Vector3(originalRot.x, obj.transform.localEulerAngles.y, originalRot.z);
    }

    public void AddPose(Vector3 t, Vector3 v)
    {
        if (reset == true && arucoOrigin != null)
        {
            count++;
            UpdateObjectPos(arucoOrigin, t, v);
            meanRVec = (meanRVec * (count - 1) + arucoOrigin.transform.eulerAngles) / (count);
            meanTVec = (meanTVec * (count - 1) + arucoOrigin.transform.position) / (count);
            if (count >= target)
            {
                this.transform.position = meanTVec;
                this.transform.rotation = Quaternion.Euler(meanRVec);
                arucoOrigin.transform.position = meanTVec;
                arucoOrigin.transform.rotation = Quaternion.Euler(meanRVec);
                count = 0;
                meanRVec = Vector3.zero;
                meanRVec = Vector3.zero;
                if (arucoSprite != null)arucoSprite.GetComponent<SpriteRenderer>().enabled = false;
                if (scanMe != null) scanMe.SetActive(false);
                reset = false;
                OnArucoDetected.Invoke(); 
            }
        }
    }

    public void Reset()
    {
        if (this.enabled == true)
        {
            reset = true;
            meanTVec = Vector3.zero;
            meanRVec = Vector3.zero;
            if (arucoSprite != null)
            {
                arucoSprite.GetComponent<SpriteRenderer>().color = Color.red;
                arucoSprite.GetComponent<SpriteRenderer>().enabled = true;
            }
            if (scanMe != null) scanMe.SetActive(true);
            OnReset.Invoke();
        }
    }

    public void SoftReset()
    {
        if (reset == false)
        {
            OnReset.Invoke();
            OnArucoDetected.Invoke();
        }
    }



}
