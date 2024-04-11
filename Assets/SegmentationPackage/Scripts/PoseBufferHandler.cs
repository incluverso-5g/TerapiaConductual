using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PoseBufferHandler : MonoBehaviour
{
    private Transform targetTransform;
    public OVRCameraRig cameraRig;

    [SerializeField]
    public enum Side
    {
        Left,
        Right,
        Center
    }

    public Side camSide;

    public CameraCapture camCapture;

    [Range(0, 5000)]
    public int msDelay = 60;

    [Range(0f, 150f)]
    public float speed = 1f;

    public Text debugPose;


    private bool isReady = false;

    private int framesDelay;
    private List<KeyPose> buffer = new List<KeyPose>();

    UnityEngine.XR.XRNodeState centerEye;

    private float customDelta; // = Time.fixedDeltaTime;
    private KeyPose pose;

    // Use this for initialization
    void Start()
    {
        if (camCapture != null) msDelay = camCapture.GetCalibration().timeDelay + camCapture.targetDelay;


        customDelta = Time.fixedDeltaTime;
        framesDelay = (int)(msDelay / (customDelta * 1000f));

        Application.onBeforeRender += OnBeforeRender;

        if (camSide == Side.Left)
        {
            targetTransform = cameraRig.leftEyeAnchor;
        }
        if (camSide == Side.Right)
        {
            targetTransform = cameraRig.rightEyeAnchor;
        }
        if (camSide == Side.Center)
        {
            targetTransform = cameraRig.centerEyeAnchor;
        }
    }

    private void OnValidate()
    {
        framesDelay = (int)(msDelay / (customDelta * 1000f));
        buffer.Clear();
    }

    public void NewDelay(int delay)
    {
        if (delay > -1000)
        {
            if (camCapture != null) msDelay = camCapture.GetCalibration().timeDelay + delay;
            if (debugPose) debugPose.text = msDelay.ToString("F2");
            framesDelay = (int)(msDelay / (customDelta * 1000f));
            while (Count() > framesDelay)
            {
                buffer.RemoveAt(0);
            }
        }
        else
        {
            framesDelay = 0;
            buffer.Clear();
        }
    }

    private void GetPose()
    {
        if (targetTransform != null)
        {
            pose.position = targetTransform.localPosition;
            pose.orientation = targetTransform.localRotation;
        }
    }

    // Update is called once per frame
    void OnBeforeRender()
    {
        if (this)
        {
            if (framesDelay == 0)
            {
                GetPose();
                Apply(pose);
            }
            else
            {
                GetPose();
                AddToBuffer();
                Apply(buffer[0]);
                if (Count() > framesDelay) RemoveFirst();
            }
        }
    }

    /*void FixedUpdate()
    {
        Debug.Log("FIXED Count: " + buffer.Count);
        if (framesDelay == 0)
        {
            GetPose();
            ApplyFixed(pose);
        }
        else
        {
            GetPose();
            AddToBuffer();
            ApplyFixed(buffer[0]);
            if (Count() > framesDelay) RemoveFirst();
        }
    }*/

    int Count()
    {
        return buffer.Count;
    }

    void AddToBuffer()
    {
        buffer.Add(new KeyPose(pose.orientation, pose.position));
    }

    void ApplyFixed(KeyPose p)
    {
        transform.localRotation = p.orientation;
        transform.localPosition = p.position;
    }

    void Apply(KeyPose p)
    {
        transform.localRotation = p.orientation;
        transform.localPosition = p.position;
    }

    void RemoveFirst()
    {
        buffer.RemoveAt(0);
    }
}
