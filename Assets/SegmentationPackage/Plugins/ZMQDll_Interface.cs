using System.Runtime.InteropServices;
using System;

using UnityEngine;

public class AlgaPlugin_Interface
{

#if UNITY_ANDROID && !UNITY_EDITOR
    const string pluginName = "alga-android";
#else
    const string pluginName = "AlgaPlugin";
#endif
    // For log printing
    private static void LogError(string where, int error)
    {
        if (error != 0 && error != 3 && error != 5)
        {
            Debug.LogError("[AlgaPlugin:" + where + "] Error Code : " + error);
        }
        else if (error == 3)
        {
            Debug.LogWarning("[AlgaPlugin:" + where + "] Error Code : " + error);
        }
    }

    // Initialize subscriber for specific topic
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int subscribeTopic(string topic, string ip, bool bind = false, bool multithreading = true);
    public static int SubscribeTopic(string topic, string ip, bool bind = false, bool multithreading = true)
    {
        int error = subscribeTopic(topic, ip, bind, multithreading);
        LogError("SubscribeTopic", error);
        return error;
    }

    // Initialize advertiser for specific topic
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int advertiseTopic(string topic, string ip, bool bind = false);
    public static int AdvertiseTopic(string topic, string ip, bool bind = false)
    {
        int error = advertiseTopic(topic, ip, bind);
        LogError("AdvertiseTopic", error);
        return error;
    }

    // Initialize frame capture
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern bool initFrameCapture();
    public static bool InitFrameCapture()
    {
        bool result = initFrameCapture();
        if (!result)
        {
            Debug.LogError("[AlgaPlugin:InitFrameCapture] Was not correctly initialized . . .");
        }
        return result;
    }

    // Stop frame capture from webcam
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern bool stopFrameCapture();
    public static bool StopFrameCapture()
    {
        bool result = stopFrameCapture();
        if (!result)
        {
            Debug.LogError("[AlgaPlugin:StopFrameCapture] Was not correctly closed . . .");
        }
        return result;
    }

    // Get height of camera's resolution
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int getHeight();
    public static int GetCVHeight()
    {
        return getHeight();
    }

    // Get width of camera´s resolution
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int getWidth();
    public static int GetCVWidth()
    {
        return getWidth();
    }

    // Get number of channels captured from camera
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int getChannels();
    public static int GetCVChannels()
    {
        return getChannels();
    }

    // Return if the camera is active and capturing
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern bool isCapturing();
    public static bool IsCapturing()
    {
        return isCapturing();
    }

    // Stops the subscriber of the specific topic
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int stopSubscriber(string topic);
    public static int StopSubscriber(string topic)
    {
        int error = stopSubscriber(topic);
        LogError("StopSubscriber", error);
        return error;
    }

    // Stops all the active subscribers
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int stopAllSubscribers();
    public static int StopAllSubscribers()
    {
        int error = stopAllSubscribers();
        LogError("StopAllSubscribers", error);
        return error;
    }

    // Stops the publisher of the specific topic
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int stopPublisher(string topic);
    public static int StopPublisher(string topic)
    {
        int error = stopPublisher(topic);
        LogError("StopPublisher", error);
        return error;
    }

    // Stops all the active publishers
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int stopAllPublishers();
    public static int StopAllPublishers()
    {
        int error = stopAllPublishers();
        LogError("StopAllPublishers", error);
        return error;
    }

    // Finish both subscribers and publishers
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern void finishAll();
    public static void FinishAll()
    {
        finishAll();
    }

    // Check if there is any msg ready on the subscriber of a specific topic
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern bool isMsg(string topic);
    public static bool IsMsg(string topic)
    {
        return isMsg(topic);
    }

    // Check if the specific subscriber is connected
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern bool isSubscriberConnected(string topic);
    public static bool IsSubscriberConnected(string topic)
    {
        return isSubscriberConnected(topic);
    }

    // Check if the specific publisher is connected
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern bool isPublisherConnected(string topic);
    public static bool IsPublisherConnected(string topic)
    {
        return isPublisherConnected(topic);
    }

    // Get the received msg from the subscriber
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int getImg(string topic, IntPtr outputPtr, bool resize = false, int targetWidth = 640);
    public static int GetImg(string topic, IntPtr outputPtr, bool resize = false, int targetWidth = 640)
    {
        int error = getImg(topic, outputPtr, resize, targetWidth);
        LogError("GetImg", error);
        return error;
    }

    // Get the received msg from the subscriber
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int getImgStereo(string topic, IntPtr leftPtr, IntPtr rightPtr, bool resize = false, int targetWidth = 640);
    public static int GetImg(string topic, IntPtr leftPtr, IntPtr rightPtr, bool resize = false, int targetWidth = 640)
    {
        int error = getImgStereo(topic, leftPtr, rightPtr, resize, targetWidth);
        LogError("GetImg", error);
        return error;
    }

        
    // Get the received meta msg from the subscriber
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int getMetadata(string topic, IntPtr outputPtr, out int outSize);
    public static int GetMetadata(string topic, IntPtr outputPtr, out int outSize)
    {
        int error = getMetadata(topic, outputPtr, out outSize);
        LogError("GetMetada", error);
        return error;
    }
    

    // Get last elapsed time
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern float getElapsed(string topic);
    public static float GetElapsed(string topic)
    {
        return getElapsed(topic);
    }


    // Get a frame from the webcam
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int getFrame(IntPtr outputPtr);
    public static int GetFrame(IntPtr outputPtr)
    {
        int error = getFrame(outputPtr);
        LogError("GetFrame", error);
        return error;
    }

    // Publish a msg to a topic
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int publishImg(string topic, bool compress, IntPtr inputPtr, int width, int height, int channels, bool resize = false, int targetWidth = 640, bool flip = false, bool toBGR = true);
    public static int PublishImg(string topic, bool compress, IntPtr inputPtr, int width, int height, int channels, bool resize = false, int targetWidth = 640, bool flip = false, bool toBGR = true)
    {
        int error = publishImg(topic, compress, inputPtr, width, height, channels, resize, targetWidth, flip, toBGR);
        LogError("PublishImg", error);
        return error;
    }

    // Publish a meta msg to a topic
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int publishMetada(string topic, string inputPtr);
    public static int PublishMetadata(string topic, string inputPtr)
    {
        int error = publishMetada(topic, inputPtr);
        LogError("PublishMetadata", error);
        return error;
    }

    // Publish from the webcam capture from OpenCV
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int publishFromCapture(string topic, bool compress, bool resize = false, int targetWidth = 640, bool flip = false, bool toBGR = true);
    public static int PublishFromCapture(string topic, bool compress, bool resize = false, int targetWidth = 640, bool flip = false, bool toBGR = true)
    {
        int error = publishFromCapture(topic, compress, resize, targetWidth, flip, toBGR);
        LogError("PublishFromCapture", error);
        return error;
    }

    // Init internal loop for webcam images pubishing using openCV
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int initAutomaticPublish(string topic, bool bind, bool compress);
    public static int InitAutomaticPublish(string topic, bool bind, bool compress)
    {
        int error = initAutomaticPublish(topic, bind, compress);
        LogError("InitAutomaticPublish", error);
        return error;
    }

    // Stops the loop
    [DllImport(pluginName, CallingConvention = CallingConvention.Cdecl)]
    private static extern int stopAutomaticPublish(string topic);
    public static int StopAutomaticPublish(string topic)
    {
        int error = stopAutomaticPublish(topic);
        LogError("StopAutomaticPublish", error);
        return error;
    }

}