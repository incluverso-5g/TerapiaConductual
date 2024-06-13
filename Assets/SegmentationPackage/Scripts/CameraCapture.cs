using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class buffer
{
    List<Color32[]> bffr = new List<Color32[]>();
    int maxCount = 0;
    const int FPS = 30;
    const float ms = 1000f / (float)FPS;
    Color32[] img;

    int width;
    int height;

    int handleIndex = 0;

    GCHandle pixelHandle;

    private int Count()
    {
        return bffr.Count();
    }
    public void Init(int _width, int _height, int targetdelay = 32)
    {

        if (targetdelay > 0) maxCount = (int)Mathf.Ceil(targetdelay / ms);
        else maxCount = 0;
        width = _width;
        height = _height;
        img = new Color32[width * height];
        pixelHandle = GCHandle.Alloc(img, GCHandleType.Pinned);
    }

    public void NewDelay(int delay)
    {
        if (delay > 0)
        {
            maxCount = (int)Mathf.Ceil(delay / ms);
            while (Count() > maxCount)
            {
                bffr.RemoveAt(0);
            }
        }
        else
        {
            maxCount = 0;
            bffr.Clear();
        }

    }
    public void Add(Color32[] imgIn)
    {
        if (Count() > maxCount)
        {
            bffr.RemoveAt(0);
        }
        bffr.Add(imgIn);
    }

    public IntPtr GetPtr()
    {
        img = bffr[0];
        pixelHandle.Target = img;
        return pixelHandle.AddrOfPinnedObject();
    }

    public bool IsReady()
    {
        return bffr.Count >= maxCount;
    }

}

public class CameraCapture : MonoBehaviour
{
    public float divider = 2.0f;

#if UNITY_ANDROID && !UNITY_EDITOR

    // DLL name
    const string cameraLinkDll = "cameralink";
    [DllImport(cameraLinkDll, EntryPoint = "GetCacheDir")]
    private static extern IntPtr getCacheDir();

    [DllImport(cameraLinkDll, EntryPoint = "Initialize")]
    private static extern int initialize();

    [DllImport(cameraLinkDll, EntryPoint = "CameraOpen")]
    private static extern int camera_open(int fd);

    [DllImport(cameraLinkDll, EntryPoint = "CameraClose")]
    private static extern int camera_close();

    [DllImport(cameraLinkDll, EntryPoint = "StreamStart")]
    private static extern int stream_start(int width, int height, int fps);

    [DllImport(cameraLinkDll, EntryPoint = "GetFrame")]
    private static extern IntPtr get_frame();

    [DllImport(cameraLinkDll, EntryPoint = "StreamStop")]
    private static extern int stream_stop();

    private void InitCameraLink(int tex_width, int tex_height, int tex_fps)
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            int res;
            int fd;

            AndroidJavaClass jc = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject jo = jc.GetStatic<AndroidJavaObject>("currentActivity");
            fd = jo.Call<int>("setCurrentActivity", jo);
            Debug.Log("setCurrentActivity returned fd = " + fd);
            if (fd == 0)
            {
                Debug.Log("ExternalAppCallHandler returned fd=0 .. DO NOT CONTINUE");
                return;
            }

            Debug.Log("Going to call initialize()");
            res = initialize();
            Debug.Log("initialize() returned " + res);
            if (res < 0)
            {
                Debug.Log("initialize() failed.");
                return;
            }
            else
            {
                Debug.Log("initialize() worked.");
            }

            Debug.Log("Going to call camera_open() with fd = " + fd);
            res = camera_open(fd);
            Debug.Log("camera_open() returned " + res);
            if (res < 0)
            {
                Debug.Log("camera_open() failed.");
                return;
            }
            Debug.Log("Going to call stream_start()");
            res = stream_start(tex_width, tex_height, tex_fps);
            if (res < 0)
            {
                Debug.Log("stream_start() failed.");
                return;
            }
        }
        else
        {
            Debug.Log("Working inside Windows. No not start any Android APP");
        }
    }

#endif

    public enum devicesEnum // your custom enumeration
    {
        ZED,
        StereoCam,
        Webcam
    };
    public devicesEnum device = devicesEnum.StereoCam;
    public bool isStereo = true;
    private WebCamTexture CameraTexture;

    public GameObject leftFrame;
    public GameObject rightFrame;

    private bool isNewFrame = false;

    public int targetDelay = 50;
    public bool rectify = true;

    public Text debugCam;

    private Calibration.CalibrationParameters calibration;

    private List<CamPublisher> publishers = new List<CamPublisher>();

    private readonly object pacoLock = new object();

    // Dimensional info
    private int width = 0;
    private int texWidth = 0;
    private int height = 0;
    private int channels = 0;
    // Color32[] data where the new frame is stored
    private Color32[] img = null;
    private string calibrationName = "";

    private Color32[] renderPixel32;
    private GCHandle renderPixelHandle;
    private IntPtr renderPixelPtr;
    private Texture2D renderTex;
