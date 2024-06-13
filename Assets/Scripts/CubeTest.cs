using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using SocketIO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEditor;
using UnityEngine.UI;
using EscalatorPro2;
using BusControl2;


public class CubeTest : MonoBehaviour
{
    SocketIOComponent socket;
    JSONObject joinMsg;

    public string ini_file = "TerapiaEscaleras.ini";
    public string device = "hmd_generic";
    public string socketio_uri = "ws://192.168.1.242:3000/socket.io/?EIO=4&transport=websocket";
    public bool socketio_enable = true;
    public string newUri = null;
    private string escena = "EscenariosNeutros";

    private string test_tag = "";
    private string uri = "";
    private string user_id = "";
    private string NSession = "";
    private string Mano = "";
    private string tiempo_votacion = "";
    public string hmd_ip = "";
    private string status = "idle";
    private string OffloadingIP;
    public CamPublisher CamPublisher;
    public CamSubscriber CamSubscriber;
    LogSaver LogComponent;

    bool started = false;

    public GameObject OVROrigin;
    public OVRCameraRig cameraRig;
    public GameObject trackingSpace;
    public GameObject XRRig;
    public Material planoBase;

    //Para la musica relajante
    public AudioSource musicaRelajante;
    public AudioClip pistaRelajante;
    public AudioClip pistaLluvia;
    public AudioSource audioInstrucciones;
    public AudioClip pistaInstrucciones1;
    public AudioClip pistaInstrucciones2;
    public AudioClip pistaInstrucciones3;
    public AudioClip pistaInstrucciones4;
    public AudioClip pistaInstrucciones5;
    public AudioClip pistaPregunta1;
    public AudioClip pistaPregunta2;
    public AudioClip pistaPregunta3;
    public AudioClip pistaPregunta4;
    public AudioClip pistaPregunta5;
    public AudioSource audioInstruccionesFinales;

    //Dentro de la escena EscenariosNeutros
    public string videoUrl = "";
    public VideoPlayer videoPlayer;
    public RenderTexture escenariosNeutrosRenderer;
    public Material materialVideosNeutros;

    //public VideoPlayer videoPlayerCapturas;
    public RenderTexture videoCapturasRenderer;
    public Material materialCapturas;

    //Para el fade in/out
    private float velocidadFade = 0.7f;
    public Material materialFadeInOut;
    private float tiempoDeFade = 4f;

    //Dentro de la escena EscalerasGrises
    public Material materialEscalera;
    public Material materialEscalerasNaranjas;
    private float VelocidadCambioTransparencia = 0.1f;
    public GameObject[] barandillas;

    //Dentro de las escaleras mecanicas
    public GameObject[] escalerasMecanicas;
    public GameObject[] escalerasMecanicasBajada;
    public EscalatorPro script;
    public AudioSource audioSourceMec;
    public AudioClip audioClipMec;
    //public AudioClip audioRelajante;

    //Para las escaleras bus
    public BusControl scriptBus;
    public GameObject[] bus;

    //Para el rayo
    public GameObject rayCamera;
    RayCamera scriptRay;

    public Recenter recenter;

    public Quaternion rotation3;
    

    void Awake()
    {
        newUri = null;
        Debug.Log("Starting");
        DontDestroyOnLoad(GameObject.Find("SocketIO"));
        socket = GameObject.Find("SocketIO").GetComponent<SocketIOComponent>();
        DontDestroyOnLoad(this.gameObject);
        ReadConfigFile();
        if (socketio_enable)
            socket.url = socketio_uri;
        joinMsg = new JSONObject(JSONObject.Type.OBJECT);
        joinMsg.AddField("group", device);
        videoPlayer.prepareCompleted += IsPreparedPLayIt;

        CamPublisher.ip = OffloadingIP;
        CamSubscriber.ip = OffloadingIP;

        //Para Escena_Cristal
        Color colorEscalera = materialEscalera.color;
        colorEscalera.a = 1f;
        
        LogComponent = this.gameObject.GetComponent<LogSaver>();

        //Para Fade in/out
        Color colorBoxFade = materialFadeInOut.color;
        Vector4 color = new Color(0f, 0f, 0f, -10f);
        materialFadeInOut.SetColor("_EmissionColor", color);
        //colorBoxFade.a = 0f;
        //materialFadeInOut.color = colorBoxFade;
    }

