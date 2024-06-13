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

    public LineRenderer LR;
    int lengthOfLineRenderer = 20;
    private float distance;

    Ray ray_head;

    public bool rayoSi;
    public bool rayoSiActual;

    private bool countdownActive = true;

    private void Awake()
    {
        StartCoroutine(StartCountdown());
    }

    void Start()
    {
        cam = Camera.main;

        LR = gameObject.AddComponent<LineRenderer>();
        LR.enabled = false;
        LR.startWidth = 0.02f;
        LR.endWidth = 0.02f;
        LR.material = new Material(Shader.Find("Custom/AlwaysOnTop2"));
        //print("Material es: " + LR.material);
        LR.startColor = Color.gray;
        LR.endColor = Color.gray;

        scriptCircularLoadingContenta = caraColliderContenta.GetComponent<SC_CircularLoading>();
        scriptCircularLoadingMedia = caraColliderMedia.GetComponent<SC_CircularLoading>();
        scriptCircularLoadingTriste = caraColliderTriste.GetComponent<SC_CircularLoading>();
        distance = 20;

        rayoSi = true;
        rayoSiActual = false;
    }

    IEnumerator StartCountdown()
    {
        yield return new WaitForSeconds(3f);
        countdownActive = false;
    }

    void Update()
    {
        if (countdownActive)
            return;

        if (rayoSi != rayoSiActual) 
        {
            if (rayoSi == true) 
            {
                rayoSiActual = true;
                LR.enabled = true;
            } 
            else if (rayoSi == false) 
            {
                rayoSiActual = false;
                LR.enabled = false;
            }
        }

        ray_head = cam.ViewportPointToRay(new Vector3(0.5F, 0.5F, 0));
        
        Vector3 startingPosition = ray_head.origin - cam.transform.up * 0.2f;

        LR.SetPosition(0, startingPosition);
        LR.SetPosition(1, startingPosition + ray_head.direction*distance);
        
        RaycastHit hit;

        if (Physics.Raycast(ray_head, out hit))
        {
            if (scriptCircularLoadingContenta.votado == false && scriptCircularLoadingMedia.votado == false && scriptCircularLoadingTriste.votado == false)
            {
                if (hit.transform.name == "CaraContenta")
                {
                    distance = Vector3.Distance(hit.transform.position, cam.transform.position);
                    scriptCircularLoadingContenta.shouldUpdate = true;
                    scriptCircularLoadingMedia.shouldUpdate = false;
                    scriptCircularLoadingTriste.shouldUpdate = false;

                }
                else if (hit.transform.name == "CaraMedia")
                {
                    distance = Vector3.Distance(hit.transform.position, cam.transform.position);
                    scriptCircularLoadingContenta.shouldUpdate = false;
                    scriptCircularLoadingMedia.shouldUpdate = true;
                    scriptCircularLoadingTriste.shouldUpdate = false;
                }
                else if (hit.transform.name == "CaraTriste")
                {
                    distance = Vector3.Distance(hit.transform.position, cam.transform.position);
                    scriptCircularLoadingContenta.shouldUpdate = false;
                    scriptCircularLoadingMedia.shouldUpdate = false;
                    scriptCircularLoadingTriste.shouldUpdate = true;
                }
                else 
                {
                    distance = 20;
                    scriptCircularLoadingContenta.shouldUpdate = false;
                    scriptCircularLoadingMedia.shouldUpdate = false;
                    scriptCircularLoadingTriste.shouldUpdate = false;
                }
            }
            else 
            {
                distance = 20;
                scriptCircularLoadingContenta.shouldUpdate = false;
                scriptCircularLoadingMedia.shouldUpdate = false;
                scriptCircularLoadingTriste.shouldUpdate = false;
            }
            
        }
        else
        {
            if (scriptCircularLoadingContenta != null || scriptCircularLoadingMedia != null || scriptCircularLoadingTriste != null)
            {
                distance = 20;
                scriptCircularLoadingContenta.shouldUpdate = false;
                scriptCircularLoadingMedia.shouldUpdate = false;
                scriptCircularLoadingTriste.shouldUpdate = false;
            }
        }
            
    }
}
