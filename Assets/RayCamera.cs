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

    Ray ray_head;

    private bool countdownActive = true;

    void Start()
    {
        cam = Camera.main;

        StartCoroutine(StartCountdown());

        LR = gameObject.AddComponent<LineRenderer>();
        LR.enabled = true;
        LR.startWidth = 0.02f;
        LR.endWidth = 0.02f;
        LR.material = new Material(Shader.Find("Sprites/Default"));
        LR.startColor = Color.gray;
        LR.endColor = Color.gray;

        scriptCircularLoadingContenta = caraColliderContenta.GetComponent<SC_CircularLoading>();
        scriptCircularLoadingMedia = caraColliderMedia.GetComponent<SC_CircularLoading>();
        scriptCircularLoadingTriste = caraColliderTriste.GetComponent<SC_CircularLoading>();  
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

        ray_head = cam.ViewportPointToRay(new Vector3(0.5F, 0.5F, 0));
        //Debug.DrawRay(ray_head.origin, ray_head.direction * 20f, Color.green);
        
        Vector3 startingPosition = ray_head.origin - cam.transform.up * 0.2f;

        LR.SetPosition(0, startingPosition);
        LR.SetPosition(1, startingPosition + ray_head.direction*20f);
        
        RaycastHit hit;

        if (Physics.Raycast(ray_head, out hit))
        {
            if (scriptCircularLoadingContenta.votado == false && scriptCircularLoadingMedia.votado == false && scriptCircularLoadingTriste.votado == false)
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
                    //Debug.Log("Hit con cara media");
                }
                else if (hit.transform.name == "CaraTriste")
                {
                    scriptCircularLoadingContenta.shouldUpdate = false;
                    scriptCircularLoadingMedia.shouldUpdate = false;
                    scriptCircularLoadingTriste.shouldUpdate = true;
                    //Debug.Log("Hit con cara triste");
                }
            }
            else 
            {
                scriptCircularLoadingContenta.shouldUpdate = false;
                scriptCircularLoadingMedia.shouldUpdate = false;
                scriptCircularLoadingTriste.shouldUpdate = false;
            }
            
        }
        else
        {
            if (scriptCircularLoadingContenta != null || scriptCircularLoadingMedia != null || scriptCircularLoadingTriste != null)
            {
                scriptCircularLoadingContenta.shouldUpdate = false;
                scriptCircularLoadingMedia.shouldUpdate = false;
                scriptCircularLoadingTriste.shouldUpdate = false;
            }
        }
            
    }
}
