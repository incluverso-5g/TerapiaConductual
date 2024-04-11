using System;
using System.Globalization;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HandleOffloading : MonoBehaviour
{
    public float targetTime = 5f;
    public CameraCapture camCapture;
    public PoseBufferHandler poseBuffer;

    public int minFPS = 20;
    public int maxDelay = 300;
    private float meanRtt;
    private float meanFPS;
    private int countFrames;
    private float time = 0f;

    private bool isOffloading = false; 

    public UnityEvent onDisable;
    public UnityEvent onEnable;

    public Text debugRtt;
    public Text debugFps;

    public Text debugDelay;

    public GameObject debugHandler; 

    private float extraDelay = 0.0f; 

    private bool isDisabled = true; 
    void Start()
    {
        if (!String.IsNullOrEmpty(PlayerConfig.ExtraDelay))
        {
            extraDelay = float.Parse(PlayerConfig.ExtraDelay, CultureInfo.InvariantCulture);
        }

        targetTime = targetTime >= 5f ? targetTime : 5f;
        if(isOffloading) onDisable.Invoke();
    }

    public void SetOffloading(bool cond)
    {
        isOffloading = cond;
        if (!isOffloading) onEnable.Invoke(); 
    }

    public void AddFrame(float rtt)
    {
        countFrames += 1; 
        meanRtt = (meanRtt*(countFrames-1)+rtt)/ countFrames; 
    }

    void Update()
    {
        if (debugHandler)
        {
            if (debugHandler.activeSelf)
            {
                if (OVRInput.Get(OVRInput.RawButton.RThumbstickUp))
                {
                    extraDelay += 1f;
                    camCapture.NewDelay((int)(meanRtt + extraDelay));
                    poseBuffer.NewDelay((int)(meanRtt + extraDelay));
                }
                if (OVRInput.Get(OVRInput.RawButton.RThumbstickDown))
                {
                    extraDelay -= 1f;
                    camCapture.NewDelay((int)(meanRtt + extraDelay));
                    poseBuffer.NewDelay((int)(meanRtt + extraDelay));
                }
            }
        }
        time += Time.deltaTime;
        //Debug.Log("Mean RTT: " + meanRtt);
        meanFPS = countFrames / time;
        //Debug.Log("FPS: " + meanFPS.ToString("F2"));
        if (debugRtt) debugRtt.text = meanRtt.ToString("F2");
        if (debugFps) debugFps.text = meanFPS.ToString("F2");
        if (debugDelay) debugDelay.text = extraDelay.ToString("F2");

        if (time >= targetTime)
        {
            if (meanRtt < maxDelay && meanFPS > minFPS)
            {
                camCapture.NewDelay((int)(meanRtt + extraDelay));
                poseBuffer.NewDelay((int)(meanRtt + extraDelay));
                if (isDisabled && !isOffloading)
                {
                    isDisabled = false;
                    onEnable.Invoke();
                    Debug.Log("ENABLING OFFLOADING");
                }
            }
            else if (!isDisabled && isOffloading)
            {
                isDisabled = true;
                onDisable.Invoke();
                Debug.Log("DISABLING OFFLOADING");
            }
            time = 0f;
            meanRtt = 0f;
            countFrames = 0;
        }
    }
}