#if UNITY_ANDROID && !UNITY_EDITOR
    private Color32[] renderPixel32Android;
    private GCHandle renderPixelHandleAndroid;
    private IntPtr renderPixelPtrAndroid;
    private Texture2D renderTexAndroid;
#endif
    private int targetHeight = 960;
    private int targetWidth = 2560;
    private int targetFPS = 60;

    public string GetCamName()
    {
        return calibrationName;
    }
    void OnDestroy()
    {
        int res;

        Debug.Log("Calling OnDestroy() ....");

        Debug.Log("Everything is good. 10 seconds are over.");

        /*****
	    Debug.Log("Going to call stream_stop()");
	    res = stream_stop();
	    if (res < 0) {
	        Debug.Log ("stream_stop() failed.");
	    }
	    Debug.Log("Going to call camera_close()");
	    res = camera_close();
	    if (res < 0) {
	        Debug.Log ("camera_close() failed.");
	    }
        *****/

    }

    // Webcam texture handler
    private WebCamTexture webcam;

    // Color32[] data where the new frame is stored
    private Color32[] data;

    private Texture2D tex;

    private buffer imgBuffer = new buffer();

    private void GetCalibrationParameters()
    {
        if (Calibration.Calibration.calibrationParams.ContainsKey(GetCamName()))
        {
            calibration = Calibration.Calibration.calibrationParams[GetCamName()];
        }
        else
        {
            calibration = Calibration.Calibration.calibrationParams["Default"];
            DisableRenderingFrame();
            this.enabled = false;
        }
    }

    private void DisableRenderingFrame()
    {
        leftFrame.SetActive(false);
        rightFrame.SetActive(false);
    }

    public Calibration.CalibrationParameters GetCalibration()
    {
        return calibration;
    }

    void AddCalibrationParams(Material mat, Calibration.CameraCalibration calibParams, float w, float h, bool rectify = true)
    {
        mat.SetFloat("_K1", calibParams.distK1);
        mat.SetFloat("_K2", calibParams.distK2);
        mat.SetFloat("_K3", calibParams.distK3);
        mat.SetFloat("_P1", calibParams.distP1);
        mat.SetFloat("_P2", calibParams.distP2);
        mat.SetFloat("_CX", calibParams.cx / divider);
        mat.SetFloat("_CY", calibParams.cy / divider);
        mat.SetFloat("_FX", calibParams.fx / divider);
        mat.SetFloat("_FY", calibParams.fy / divider);
        mat.SetFloat("_W", w);
        mat.SetFloat("_H", h);
        mat.SetInt("_doRect", rectify ? 1 : 0);
    }

    // Use this for initialization
    void Awake()
    {

#if UNITY_ANDROID && !UNITY_EDITOR
            divider = 4; 
            targetWidth =  (int)(targetWidth/divider);
            targetHeight =  (int)(targetHeight/divider);
            calibrationName = "PACO";
            GetCalibrationParameters(); 
            // Get the resolution
            height = targetHeight;
            width = isStereo ? targetWidth / 2 : targetWidth;
            texWidth = IsStereo() ? 2 * width : width;
            channels = 4;
            Debug.Log("Initializing PACOCAM");
            InitCameraLink(texWidth, height, targetFPS);
#else

        // setup camera
        WebCamDevice[] devices = WebCamTexture.devices;

        string backCamName = "";
        /****/
        for (int i = 0; i < devices.Length; i++)
        {
            Debug.Log("Device:" + devices[i].name + " IS FRONT FACING:" + devices[i].isFrontFacing);
            if (device == devicesEnum.StereoCam && (devices[i].name == "3D USB" || devices[i].name == "3D USB Camera"))
            {
                backCamName = devices[i].name;
                calibrationName = "PACO";
            }
            else if (device == devicesEnum.ZED && (devices[i].name == "ZED-M"))
            {
                backCamName = devices[i].name;
                calibrationName = backCamName;
            }
        }
        GetCalibrationParameters();

        CameraTexture = new WebCamTexture(backCamName, (int)(targetWidth / divider), (int)(targetHeight / divider), targetFPS);
        CameraTexture.Play();

        // Get the resolution
        height = CameraTexture.height;
        width = isStereo ? CameraTexture.width / 2 : CameraTexture.width;
        texWidth = IsStereo() ? 2 * GetWidth() : GetWidth();
        channels = 4;
#endif

        Vector2[] uv = new Vector2[4];

#if UNITY_2018
        uv[0].x = 0.0f; uv[0].y = 1.0f;
        uv[1].x = 0.5f; uv[1].y = 0.0f;
        uv[2].x = 0.5f; uv[2].y = 1.0f;
        uv[3].x = 0.0f; uv[3].y = 0.0f;
#else
        uv[2].x = 0.0f; uv[2].y = 0.0f;
        uv[3].x = 0.5f; uv[3].y = 0.0f;
        uv[0].x = 0.0f; uv[0].y = 1.0f;
        uv[1].x = 0.5f; uv[1].y = 1.0f;
#endif

        Material LeftMaterial = leftFrame.GetComponent<Renderer>().material;
        Material RightMaterial = rightFrame.GetComponent<Renderer>().material;

#if UNITY_ANDROID && !UNITY_EDITOR
        renderTex = new Texture2D(texWidth, height, TextureFormat.RGBA32, false);
        renderTexAndroid = new Texture2D(texWidth, height, TextureFormat.RGBA32, false);
        leftFrame.GetComponent<Renderer>().material.SetTexture("_MainTex", renderTex);
        rightFrame.GetComponent<Renderer>().material.SetTexture("_MainTex", renderTex);
        leftFrame.GetComponent<Renderer>().material.SetInt("_flip", 1);
        rightFrame.GetComponent<Renderer>().material.SetInt("_flip", 1);

        renderPixel32 = renderTex.GetPixels32();
        renderPixelHandle = GCHandle.Alloc(renderPixel32, GCHandleType.Pinned);
        renderPixelPtr = renderPixelHandle.AddrOfPinnedObject();

        renderPixel32Android = renderTexAndroid.GetPixels32();
        renderPixelHandleAndroid = GCHandle.Alloc(renderPixel32Android, GCHandleType.Pinned);
        renderPixelPtrAndroid = renderPixelHandleAndroid.AddrOfPinnedObject();
#else
        if (!IsBuffered())
        {
            leftFrame.GetComponent<Renderer>().material.mainTexture = CameraTexture;
            rightFrame.GetComponent<Renderer>().material.mainTexture = CameraTexture;
        }
        else
        {
            renderTex = new Texture2D(texWidth, height, TextureFormat.RGBA32, false);
            leftFrame.GetComponent<Renderer>().material.SetTexture("_MainTex", renderTex);
            rightFrame.GetComponent<Renderer>().material.SetTexture("_MainTex", renderTex);
            leftFrame.GetComponent<Renderer>().material.SetInt("_flip", 0);
            rightFrame.GetComponent<Renderer>().material.SetInt("_flip", 0);

            renderPixel32 = renderTex.GetPixels32();
            renderPixelHandle = GCHandle.Alloc(renderPixel32, GCHandleType.Pinned);
            renderPixelPtr = renderPixelHandle.AddrOfPinnedObject();
        }
#endif

        if (calibration.leftCam.distK1 != -1 && calibration.rightCam.distK1 != -1)
        {
            AddCalibrationParams(LeftMaterial, calibration.leftCam, texWidth, height, rectify);
        }
        else
        {
            LeftMaterial.SetInt("_doRect", 0);
        }


        var mesh = leftFrame.GetComponent<MeshFilter>().mesh;
        mesh.uv = uv;

        if (calibration.leftCam.distK1 != -1 && calibration.rightCam.distK1 != -1)
        {
            AddCalibrationParams(RightMaterial, calibration.rightCam, texWidth, height, rectify);
        }
        else
        {
            RightMaterial.SetInt("_doRect", 0);
        }

        mesh = rightFrame.GetComponent<MeshFilter>().mesh;
        mesh.uv = uv;
        Debug.Log("Selected device: " + calibrationName + " with h: " + height + " w: " + width + " c: " + channels);

        imgBuffer.Init(texWidth, height, targetDelay);

        img = new Color32[texWidth * height];

        // Allocate in memory
        pixelHandle = GCHandle.Alloc(img, GCHandleType.Pinned);

    }
    public void NewDelay(int delay)
    {
        targetDelay = delay;
        if (debugCam) debugCam.text = targetDelay.ToString("F2");

        imgBuffer.NewDelay(targetDelay);
    }

    GCHandle pixelHandle;

    public bool IsBuffered()
    {
        return targetDelay > 0;
    }

    public bool IsReady()
    {
        // Is ready when the camera has been initialized and the correct resolution was stored
        return (height != 0 && width != 0) || this.enabled == false;
    }

    public int GetHeight() { return height; }
    public int GetWidth() { return width; }
    public bool IsStereo() { return isStereo; }
    public int GetChannels() { return channels; }

    public IntPtr GetPtr()
    {
        lock (pacoLock)
        {
            return pixelHandle.AddrOfPinnedObject();
        }
    }

    public Color32[] GetImgCopy()
    {
        lock (pacoLock)
        {
            var imgRef = img;

            if (imgRef != null) {

                //Debug.Log($"[CAPTURE] Returning img copy: {img}");
                Array.Copy(img, new Color32[img.Length], img.Length);
                //Debug.Log($"[CAPTURE] Returning img copy after copying: {img}");
                    
                return img;
            }
            return null;
        }

    }



    public IntPtr RenderPtr()
    {
        if (targetDelay > 0) return imgBuffer.GetPtr();
        else return pixelHandle.AddrOfPinnedObject();
    }

    public bool BufferReady()
    {
        return (IsBuffered() && imgBuffer.IsReady()) || !IsBuffered();
    }

    public void AddPublisher(CamPublisher pub)
    {
        Debug.Log($"Adding publisher {pub.connection_type}://{pub.ip}:{pub.port}{pub.topic}");
        publishers.Add(pub);
    }

    private void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        UpdateAndroid();
