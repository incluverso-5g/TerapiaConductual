using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RayCamera : MonoBehaviour
{
    public Camera cam;

    public SC_CircularLoading scriptCircularLoadingContenta;
    public SC_CircularLoading scriptCircularLoadingMedia;
    public SC_CircularLoading scriptCircularLoadingTriste;

    public GameObject caraColliderContenta;
    public GameObject caraColliderMedia;
    public GameObject caraColliderTriste;

    Ray ray_head;

    void Start()
    {
        cam = Camera.main;

        scriptCircularLoadingContenta = caraColliderContenta.GetComponent<SC_CircularLoading>();
        scriptCircularLoadingMedia = caraColliderMedia.GetComponent<SC_CircularLoading>();
        scriptCircularLoadingTriste = caraColliderTriste.GetComponent<SC_CircularLoading>();
    }

    void Update()
    {
        ray_head = cam.ViewportPointToRay(new Vector3(0.5F, 0.5F, 0));
        //Debug.DrawRay(ray.origin, ray.direction * 10f, Color.red);
        RaycastHit hit;
        if (Physics.Raycast(ray_head, out hit))
        {
            if (hit.transform.name == "CaraContenta")
            {
                scriptCircularLoadingContenta.shouldUpdate = true;
                scriptCircularLoadingMedia.shouldUpdate = false;
                scriptCircularLoadingTriste.shouldUpdate = false;
            }
            else if (hit.transform.name == "CaraMedia")
            {
                scriptCircularLoadingContenta.shouldUpdate = false;
                scriptCircularLoadingMedia.shouldUpdate = true;
                scriptCircularLoadingTriste.shouldUpdate = false;
            }
            
            else if (hit.transform.name == "CaraTriste")
            {
                scriptCircularLoadingContenta.shouldUpdate = false;
                scriptCircularLoadingMedia.shouldUpdate = false;
                scriptCircularLoadingTriste.shouldUpdate = true;
            }
            
        }
        else {
            if (scriptCircularLoadingContenta != null || scriptCircularLoadingMedia != null || scriptCircularLoadingTriste != null)
            {
                scriptCircularLoadingContenta.shouldUpdate = false;
                scriptCircularLoadingMedia.shouldUpdate = false;
                scriptCircularLoadingTriste.shouldUpdate = false;
            }
        }
    }
}

