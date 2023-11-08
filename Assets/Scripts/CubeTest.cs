using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using SocketIO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;


public class CubeTest: MonoBehaviour
{
    SocketIOComponent socket;
    JSONObject joinMsg;

    public string ini_file = "TerapiaEscaleras.ini";
    public string device = "hmd_generic";
    public string socketio_uri = "ws://138.4.33.114:3000/socket.io/?EIO=4&transport=websocket";
    public bool socketio_enable = true;

    public string escena = "EscenariosNeutros";

    public string videoUrl = "AtardecerPlaya.mp4";
    public VideoPlayer videoPlayer;

    public string test_tag = "";
    public string uri = "";
    public string user_id = "";
    public string status = "idle";

    bool started = false;

    void Awake()
    {
        Debug.Log("Starting");
        DontDestroyOnLoad(GameObject.Find("SocketIO"));
        socket = GameObject.Find("SocketIO").GetComponent<SocketIOComponent>();
        DontDestroyOnLoad(this.gameObject);
        ReadConfigFile();
        if (socketio_enable)
            socket.url = socketio_uri;
        joinMsg = new JSONObject(JSONObject.Type.OBJECT);
        joinMsg.AddField("group", device);
    }

    void LateStart()
    {
        if (started)
            return;
        started = true;

        if (socketio_enable)
        {
            Debug.Log("Connecting to SocketIO at " + socketio_uri);

            socket.On("open", onOpen);
            socket.On("dr_command", onDrCommand);
            socket.Connect();
        }
        else
        {
            Debug.Log("Launching escene");
            
#if UNITY_ANDROID && !UNITY_EDITOR
                Debug.Log("Entra en cambio de escena");
                uri = escena;
#else
                uri = "D:/mgm/ModelosEscalera/Assets/EscenasEscaleras/" + escena;
#endif
            launchUri();
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (!started)
            LateStart();
    }


    private void ReadConfigFile()
    {

#if UNITY_ANDROID && !UNITY_EDITOR
        ini_file = Application.persistentDataPath + "/"+ini_file;
#else
        ini_file = "D:/mgm/Miro360/" + ini_file;
#endif
        
        Debug.Log("Reading config file " + ini_file);

        //Open ini file
        INIParser ini = new INIParser();
        ini.OpenFromString(File.ReadAllText(ini_file));

        device = ini.ReadValue("SocketIO", "device", device);
        socketio_uri = ini.ReadValue("SocketIO", "uri", socketio_uri);
        socketio_enable = ini.ReadValue("SocketIO", "enable", socketio_enable);

        test_tag = ini.ReadValue("Defaults", "tag", test_tag);
        user_id = ini.ReadValue("Defaults", "user_id", user_id);
        //playlist = ini.ReadValue("Defaults", "playlist", playlist);

        ini.Close();
    }

    public void join()
    {

        Debug.Log("Joining socket");
        socket.Emit("join", joinMsg);
    }

    public void onOpen(SocketIOEvent e)
    {
        Debug.Log("Opening socket: " + e);
        join();
        reportStatus();
    }

    public void onDrCommand(SocketIOEvent e)
    {
        Debug.Log("Receiving dr_command: " + e);
        status = "processing command"; // To be overriden if everything goes ok
        if (e.data.HasField("tag") && e.data.HasField("uri") && e.data.HasField("user_id"))
        {
            test_tag = e.data.GetField("tag").str;
            uri = e.data.GetField("uri").str;
            user_id = e.data.GetField("user_id").str;
            launchUri();
        }
        reportStatus();
    }

    public void launchUri()
    {
            if (uri.EndsWith(".mp4"))
            {
                Debug.Log("Launching video" + uri);
#if UNITY_ANDROID && !UNITY_EDITOR
            videoPlayer.url = "/sdcard/Movies/EscenariosNeutrosCortado/" + uri;
#else
            videoPlayer.url = "C:/Users/mgm/Downloads/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/bin/EscenariosNeutrosCortado/" + uri;
#endif
            //videoPlayer.url = uri;
            Debug.Log("URL is assigned");
                videoPlayer.Prepare();
                Debug.Log("URL is prepared");
                videoPlayer.Play();
                Debug.Log("Video is playing");
        }
            else {
                Debug.Log("Launching: " + test_tag + " --> " + uri);
                SceneManager.LoadScene(uri);
                status = "ok";
            }     
    }

    public void reportStatus()
    {
        JSONObject reportMsg = new JSONObject(JSONObject.Type.OBJECT);
        reportMsg.AddField("group", device);
        reportMsg.AddField("time", DateTime.Now.ToString("h:mm:ss tt"));
        reportMsg.AddField("tag", test_tag);
        reportMsg.AddField("uri", uri);
        reportMsg.AddField("user_id", user_id);
        reportMsg.AddField("message", status);
        socket.Emit("dr_status", reportMsg);
    }
}