    void LateStart()
    {
        if (started)
            return;
        started = true;
        CamPublisher.ip = OffloadingIP;
        CamSubscriber.ip = OffloadingIP;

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
        if (newUri != null)
        {
            Debug.Log("New external uri received" + newUri);
            string UritoProcess = newUri;
            newUri = "processing";
            launchExternalUri(UritoProcess);
            newUri = null;
        }
    }
    void IsPreparedPLayIt(VideoPlayer vp)
    {
        vp.Play();
    }
    private void ReadConfigFile()
    {

#if UNITY_ANDROID && !UNITY_EDITOR
        ini_file = Application.persistentDataPath + "/"+ini_file;
#else
        ini_file = "C:/Users/Incluverso/Documents/" + ini_file;
#endif

        Debug.Log("Reading config file " + ini_file);

        //Open ini file
        INIParser ini = new INIParser();
        ini.OpenFromString(File.ReadAllText(ini_file));

        device = ini.ReadValue("SocketIO", "device", device);
        socketio_uri = ini.ReadValue("SocketIO", "uri", socketio_uri);
        socketio_enable = ini.ReadValue("SocketIO", "enable", socketio_enable);
        OffloadingIP = ini.ReadValue("Offloading", "ip", OffloadingIP);
        test_tag = ini.ReadValue("Defaults", "tag", test_tag);
        user_id = ini.ReadValue("Defaults", "user_id", user_id);
        NSession = ini.ReadValue("Defaults", "nsession", NSession);
        Mano = ini.ReadValue("Defaults", "mano", Mano);
        tiempo_votacion = ini.ReadValue("Defaults", "tiempo_votacion", tiempo_votacion);
        hmd_ip = ini.ReadValue("TCP", "hmd_ip", hmd_ip);

        GetComponent<LogSaver>().UserId = user_id;
        GetComponent<LogSaver>().NSession = NSession;
        GetComponent<LogSaver>().Mano = Mano;
        GetComponent<LogSaver>().tiempo_votacion = tiempo_votacion;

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
        if (e.data.HasField("tag") && e.data.HasField("uri"))
        //&& e.data.HasField("user_id")
        {
            test_tag = e.data.GetField("tag").str;
            uri = e.data.GetField("uri").str;
            //user_id = e.data.GetField("user_id").str;
            launchUri();
        }
        reportStatus();
    }
    public void launchExternalUri(string uri)
    {
        Debug.Log("Entra en launch External Uri");

        if (uri.EndsWith(".mp4")) //CAMBIO DE VIDEO
        {
            //CambioVideo(uri);
            StartCoroutine(FadeAndLoadVideo(uri));
        }
        else if (uri == "+" || uri == "-") //CAMBIO TRANSPARENCIA DE ESCALERAS
        {
            CambioTransparencia(uri);
        }
        else if (uri == "trueBarandilla" || uri == "falseBarandilla") //PARA LA BARANDILLA
        {
            ActivarDesactivarBarandilla(uri);
        }
        else if (uri == "trueAudio" || uri == "falseAudio") //ACTIVAR O DESACTIVAR AUDIO ESCENARIOSNEUTROS
        {
            ActivarDesactivarAudioVideosNeutros(uri);
        }
        else if (uri.Contains("volume")) //CAMBIAR VOLUMEN
        {
            AjustarVolumen(uri);
        }
        else if (uri == "Poner en movimiento" || uri == "Parar")
        {
            if (SceneManager.GetActiveScene().name == "EscalerasMecanicas" || SceneManager.GetActiveScene().name == "EscalerasMecanicasBajada")
            {
                ControlEscalerasMecanicas(uri);
            }
        }
        else if (uri == "trueAudioMec" || uri == "falseAudioMec" || uri.Contains("AudioMec"))
        {
            ActivarDesactivarAudioClip(uri);
        }
        else if (uri == "reiniciarPos" || uri == "girar90" || uri == "girar180" || uri == "girarmenos90")
        {
            ReiniciarPos(uri);
        }
        else if (uri == "trueAudioRelajante" || uri == "falseAudioRelajante" || uri.Contains("AudioRelajante") || uri == "reproducirMusicaRelajante")
        {
            ActivarDesactivarAudioClip(uri);
        }
        else if (uri == "trueAudioInstrucciones" || uri == "falseAudioInstrucciones" || uri.Contains("AudioInstrucciones") || uri == "reproducirAudiosInstrucciones")
        {
            ActivarDesactivarAudioClip(uri);
        }
        else if (uri == "trueInstruccionesFinales" || uri == "falseInstruccionesFinales" || uri.Contains("InstruccionesFinales") || uri == "reproducirInstruccionesFinales")
        {
            ActivarDesactivarAudioClip(uri);
        }
        else if (uri == "Abrir Puertas Bus" || uri == "Cerrar Puertas Bus")
        {
            AbrirCerrarPuertas(uri);
        }
        else if (uri == "MasAltura" || uri == "MenosAltura")
        {
            CambiarAltura(uri);
        }
        else if (uri.Contains("pistaRelajante") || uri.Contains("pistaInstrucciones"))
        {
            SeleccionarAudio(uri);
        }
        else if (uri == "trueRayo" || uri == "falseRayo")
        {
            ActivarDesactivarRayo(uri);
        }
        else if (uri == "votacionErronea")
        {
            LogComponent.SetLogEvent("Votacion_Erronea");
        }
        else if (uri == "CentrarPos")
        {
            recenter.RecenterPos();
        }
        else //FADE IN/OUT EN CAMBIO DE ESCENA
        {
            if (uri == "trueVotacion")
            {
                LogComponent.SetLogEvent("Empieza votacion");
                SceneManager.LoadScene("VotacionPequena", LoadSceneMode.Additive);
            }
            else if (uri == "falseVotacion")
            {
                SceneManager.UnloadSceneAsync("VotacionPequena");
            }
            else
            {
                StartCoroutine(FadeAndLoadScene(uri));
            }
        }
    }

