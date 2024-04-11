using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugHandler : MonoBehaviour
{
    public GameObject target;

    private bool rise = false;

    private void Awake()
    {
        target.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("d") || OVRInput.Get(OVRInput.RawButton.RIndexTrigger))
        {
            if (target && !rise)
            {
                target.SetActive(!target.activeSelf);
                rise = true;
            }
        }
        else rise = false; 
    }
}
