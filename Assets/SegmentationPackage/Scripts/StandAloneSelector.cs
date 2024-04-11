using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StandAloneSelector : MonoBehaviour
{
    public GameObject arucoOrigin;
    public PlaceScene placeScene;
    public bool trackAruco = false; 
    // Start is called before the first frame update
    void Awake()
    {
#if UNITY_EDITOR
        arucoOrigin.active = trackAruco;
        placeScene.enabled = trackAruco;
#else
        arucoOrigin.active = false;
        placeScene.enabled = false;
#endif
        if (placeScene.enabled) placeScene.Reset(); 
    }

}