    public void launchUri()
    {
        Debug.Log("Entra en launch Uri");

        if (uri.EndsWith(".mp4")) //CAMBIO DE VIDEO
        {
            StartCoroutine(FadeAndLoadVideo(uri));
        }
        else if (uri == "+" || uri == "-") //CAMBIO TRANSPARENCIA DE ESCALERAS
        {
            CambioTransparencia(uri);
        }
        else if (uri == "trueBarandilla" || uri == "falseBarandilla") //PARA LA BARANDILLA
        {
            ActivarDesactivarBarandilla(uri);
        }
        else if (uri == "trueAudio" || uri == "falseAudio") //ACTIVAR O DESACTIVAR AUDIO ESCENARIOSNEUTROS
        {
            ActivarDesactivarAudioVideosNeutros(uri);
        }
        else if (uri.Contains("volume")) //CAMBIAR VOLUMEN
        {
            AjustarVolumen(uri);
        }
        else if (uri == "Poner en movimiento" || uri == "Parar")
        {
            if (SceneManager.GetActiveScene().name == "EscalerasMecanicas" || SceneManager.GetActiveScene().name == "EscalerasMecanicasBajada")
            {
                ControlEscalerasMecanicas(uri);
            }
        }
        else if (uri == "trueAudioMec" || uri == "falseAudioMec" || uri.Contains("AudioMec"))
        {
            ActivarDesactivarAudioClip(uri);
        }
        else if (uri == "reiniciarPos" || uri == "girar90" || uri == "girar180" || uri == "girarmenos90")
        {
            ReiniciarPos(uri);
        }
        else if (uri == "trueAudioRelajante" || uri == "falseAudioRelajante" || uri.Contains("AudioRelajante") || uri == "reproducirMusicaRelajante")
        {
            ActivarDesactivarAudioClip(uri);
        }
        else if (uri == "trueAudioInstrucciones" || uri == "falseAudioInstrucciones" || uri.Contains("AudioInstrucciones") || uri == "reproducirAudiosInstrucciones")
        {
            ActivarDesactivarAudioClip(uri);
        }
        else if (uri == "trueInstruccionesFinales" || uri == "falseInstruccionesFinales" || uri.Contains("InstruccionesFinales") || uri == "reproducirInstruccionesFinales")
        {
            ActivarDesactivarAudioClip(uri);
        }
        else if (uri == "Abrir Puertas Bus" || uri == "Cerrar Puertas Bus")
        {
            AbrirCerrarPuertas(uri);
        }
        else if (uri == "MasAltura" || uri == "MenosAltura")
        {
            CambiarAltura(uri);
        }
        else if (uri.Contains("pistaRelajante") || uri.Contains("pistaInstrucciones"))
        {
            SeleccionarAudio(uri);
        }
        else if (uri == "votacionErronea") {
            LogComponent.SetLogEvent("Votacion_Erronea");
        }
        else if (uri == "trueVotacion")
        {
            LogComponent.SetLogEvent("Empieza votacion");
            SceneManager.LoadScene("Votacion", LoadSceneMode.Additive);
        }
        else if (uri == "falseVotacion") 
        {
            SceneManager.UnloadSceneAsync("Votacion");
        }
        else //FADE IN/OUT EN CAMBIO DE ESCENA
        {
            StartCoroutine(FadeAndLoadScene(uri));
        }
    }

