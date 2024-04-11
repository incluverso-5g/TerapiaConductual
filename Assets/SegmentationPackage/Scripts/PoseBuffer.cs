using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct KeyPose
{
    public KeyPose(Quaternion o, Vector3 p)
    {
        orientation = o; 
        position = p; 
    }
    public Quaternion orientation;
    public Vector3 position;
}

public class PoseBuffer : MonoBehaviour {

    [Range(0, 5000)]
    public int msDelay = 60;

    [Range(0f, 150f)]
    public float speed = 1f; 

    private bool isReady = false;

    private int framesDelay; 
    private List<KeyPose> buffer = new List<KeyPose>();

    UnityEngine.XR.XRNodeState centerEye;

    private float customDelta; // = Time.fixedDeltaTime;
    private KeyPose pose;
    
    // Use this for initialization
    void Start()
    {
        customDelta = Time.fixedDeltaTime; 
        framesDelay = (int)(msDelay / (customDelta * 1000f));
      
        Application.onBeforeRender += OnBeforeRender;
    }
    
    private void OnValidate()
    {
        framesDelay = (int)(msDelay / (customDelta * 1000f));
        buffer.Clear();
    }

    private void GetPose()
    {
        pose.position = UnityEngine.XR.InputTracking.GetLocalPosition(UnityEngine.XR.XRNode.Head);
        pose.orientation = UnityEngine.XR.InputTracking.GetLocalRotation(UnityEngine.XR.XRNode.Head); 
    }

    // Update is called once per frame
    void OnBeforeRender()
    {
        Debug.Log("ts render: " + Time.time.ToString("F6"));
        if (framesDelay == 0)
        {
            GetPose();
            ApplyDirect(); 
        }
        else
        {
            GetPose();
            AddToBuffer();
            ApplyPose();
            if (Count() > framesDelay) RemoveFirst();
        }
	}

    void FixedUpdate()
    {
        /*if (framesDelay == 0)
        {
            GetPose();
            ApplyDirect();
        }
        else
        {
            if (Count() >= framesDelay) ApplyPose();
            GetPose();
            AddToBuffer();
            if (Count() > framesDelay) RemoveFirst();
        }*/
        OnBeforeRender();
    }

    int Count()
    {
        return buffer.Count; 
    }

    void AddToBuffer()
    {
        buffer.Add(new KeyPose(pose.orientation, pose.position));
    }

    void ApplyPose()
    {
        var p = buffer[0];
        this.transform.localRotation = p.orientation;
        this.transform.localPosition = pose.position; 
        // UnityEngine.XR.InputTracking.GetLocalPosition(UnityEngine.XR.XRNode.Head); 
    }

    void ApplyDirect()
    {
        this.transform.localRotation = pose.orientation;
        this.transform.localPosition = pose.position;
    }

    void RemoveFirst()
    {
        buffer.RemoveAt(0);
    }
}
