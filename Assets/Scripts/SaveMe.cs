using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using System;
using System.IO;

public class SaveMe : MonoBehaviour
{
    string LogUrl;
    string VideoUrl;
    string state;
    string segment;
    long duration;
    long start;
    RenderTexture texturetoview;
    GameObject camera;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    /*
    public void WriteSSCQ(int points)
    {
        using (StreamWriter sw = File.AppendText(LogUrl))
        {
            sw.WriteLine((DateTime.Now.TimeOfDay.TotalMilliseconds * 1000000).ToString() + "," + segment + "," + VideoUrl + "," + "questionnaire," + "SSCQE" + "," + points.ToString());

        }
    }
    

    // Update is called once per frame
    void Update()
    {
        Vector3 cabeza = camera.transform.eulerAngles;
        state = (GetComponent<VideoPlayer>().isPlaying ? "video" : "IDLE");
        using (StreamWriter sw = File.AppendText(LogUrl))
        {
            sw.WriteLine((DateTime.Now.TimeOfDay.TotalMilliseconds * 1000000).ToString() + "," + segment + "," + VideoUrl + "," + state + ",LOOK_AT," + cabeza.x + "," + cabeza.y + "," + cabeza.z);
        }
        if (GetComponent<VideoPlayer>().frame > duration)
        {
            GetComponent<VideoPlayer>().Stop();
        }
    }
    */
}
