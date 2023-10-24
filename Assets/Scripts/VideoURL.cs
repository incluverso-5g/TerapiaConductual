using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

public class VideoURL : MonoBehaviour
{
    public List<string> videoUrl;
    VideoPlayer videoPlayer;
    public int currentVideoIndex = 0;

    void Awake()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        videoUrl = new List<string>(new[] { "/sdcard/Movies/EscenariosNeutrosCortado/SalonCasa.mp4", "/sdcard/Movies/EscenariosNeutrosCortado/Montaña.mp4", "/sdcard/Movies/EscenariosNeutrosCortado/AtardecerPlaya.mp4", "/sdcard/Movies/EscenariosNeutrosCortado/MiradorTerraza.mp4" });

#else
        videoUrl = new List<string>(new[] { "C:/Users/mgm/Downloads/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/bin/EscenariosNeutrosCortado/SalonCasa.mp4", "C:/Users/mgm/Downloads/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/bin/EscenariosNeutrosCortado/Montaña.mp4", "C:/Users/mgm/Downloads/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/bin/EscenariosNeutrosCortado/AtardecerPlaya.mp4", "C:/Users/mgm/Downloads/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/ffmpeg-2023-09-07-git-9c9f48e7f2-essentials_build/bin/EscenariosNeutrosCortado/MiradorTerraza.mp4" });
#endif
        //videoPlayer = GetComponent<VideoPlayer>();
        videoPlayer = GetComponent<VideoPlayer>();

        //#if UNITY_ANDROID && !UNITY_EDITOR   
        videoPlayer.url = videoUrl[currentVideoIndex];
        videoPlayer.isLooping = true;
 
        videoPlayer.url = videoUrl[currentVideoIndex];
        videoPlayer.Play();

        videoPlayer.loopPointReached += OnVideoEndReach;
        videoPlayer.prepareCompleted += OnVideoPrepared;

    }

    private void OnVideoEndReach(VideoPlayer vp)
    {
        vp.Stop();
        currentVideoIndex++;
        Debug.Log("Video index is: " + currentVideoIndex);
        if (currentVideoIndex < videoUrl.Count)
        {
            Debug.Log("Entra en if");
            vp.url = videoUrl[currentVideoIndex];
            Debug.Log("The video " + vp.url + " is being prepared.");
            vp.Prepare();
        }
        else
        {
            Debug.Log("All videos have been played.");
        }
    }
    private void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video prepare process has finished.");
        vp.Play();
    }
}   