#else
        UpdateEditor();
#endif
    }

    public bool IsNewFrame()
    {
        return isNewFrame;
    }

    public void FrameUsed()
    {
        isNewFrame = false;
    }

    // Update is called once per frame
    void UpdateEditor()
    {
        if (IsReady())
        {
            // Get the Color32[] array from the webcam handler
            lock (pacoLock)
            {
                img = CameraTexture.GetPixels32();
                if (CameraTexture.didUpdateThisFrame)
                {
                    pixelHandle.Target = img;
                    if (IsBuffered()) imgBuffer.Add(CameraTexture.GetPixels32());
                    isNewFrame = true;
                }
            }
            // Publish the image
            foreach (var pub in publishers)
            {
                //pub.Publish(pixelHandle.AddrOfPinnedObject());
            }

            if (BufferReady())
            {
                renderPixelPtr = RenderPtr();
                renderTex.LoadRawTextureData(renderPixelPtr, texWidth * height * 4);
                renderTex.Apply();
            }
        }
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    void UpdateAndroid()
    {
        if (IsReady())
        {
            // Get the Color32[] array from the webcam handler
            /*renderPixelPtrAndroid = get_frame();
            if (renderPixelPtrAndroid != IntPtr.Zero)
            {
                
                if (IsBuffered())
                {
                    renderTexAndroid.LoadRawTextureData(renderPixelPtrAndroid, texWidth * height * 4);
                    pixelHandleAndroid.Target = renderTexAndroid.GetPixels32();
                    renderTexAndroid.Apply(); 
                    Debug.Log("PACOCAM: Image retrieved");
                    imgBuffer.Add(renderTexAndroid.GetPixels32());
                    if (BufferReady())
                    {
                        renderPixelPtr = RenderPtr();
                        renderTex.LoadRawTextureData(renderPixelPtr, texWidth * height * 4);
                        renderPixelPtr.Target = renderTex.GetPixels32();
                        renderTex.Apply();
                    }
                }
                else
                {
                    renderTex.LoadRawTextureData(renderPixelPtr, texWidth * height * 4);
                    renderPixelPtr.Target = renderTex.GetPixels32();
                    renderTex.Apply();
                }
            }
            else Debug.Log("No image retrieved..."); */
            renderPixelPtr = get_frame();
            if (renderPixelPtr != IntPtr.Zero)
            {
                lock(pacoLock) {
                    renderTex.LoadRawTextureData(renderPixelPtr, texWidth * height * 4);
                    img = renderTex.GetPixels32();
                    pixelHandle.Target = img;
                    //Debug.Log($"[CAPTURE] Reading img {img} from pointer {renderPixelPtr}");
                    renderTex.Apply();
                }

                // Publish the image
                foreach(var pub in publishers) {
                    //pub.Publish(pixelHandle.AddrOfPinnedObject());
                }

                if (IsBuffered())
                {   
                    imgBuffer.Add(renderTex.GetPixels32());
                    if (BufferReady())
                    {
                        renderPixelPtr = RenderPtr();
                        renderTex.LoadRawTextureData(renderPixelPtr, texWidth * height * 4);
                        renderTex.Apply();
                    }
                }
                else
                {
                    renderTex.LoadRawTextureData(renderPixelPtr, texWidth * height * 4);
                    pixelHandle.Target = renderTex.GetPixels32();
                    renderTex.Apply();
                }
            }
            else Debug.Log("No image retrieved..."); 
        }

    }
#endif

    public int GetCamDelay()
    {
        return targetDelay;
    }

    private void OnApplicationQuit()
    {
        renderPixelHandle.Free();
    }
}
