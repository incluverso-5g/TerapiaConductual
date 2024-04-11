using UnityEngine;
using UnityEngine.UI;

using System.Runtime.InteropServices;
using System;
using System.Threading;
using System.IO;

public class CamSubscriber : MonoBehaviour
{

    // Image capture script
    public CameraCapture capture;

    public HandleOffloading offloadingHandler;

    public GameObject leftFrame;
    public GameObject rightFrame;

    // Target IP
    public string ip = "127.0.0.1";
    // Target Port
    public string port = "8000";
    public bool overrideURI = false;
    // Binding type
    public string connection_type = "tcp";

    // Subscription topic
    public string topic = "Topic";

    public bool multithreading = false;

    public bool resize = true;

    public bool isDivided = true;

    private int targetWidth = 640;

    // Stores the full ip
    private string full_ip;

    // Stores the received image as a texture
    private Texture2D maskTex;

    // Stores the received image as a Color32[] vector
    private Color32[] maskPixel32;
    private GCHandle maskPixelHandle;
    private IntPtr maskPixelPtr;
    private GCHandle maskByteHandle;
    private IntPtr maskBytePtr;

    // True when the graphic variables are initialized
    private bool wasInit = false;

    // Height and width of the received image
    private int height = 0;
    private int width = 0;

    private Subscriber subscriber;
    private bool isConnected = false;

    private GameObject debug;

    private Thread t;
    private bool isRunning = false;

    byte[] dataByte;

    public Text debugSub;

    public bool write2File = true;

    string path;
    StreamWriter logger; 

    // Start is called before the first frame update
    void Start()
    {
        if (!String.IsNullOrEmpty(PlayerConfig.HandsIP) && !String.IsNullOrEmpty(PlayerConfig.HandsSub) && !overrideURI)
        {
            ip = PlayerConfig.HandsIP;
            port = PlayerConfig.HandsSub;
        }

        // Get the full IP
        full_ip = connection_type + "://" + ip + ":" + port;
        if (debugSub) debugSub.text = full_ip;

        Debug.Log("Full IP sub:" + full_ip + ":" + full_ip.Length);
        // Subscribe to topic
        subscriber = new Subscriber(full_ip, topic, multithreading);
        isConnected = subscriber.Init();
        if (!isConnected)
        {
            this.enabled = false;
        }

        // This may change in the future but for this specific application, we are tight with the camera capture
        if (capture == null)
        {
            this.enabled = false;
        }
        string datetime = System.DateTime.Now.ToString("yyyy_MM_dd\\HH_mm_ss\\Z");
#if UNITY_EDITOR
        path = "Assets/Resources/offloading_logs" + datetime + ".txt";
#else
        path = Application.persistentDataPath + "/" + "offloading_logs" + datetime + ".txt";
#endif
        logger = new StreamWriter(path, false);
    }
    public bool IsConnected()
    {
        return isConnected;
    }

    // Initialize the textures and grpahic vectors
    void InitTexture(int width_, int height_)
    {
        // Store the dimensional info
        height = height_;
        if (!isDivided) width = width_;
        else width = width_ / 2;

        // Initialize the texture
        maskTex = new Texture2D(width, height, TextureFormat.RGB24, false);

        leftFrame.GetComponent<Renderer>().material.SetTexture("_MaskTex", maskTex);
        rightFrame.GetComponent<Renderer>().material.SetTexture("_MaskTex", maskTex);

        dataByte = maskTex.GetRawTextureData();

        // Get the pixel array from texture
        maskPixel32 = maskTex.GetPixels32();
        maskPixelHandle = GCHandle.Alloc(maskPixel32, GCHandleType.Pinned);
        maskPixelPtr = maskPixelHandle.AddrOfPinnedObject();
        maskByteHandle = GCHandle.Alloc(dataByte, GCHandleType.Pinned);
        maskBytePtr = maskByteHandle.AddrOfPinnedObject();

        // It was succesfully initialized
        wasInit = true;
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
        Debug.Log("Focus lost");
        //Free handle
        isRunning = false;
        t.Join();
        maskPixelHandle.Free();
    }

    void WriteRTT(float rtt)
    {
        logger.WriteLine(rtt + " " + (DateTime.Now.Ticks*0.0001));
        logger.Flush();
    }

    void GetMask()
    {
        while (isRunning)
        {
            if (subscriber.IsMsg())
            {
                var rtt = subscriber.GetElapsed();
                //Debug.Log("[Subscriber]: RTT time -  " + rtt);
                if(write2File)
                {
                    WriteRTT(rtt);
                }
                subscriber.GetMsg(maskPixelPtr, resize, targetWidth);
                if (offloadingHandler) offloadingHandler.AddFrame(rtt);
            }
        }
    }
    // Update is called once per frame
    public void Update()
    {
        // If grpahic vector were initialized
        if (wasInit)
        {
            // If the image is not empty
            if (maskPixelPtr != IntPtr.Zero)
            {
                // Assigned to the texture
                maskTex.SetPixels32(maskPixel32); // LoadRawTextureData(maskPixelPtr, width * height * 3);
                maskTex.Apply();
            }
        }
        else
        {
            // If the webcam is capturing the data already
            if (capture.IsReady())
            {
                // Initialized the texture and graphic vectors
                width = capture.IsStereo() ? 2 * capture.GetWidth() : capture.GetWidth();

                InitTexture(width, capture.GetHeight());
                if (isDivided) targetWidth = width;
                else targetWidth = width;
                InitThread();
            }
        }
    }

    void OnDestroy()
    {
        if (logger != null) logger.Close();
        AlgaPlugin_Interface.StopSubscriber(topic);
        isRunning = false;
        t.Join();
    }
}