    public void ActivarDesactivarRayo(string uri) 
    {
        rayCamera = GameObject.Find("RayCamera");
        scriptRay = rayCamera.GetComponent<RayCamera>();

        if (uri == "trueRayo")
        {
            scriptRay.rayoSi = true;
        } 
        else if (uri == "falseRayo") 
        {
            scriptRay.rayoSi = false;
        }
    }

    public void SeleccionarAudio(string uri) 
    {
        if (uri.Contains("pistaRelajante")) 
        {
            uri = uri.Replace("pistaRelajante", "");
            if (uri == "Pista 1")
            {
                LogComponent.SetLogEvent("Pista relajante: " + uri);
                musicaRelajante.clip = pistaRelajante;
            }
            else if (uri == "Lluvia") {
                LogComponent.SetLogEvent("Pista relajante: " + uri);
                musicaRelajante.clip = pistaLluvia;
            }
        } 
        else if (uri.Contains("pistaInstrucciones")) 
        {
            uri = uri.Replace("pistaInstrucciones", "");
            if (uri == "Tecnica respiracion")
            {
                LogComponent.SetLogEvent("Pista con instrucciones:" + uri);
                audioInstrucciones.clip = pistaInstrucciones1;
                audioInstrucciones.loop = true;
            }
            else if (uri == "Respiracion consciente 1")
            {
                LogComponent.SetLogEvent("Pista con instrucciones:" + uri);
                audioInstrucciones.clip = pistaInstrucciones2;
                audioInstrucciones.loop = true;
            }
            else if (uri == "Respiracion consciente 2")
            {
                LogComponent.SetLogEvent("Pista con instrucciones:" + uri);
                audioInstrucciones.clip = pistaInstrucciones3;
                audioInstrucciones.loop = true;
            }
            else if (uri == "Pregunta 1")
            {
                LogComponent.SetLogEvent("Pista con instrucciones:" + uri);
                audioInstrucciones.clip = pistaInstrucciones4;
                audioInstrucciones.loop = false;
            }
            else if (uri == "Pregunta 2")
            {
                LogComponent.SetLogEvent("Pista con instrucciones:" + uri);
                audioInstrucciones.clip = pistaInstrucciones5;
                audioInstrucciones.loop = false;
            }
            else if (uri == "Como estas") {
                LogComponent.SetLogEvent("Pregunta:" + uri);
                audioInstrucciones.clip = pistaPregunta2;
                audioInstrucciones.loop = false;
            }
            else if (uri == "Como te encuentras")
            {
                LogComponent.SetLogEvent("Pregunta:" + uri);
                audioInstrucciones.clip = pistaPregunta4;
                audioInstrucciones.loop = false;
            }
            else if (uri == "Cuanto miedo te da")
            {
                LogComponent.SetLogEvent("Pregunta:" + uri);
                audioInstrucciones.clip = pistaPregunta1;
                audioInstrucciones.loop = false;
            }
            else if (uri == "Que tal estas")
            {
                LogComponent.SetLogEvent("Pregunta:" + uri);
                audioInstrucciones.clip = pistaPregunta5;
                audioInstrucciones.loop = false;
            }
            else if (uri == "Que tal te sientes")
            {
                LogComponent.SetLogEvent("Pregunta:" + uri);
                audioInstrucciones.clip = pistaPregunta3;
                audioInstrucciones.loop = false;
            }
            audioInstrucciones.Play();
        }
    }

