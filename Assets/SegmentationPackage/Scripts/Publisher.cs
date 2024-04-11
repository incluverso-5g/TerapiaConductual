using UnityEngine;
using UnityEngine.UI;

using System.Runtime.InteropServices;
using System;

public class Publisher
{
    private string ip = "127.0.0.1";
    // Target Port
    private string port = "8000";
    // Binding type
    private string connection_type = "tcp";

    private bool multithreading = false;

    // Stores the full IP
    private string full_ip;

    // Topic to advertise
    private string topic = "Topic";

    public Publisher(string ip_ = "127.0.0.1", string port_ = "8000", string connection_type_ = "tcp", string topic_ = "Topic", bool multithreading_ = false)
    {
        ip = ip_;
        port = port_;
        connection_type = connection_type_;
        topic = topic_;
        multithreading = multithreading_;
    }

    public Publisher(string endpoint_ = "tcp://127.0.0.1:8000", string topic_ = "Topic", bool multithreading_ = false)
    {
        topic = topic_;
        multithreading = multithreading_;
        // Get the full IP
        full_ip = endpoint_;
    }


    // Start is called before the first frame update
    public bool Init()
    {
        // Initialize the advertizer to the specific topic
        if (AlgaPlugin_Interface.AdvertiseTopic(topic, full_ip, false) != 0) return false;
        return true; 
    }

    // Update is called once per frame
    public void SendMsg(IntPtr img, int width, int height, int channels, bool compression, bool resize, int targetWidth, bool flip = false, bool toBGR = true)
    {
        // Send the new frame
        AlgaPlugin_Interface.PublishImg(topic, compression, img, width, height, channels, resize, targetWidth, flip, toBGR);
    }

    public void SendMsg(string data)
    {
        // Send the new frame
        AlgaPlugin_Interface.PublishMetadata(topic, data);
    }

    public void Finish()
    {
        AlgaPlugin_Interface.StopPublisher(topic);
    }
}
