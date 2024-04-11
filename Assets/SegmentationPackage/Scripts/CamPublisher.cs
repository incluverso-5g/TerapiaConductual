using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class CamPublisher : MonoBehaviour
{
    public CameraCapture capture;

    // Dimensional info
    private int width = 0;
    private int height = 0;
    private int channels = 0;

    void OnDestroy()
    {
        AlgaPlugin_Interface.StopPublisher(topic);
        isRunning = false;
        t.Join();
    }

    public string ip = "127.0.0.1";
    // Target Port
    public string port = "8000";

    public bool overrideURI = false;

    // Binding type
    public string connection_type = "tcp";

    // Topic to advertise
    public string topic = "Topic";

    // Set to true if we want the images to be compressed
    public bool JPEGCompression = false;

    public bool toBGR = false;

    public bool flip = true;

    public bool multithreading = false;

    public bool resize = true;

    public int targetWidth = 640;

    public int sendEvery = 0;
    private int c_sendEvery = 0;

    // Stores the full IP
    private string full_ip;

    Publisher publisher;
    private bool isConnected = false;

    private bool isInit = false;

    private Thread t;
    private bool isRunning = false;

    //private IntPtr ptr = IntPtr.Zero;
    GCHandle pixelHandle;

    public Text debugPub;

    // Use this for initialization
    void InitPublisher()
    {
        if (!String.IsNullOrEmpty(PlayerConfig.HandsIP) && !String.IsNullOrEmpty(PlayerConfig.HandsPub) && !overrideURI)
        {
            ip = PlayerConfig.HandsIP;
            port = PlayerConfig.HandsPub;
        }

        // Get the full IP for binding
        full_ip = connection_type + "://" + ip + ":" + port;
        if (debugPub) debugPub.text = full_ip;
        Debug.Log("Full IP pub:" + full_ip);
        // Initialize the advertizer to the specific topic
        publisher = new Publisher(full_ip, topic, multithreading); ;
        isConnected = publisher.Init();
        if (!isConnected) this.enabled = false;

        // Get the resolution
        height = capture.GetHeight();
        width = capture.IsStereo() ? 2 * capture.GetWidth() : capture.GetWidth();
        channels = 4;

        // Initialize the texture

        // Connect to camera capture
        capture.AddPublisher(this);

        isInit = true;
    }

    public bool IsConnected()
    {
        return isConnected;
    }
    public bool IsReady()
    {
        // Is ready when the camera has been initialized and the correct resolution was stored
        return capture.IsReady();
    }

    public int GetHeight() { return height; }
    public int GetWidth() { return width; }
    public int GetChannels() { return channels; }

    // Update is called once per frame
    public void Update()
    {
        if (!isInit && IsReady())
        {
            InitPublisher();
            InitThread();
        }
    }

    void InitThread()
    {
        isRunning = true;
        t = new Thread(GetMask);
        t.Start();
        Debug.Log("Thread init");
    }


    void OnApplicationQuit()
    {
        //Free handle
        isRunning = false;
        t.Join();
    }

    void GetMask()
    {
        while (isRunning)
        {
            if (isInit)
            {
                Color32[] img = capture.GetImgCopy();
                if (img != null)
                {
                    GCHandle pixelHandle = GCHandle.Alloc(img, GCHandleType.Pinned);
                    try
                    {
                        IntPtr ptr = pixelHandle.AddrOfPinnedObject();
                        Publish(ptr);
                    }
                    finally
                    {
                        pixelHandle.Free(); // Ensure to free the GCHandle
                    }
                }
            }
        }
    }

    public void Publish(IntPtr ptr)
    {
        if (ptr != IntPtr.Zero)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            publisher.SendMsg(ptr, width, height, channels, JPEGCompression, resize, targetWidth, !flip, toBGR);
#else
            publisher.SendMsg(ptr, width, height, channels, JPEGCompression, resize, targetWidth, flip, toBGR);
#endif
            //ptr = IntPtr.Zero;
        }
    }
}