    public void CambiarAltura(string uri)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (uri == "MasAltura") {
            OVROrigin.transform.position = new Vector3(OVROrigin.transform.position.x, (float)(OVROrigin.transform.position.y + 0.1), OVROrigin.transform.position.z);
        } else if (uri == "MenosAltura") {
            OVROrigin.transform.position = new Vector3(OVROrigin.transform.position.x, (float)(OVROrigin.transform.position.y - 0.1), OVROrigin.transform.position.z);
        }
#endif
    }

    public void AbrirCerrarPuertas(string uri)
    {
        bus = GameObject.FindGameObjectsWithTag("Autobus");
        BusControl scriptBus = bus[0].GetComponent<BusControl>();

        if (uri == "Abrir Puertas Bus")
        {
            LogComponent.SetLogEvent("BusDoorOpen");
            scriptBus.Open(true);
        }
        else if (uri == "Cerrar Puertas Bus")
        {
            LogComponent.SetLogEvent("BusDoorClose");
            scriptBus.Open(false);
        }
    }

    public void ReiniciarPos(string uri) 
    {
//#if UNITY_ANDROID && !UNITY_EDITOR
        rotation3 = cameraRig.trackingSpace.transform.rotation;
        //print("Posicion cabeza" + rotation3);
        
        if (uri == "reiniciarPos") 
        {
            trackingSpace.transform.position = new Vector3((float)0, (float)trackingSpace.transform.position.y, (float)0);
            rotation3 = Quaternion.Euler(rotation3.x, 0, rotation3.z);
        } 
        else if (uri == "girar90") 
        {
            //recenter.Girar90();
            OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(Camera.main.transform.rotation.x, Camera.main.transform.rotation.y+90, Camera.main.transform.rotation.z));
            //rotation3 = Quaternion.Euler(rotation3.x, rotation3.y + 90, rotation3.z);
        } 
        else if (uri == "girar180")
        {
            OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(Camera.main.transform.rotation.x, Camera.main.transform.rotation.y + 180, Camera.main.transform.rotation.z));
            //rotation3 = Quaternion.Euler(rotation3.x, rotation3.y + 180, rotation3.z);
        }
        else if (uri == "girarmenos90") 
        {
            OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(Camera.main.transform.rotation.x, Camera.main.transform.rotation.y - 90, Camera.main.transform.rotation.z));
            //rotation3 = Quaternion.Euler(rotation3.x, rotation3.y - 90, rotation3.z);
        }

        //trackingSpace.transform.rotation = rotation3;
