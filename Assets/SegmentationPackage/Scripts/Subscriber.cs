using UnityEngine;
using UnityEngine.UI;

using System.Runtime.InteropServices;
using System;

public class Subscriber 
{
    // Image capture script
    private BasicCapture CaptureScript;

    // Target IP
    private string ip = "127.0.0.1";
    // Target Port
    private string port = "8000";
    // Binding type
    private string connection_type = "tcp";

    // Reception buffer size
    private int BufferSize = 1000;

    // Subscription topic
    private string topic = "Topic";

    private bool multithreading = false;

    // Stores the full ip
    private string full_ip;

    public Subscriber(string ip_ = "127.0.0.1", string port_ = "8000", string connection_type_ = "tcp", string topic_ = "Topic", bool multithreading_ = false)
    {
        ip = ip_;
        port = port_;
        connection_type = connection_type_;
        topic = topic_;
        multithreading = multithreading_;
        // Get the full IP
        full_ip = connection_type + "://" + ip + ":" + port;
    }

    public Subscriber(string endpoint_ = "tcp://127.0.0.1:8000", string topic_ = "Topic", bool multithreading_ = false)
    {
        topic = topic_;
        multithreading = multithreading_;
        // Get the full IP
        full_ip = endpoint_; 
    }

    // Start is called before the first frame update
    public bool Init()
    {
        
        // Subscribe to topic
        int result = AlgaPlugin_Interface.SubscribeTopic(topic, full_ip, false, multithreading);
        Debug.Log("RESULT: " + result);
        if (result != 0)
        {
            return false;
        }
        return true; 
    }

    public void Finish()
    {
        AlgaPlugin_Interface.StopSubscriber(topic);
    }

    public bool GetMsg(IntPtr outputPtr, bool resize = false, int targetWidth = 640)
    {
        return (AlgaPlugin_Interface.GetImg(topic, outputPtr, resize, targetWidth) == 0);
    }

    public bool GetMetaMsg(IntPtr outputPtr, out int outSize)
    {
        return (AlgaPlugin_Interface.GetMetadata(topic, outputPtr, out outSize)==0);
    }

    public bool IsMsg()
    {
        return AlgaPlugin_Interface.IsMsg(topic);
    }

    public float GetElapsed()
    {
        return AlgaPlugin_Interface.GetElapsed(topic);
    }
}

