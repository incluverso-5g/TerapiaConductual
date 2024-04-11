using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reseter : MonoBehaviour
{
    public PlaceScene placeScene;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("r") || OVRInput.Get(OVRInput.RawButton.A))
        {
            if (placeScene != null) placeScene.Reset();
        }
        if (Input.GetKeyDown("s") || OVRInput.Get(OVRInput.RawButton.B))
        {
            if (placeScene != null) placeScene.SoftReset();
        }

    }
}