//#endif

        /*
#if UNITY_ANDROID && !UNITY_EDITOR
        Quaternion rotation3 = trackingSpace.transform.rotation;
        trackingSpace.transform.position = new Vector3((float)0, (float)trackingSpace.transform.position.y, (float)0);
        rotation3.y =  0;
        trackingSpace.transform.rotation = rotation3;
#else
        //Quaternion rotation2 = XRRig.transform.rotation;
        //XRRig.transform.position = new Vector3(0, XRRig.transform.position.y, 0);
        //rotation2.y = 0;
        //XRRig.transform.rotation = rotation2;
#endif
        */
    }

    public void ActivarDesactivarAudioClip(string uri) 
    {
        //if (SceneManager.GetActiveScene().name == "EscalerasMetro" || SceneManager.GetActiveScene().name == "EscalerasMetroBajada")
        //{
            //audioSource.clip = audioClipMec;

            if (uri == "trueAudioMec")
            {
                LogComponent.SetLogEvent("AudioOn_Mec");
                audioSourceMec.mute = false;
                audioSourceMec.Play();
            }
            else if (uri == "falseAudioMec")
            {
                LogComponent.SetLogEvent("AudioOff_Mec");
                audioSourceMec.Pause();
                audioSourceMec.mute = true;
            }
            else if (uri.Contains("AudioMec"))
            {
                uri = uri.Replace("AudioMec", "");
                audioSourceMec.volume = float.Parse(uri);
            }
        //}

        if (uri == "trueAudioRelajante")
        {
            LogComponent.SetLogEvent("AudioOn_Relajante");
            musicaRelajante.mute = false;
            musicaRelajante.Play();
        }
        else if (uri == "falseAudioRelajante")
        {
            LogComponent.SetLogEvent("AudioOff_Relajante");
            musicaRelajante.Pause();
            musicaRelajante.mute = true;
        }
        else if (uri == "reproducirMusicaRelajante") {
            musicaRelajante.Stop();
            musicaRelajante.Play();
        }
        else if (uri.Contains("AudioRelajante"))
        {
            uri = uri.Replace("AudioRelajante", "");
            musicaRelajante.volume = float.Parse(uri);
        }
        else if (uri == "trueAudioInstrucciones")
        {
            LogComponent.SetLogEvent("AudioOn_Instrucciones");
            audioInstrucciones.mute = false;
            audioInstrucciones.Play();
        }
        else if (uri == "falseAudioInstrucciones")
        {
            LogComponent.SetLogEvent("AudioOff_Instrucciones");
            audioInstrucciones.Pause();
            audioInstrucciones.mute = true;
        }
        else if (uri == "reproducirAudiosInstrucciones")
        {
            audioInstrucciones.Stop();
            audioInstrucciones.Play();
        }
        else if (uri.Contains("AudioInstrucciones")) {
            uri = uri.Replace("AudioInstrucciones", "");
            audioInstrucciones.volume = float.Parse(uri);
        }
        else if (uri == "trueInstruccionesFinales")
        {
            LogComponent.SetLogEvent("AudioOn_Instrucciones_Finales");
            audioInstruccionesFinales.mute = false;
            audioInstruccionesFinales.Play();
        }
        else if (uri == "falseInstruccionesFinales")
        {
            LogComponent.SetLogEvent("AudioOff_Instrucciones_Finales");
            audioInstruccionesFinales.Pause();
            audioInstruccionesFinales.mute = true;
        }
        else if (uri == "reproducirInstruccionesFinales")
        {
            audioInstruccionesFinales.Stop();
            audioInstruccionesFinales.Play();
        }
        else if (uri.Contains("InstruccionesFinales"))
        {
            uri = uri.Replace("InstruccionesFinales", "");
            audioInstruccionesFinales.volume = float.Parse(uri);
        }
    }

    public void ControlEscalerasMecanicas(string uri)
    {
        escalerasMecanicas = GameObject.FindGameObjectsWithTag("EscalerasMecanicas");

        EscalatorPro script = escalerasMecanicas[0].GetComponent<EscalatorPro>();

        if (uri == "Poner en movimiento") 
        {
            LogComponent.SetLogEvent("StairsMecMovementOn");
            script.stopped = false;
        }
        else if (uri == "Parar")
        {
            LogComponent.SetLogEvent("StairsMecMovementOff");
            script.stopped = true;
        }
    }

    public void CambioEscena(string uri)
    {
        Debug.Log("Launching: " + test_tag + " --> " + uri);
        LogComponent.SetLogState(uri);
        if (uri == "EscenariosNeutros")
        {
            videoPlayer.targetTexture = escenariosNeutrosRenderer;
            SceneManager.LoadScene(uri);
        }
        else if (uri == "CapturasEscaleras")
        {
            videoPlayer.targetTexture = videoCapturasRenderer;
            SceneManager.LoadScene(uri);
        }
        /*else if (uri == "EscalerasGrises" || uri == "EscalerasGrisesBajada" || uri == "EscalerasNaranjas" || uri == "EscalerasNaranjasBajada") {
            SceneManager.LoadScene(uri);
        }*/
        else
        {
            SceneManager.LoadScene(uri);
        }
        status = "ok";
    }

    private IEnumerator FadeAndLoadScene(string uri)
    {
        materialFadeInOut.EnableKeyword("_EMISSION");

        Vector4 color = new Color(0f, 0f, 0f, -10f);
        materialFadeInOut.SetColor("_EmissionColor", color);

        // Fade In
        while (color.x < 1.2f)
        {
            color.x += velocidadFade * Time.deltaTime;
            color.y += velocidadFade * Time.deltaTime;
            color.z += velocidadFade * Time.deltaTime;
            materialFadeInOut.SetColor("_EmissionColor", color);
            //Debug.Log("Color emission: "+materialFadeInOut.GetColor("_EmissionColor"));
            yield return null;
        }

        Quaternion rotation2 = OVROrigin.transform.rotation;
        rotation2.y = 0;
        OVROrigin.transform.rotation = rotation2;

        Debug.Log("Entra cambio de escena");
       
        CambioEscena(uri);
        recenter.RecenterPos();

        // Fade Out
        while (color.x > 0f)
        {
            color.x -= velocidadFade * Time.deltaTime;
            color.y -= velocidadFade * Time.deltaTime;
            color.z -= velocidadFade * Time.deltaTime;
            materialFadeInOut.SetColor("_EmissionColor", color);
            yield return null;
        }
    }

    private IEnumerator FadeAndLoadVideo(string uri)
    {
        materialFadeInOut.EnableKeyword("_EMISSION");

        Vector4 color = new Color(0f, 0f, 0f, -10f);
        materialFadeInOut.SetColor("_EmissionColor", color);

        // Fade In
        while (color.x < 2.55f)
        {
            color.x += velocidadFade * Time.deltaTime;
            color.y += velocidadFade * Time.deltaTime;
            color.z += velocidadFade * Time.deltaTime;
            materialFadeInOut.SetColor("_EmissionColor", color);
            yield return null;
        }

        print("Entro antes del if");
        if (uri == "SalonCasa.mp4" || uri == "Playa2.mp4" || uri == "AtardecerPlaya.mp4" || uri == "Montana.mp4") 
        {
            print("Entro al if del video");
            CambioEscena("EscenariosNeutros");
            LogComponent.SetLogState("EscenariosNeutros:"+uri);
        }
        else 
        {
            CambioEscena("CapturasEscaleras");
            LogComponent.SetLogState("CapturasEscaleras:" + uri);
            //Debug.Log("CapturasEscaleras:" + uri);
        }
        
        CambioVideo(uri);

        //Debug.Log(SceneManager.GetActiveScene().name + ":" + uri);

        while (videoPlayer.isPlaying == false)
            yield return null;

        while (color.x > 0f)
        {
            color.x -= velocidadFade * Time.deltaTime;
            color.y -= velocidadFade * Time.deltaTime;
            color.z -= velocidadFade * Time.deltaTime;
            materialFadeInOut.SetColor("_EmissionColor", color);
            yield return null;
        }
    }

    public void CambioVideo(string uri)
    {
        Quaternion rotation = OVROrigin.transform.rotation;

        videoPlayer.Stop();
        Debug.Log("Launching video" + uri);

        videoPlayer.url = "/sdcard/Movies/EscenariosNeutrosCortado/" + uri;
        videoPlayer.Prepare();

        //recenter.RecenterPos();

        if (uri == "CapturaAmigable02_1_15.mp4"  || uri == "CapturaAmigable05.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, 180, 0));
            recenter.Girar(180);
        }
        else if (uri == "CapturaAmigable01_1_15.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, -90, 0));
            recenter.Girar(220);
        }
        else if (uri == "CapturaAmigable04_1_15.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, -90, 0));
            recenter.Girar(210);
        }
        else if (uri == "CapturaAmigable03_1_15.mp4") 
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, -90, 0));
            recenter.Girar(-90);
        }
        else if (uri == "Captura_Exterior_Subida.mp4")
        {
            //this.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(this.transform.rotation.eulerAngles.x, Camera.main.transform.eulerAngles.y, Camera.main.transform.eulerAngles.z));
            //rotation.y = 180;
            //OVROrigin.transform.rotation = rotation;
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, 90, 0));
            recenter.Girar(60);
        }
        else if (uri == "Captura_Exterior_Bajada.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, 45, 0));
            recenter.Girar(55);
        }
        else if (uri == "Captura_Ruta_Fuera.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0,-110, 0));
            recenter.Girar(-150);
        }
        else if (uri == "Captura_Ruta_Dentro.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, 45, 0));
            recenter.Girar(55);
        }
        else if (uri == "Captura_Naranjas_Bajada.mp4" || uri == "Captura_Naranjas_Subida.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, 180, 0));
            recenter.Girar(215);
        }
        else if (uri == "Captura_Grises_Bajada.mp4" || uri == "Captura_Grises_Subida.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, 200, 0));
            recenter.Girar(200);
        }
        else if (uri == "Captura_Mecanicas_Bajada.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, -90, 0));
            recenter.Girar(-90);
        }
        else if (uri == "Captura_Mecanicas_Subida.mp4")
        {
            //OVROrigin.transform.SetPositionAndRotation(Camera.main.transform.position, Quaternion.Euler(0, 180, 0));
            recenter.Girar(190);
        }
    }

    public void CambioTransparencia(string uri)
    {
        if (SceneManager.GetActiveScene().name == "EscalerasGrises" || SceneManager.GetActiveScene().name == "EscalerasGrisesBajada") 
        {
            Color colorEscalera = materialEscalera.color;
            if (uri == "+")
            {
                colorEscalera.a = Mathf.Clamp01(colorEscalera.a + VelocidadCambioTransparencia);
                materialEscalera.color = colorEscalera;
                //Debug.Log(colorEscalera.a);

            }
            else if (uri == "-")
            {
                colorEscalera.a = Mathf.Clamp01(colorEscalera.a - VelocidadCambioTransparencia);
                materialEscalera.color = colorEscalera;
                //Debug.Log(colorEscalera.a);
            }
        } 
        else if (SceneManager.GetActiveScene().name == "EscalerasNaranjas" || SceneManager.GetActiveScene().name == "EscalerasNaranjasBajada")
        {
            Color colorEscalera = materialEscalerasNaranjas.color;
            if (uri == "+")
            {
                colorEscalera.a = Mathf.Clamp01(colorEscalera.a + VelocidadCambioTransparencia);
                materialEscalerasNaranjas.color = colorEscalera;
                Debug.Log(colorEscalera.a);

            }
            else if (uri == "-")
            {
                colorEscalera.a = Mathf.Clamp01(colorEscalera.a - VelocidadCambioTransparencia);
                materialEscalerasNaranjas.color = colorEscalera;
                //Debug.Log(colorEscalera.a);
            }
        }
        
    }

    public void ActivarDesactivarBarandilla(string uri)
    {
        if (barandillas.Length >=1) {
            if (barandillas[0] == null)
            {
                List<GameObject> tempList = new List<GameObject>(barandillas);
                tempList.RemoveAll(item => item == null);
                barandillas = tempList.ToArray();
            }
        }
        
        if (barandillas.Length == 0 && SceneManager.GetActiveScene().name == "EscalerasGrises")
        {
            barandillas = GameObject.FindGameObjectsWithTag("Barandilla");
        }
        else if (barandillas.Length == 0 && SceneManager.GetActiveScene().name == "EscalerasGrisesBajada")
        {
            barandillas = GameObject.FindGameObjectsWithTag("Barandilla");
        }
        else if (barandillas.Length == 0 && SceneManager.GetActiveScene().name == "EscalerasNaranjas") 
        {
            Debug.Log("Entra en barandillas length 0");
            barandillas = GameObject.FindGameObjectsWithTag("Barandilla");
        } 
        else if (barandillas.Length == 0 && SceneManager.GetActiveScene().name == "EscalerasNaranjasBajada") 
        {
            barandillas = GameObject.FindGameObjectsWithTag("Barandilla");
        }
       

        if (uri == "trueBarandilla" && barandillas[0].activeSelf == false) 
        {
            Debug.Log("Entro en true barandilla");
            LogComponent.SetLogEvent("BarandillasOn");
            barandillas[0].SetActive(true);
        }
        else if (uri == "falseBarandilla" && barandillas[0].activeSelf == true)
        {
            LogComponent.SetLogEvent("BarandillasOff");
            barandillas[0].SetActive(false);
        }
    }

    public void ActivarDesactivarAudioVideosNeutros(string uri) 
    {
        if (SceneManager.GetActiveScene().name == "EscenariosNeutros") {
            if (uri == "trueAudio") 
            {
                LogComponent.SetLogEvent("AudioOn_VideosNeutros");
                videoPlayer.SetDirectAudioMute(0, false);
            }
            else if (uri == "falseAudio")
            {
                LogComponent.SetLogEvent("AudioOff_VideosNeutros");
                videoPlayer.SetDirectAudioMute(0, true);
            }
        }
    }

    public void AjustarVolumen(string uri) 
    {
        if (SceneManager.GetActiveScene().name == "EscenariosNeutros")
        {
            uri = uri.Replace("volume", "");
            videoPlayer.SetDirectAudioVolume(0, float.Parse(uri));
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

