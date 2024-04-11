using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using UnityEngine;

public struct MarkerPose
{
    public int valid;
    public int id;
    public float x;
    public float y;
    public float z;
    public float rx;
    public float ry;
    public float rz;
    public int length;
}

public struct CameraParams
{
    public float fx;
    public float fy;
    public float cx;
    public float cy;
    public float k1;
    public float k2;
    public float k3;
    public float k4;
    public float k5;
}

public class MarkerTracker : MonoBehaviour
{
    private bool wrapperVerbose = false;
    public bool IsCamTrackerReady = false;
    public GameObject referenceCamera;
    public CameraCapture cameraCapture;
    public PlaceScene placeScene;

    [Range(0.5f, 1.5f)]
    public float multiplier = 1f;
    public Vector3 posAdjust = Vector3.zero; 

    [System.Serializable]
    public struct TrackedObjects
    {
        public int id;
        public float size;
        public GameObject go;
        public bool disableOnTrack; 
    }
    [SerializeField]
    public List<TrackedObjects> trackedObjects = new List<TrackedObjects>();
    private Dictionary<int, TrackedObjects> trackedDic = new Dictionary<int, TrackedObjects>();

    CameraParams camParams;

    // DLL name
    const string nameDll = "camera-tracker";

    // Calibration marker
    bool DebuggingCalibration = false; // true for debugging
    float minCalibDifference = 0;
    int CalibMarkerId = 42;
    bool CalibMarkerDone = false;
    String CalibMarkerName = "CalibMarker";
    String CalibPointerName = "CalibPointer";
    GameObject CalibMarker, CalibPointer;
    private IntPtr cameraTracker = IntPtr.Zero;
    bool isStereo;
    bool isInit = false;

    [DllImport(nameDll, EntryPoint = "CreateInstance")]
    private static extern IntPtr create_instance(int imageWidth, int imageHeight, float fx, float fy, float cx, float cy, float k1, float k2, float k3, float k4, float k5, IntPtr camParams, float defaultSize = 0.16f, bool isStereo = true);

    [DllImport(nameDll, EntryPoint = "RegisterMarkerForTracking")]
    private static extern void register_marker(IntPtr obj, int markerId, float markerSize);
#if !UNITY_ANDROID || UNITY_EDITOR
    [DllImport(nameDll, EntryPoint = "EnableDebug")]
    private static extern void enable_debug(IntPtr obj);
#endif

    [DllImport(nameDll, EntryPoint = "GetMarkerPose")]
    private static extern IntPtr get_marker_pose(IntPtr obj, IntPtr data);

    [DllImport(nameDll, EntryPoint = "FreeMarkers")]
    private static extern IntPtr free_markers(IntPtr obj);

    private delegate void DebugCallback(string message);

    [DllImport(nameDll, EntryPoint = "RegisterDebugCallback")]
    private static extern void RegisterDebugCallback(DebugCallback callback);

    void Start()
    {
        if (referenceCamera == null || cameraCapture == null) this.enabled = false;
        else
        {
            foreach (var trackedObj in trackedObjects)
            {
                trackedDic.Add(trackedObj.id, trackedObj);
            }
        }
    }

    private static void DebugMethod(string message)
    {
        Debug.Log("UnamangedCode: " + message);
    }

    private void InitCameraTracker(int camHeight, int camWidth, Calibration.CameraCalibration camCalib, bool stereo)
    {
        if (cameraTracker == IntPtr.Zero)
        {
            camParams.fx = camCalib.fx / cameraCapture.divider;
            camParams.fy = camCalib.fy / cameraCapture.divider;
            camParams.cx = camCalib.cx / cameraCapture.divider;
            camParams.cy = camCalib.cy / cameraCapture.divider;
            camParams.k1 = camCalib.distK1;
            camParams.k2 = camCalib.distK2;
            camParams.k3 = camCalib.distP1;
            camParams.k4 = camCalib.distP2;
            camParams.k5 = camCalib.distK3;
            RegisterDebugCallback(new DebugCallback(DebugMethod));

            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(camCalib));
            Marshal.StructureToPtr(camCalib, ptr, false);
            Debug.Log("Init tracker: " + 2 * camWidth + " h: " + camHeight);
            cameraTracker = create_instance(2 * camWidth, camHeight, camParams.fx, camParams.fy, camParams.cx, camParams.cy, camParams.k1, camParams.k2, camParams.k3, camParams.k4, camParams.k5, ptr, 0.145f, true);
            Marshal.FreeHGlobal(ptr);
            //enable_debug(cameraTracker);

            IsCamTrackerReady = true;

            if (cameraTracker == IntPtr.Zero)
            {
                Debug.Log("ERROR initializing camera-tracker");
            }
            else
            {
                // Register markers
                foreach (var obj in trackedObjects)
                {
                    register_marker(cameraTracker, obj.id, obj.size);
                }
                if (placeScene != null) register_marker(cameraTracker, placeScene.id, placeScene.size);
                Debug.Log("CAMERA-TRACKER initialized");
                //enable_debug(cameraTracker);
            }
        }
        isStereo = stereo;
        isInit = true;
    }

    List<MarkerPose> GetMarkers(IntPtr image)
    {
        List<MarkerPose> markers = new List<MarkerPose>();

        if (image != IntPtr.Zero)
        {

            DateTime lastUpdateTime = DateTime.Now;
            IntPtr markerPoseArray = get_marker_pose(cameraTracker, image);
            //IntPtr markerPoseArray = get_marker_pose(cameraTracker, image.GetPtr(sl.ZEDMat.MEM.MEM_CPU));

            Double elapsedMillisecs = ((TimeSpan)(DateTime.Now - lastUpdateTime)).TotalMilliseconds;
            //Debug.Log("get_marker_pose time = " + elapsedMillisecs);

            if (markerPoseArray != IntPtr.Zero)
            {
                // We use the length field of the first marker to read out all the array entries
                var FirstMarker = (MarkerPose)Marshal.PtrToStructure(new IntPtr(markerPoseArray.ToInt64()), typeof(MarkerPose));
                for (int i = 0; i < FirstMarker.length; ++i)
                {
                    int size = Marshal.SizeOf(typeof(MarkerPose));
                    var data = new IntPtr(markerPoseArray.ToInt64() + size * i);
                    var marker = (MarkerPose)Marshal.PtrToStructure(data, typeof(MarkerPose));
                    markers.Add(marker);
                }

                // Callback c++ library to free-up markers memory ..
                free_markers(cameraTracker);
            }
        }
        return markers;
    }

    public Quaternion ToRotation(Vector3 rvec)
    {
        // Convert the vector from left-handed to right-handed
        Vector3 angleAxis = new Vector3(rvec.x, rvec.y, rvec.z);
        Vector3 unitVector = angleAxis.normalized;
        float angle = -angleAxis.magnitude;

        // Convert from axis-angle to quaternion
        Quaternion rotation;
        float sinHalfAngle = Mathf.Sin(angle / 2);
        rotation.x = unitVector.x * sinHalfAngle;
        rotation.y = unitVector.y * sinHalfAngle;
        rotation.z = unitVector.z * sinHalfAngle;
        rotation.w = Mathf.Cos(angle / 2);

        // Re-orient to put the y axis up
        rotation *= Quaternion.Euler(90f, 0f, 0f);

        return rotation;
    }

    void UpdateObjectPose(GameObject obj, MarkerPose pose)
    {
        if (pose.valid != 1)
            return;
        obj.SetActive(true);
        var parent = obj.transform.parent;
        Vector3 rvec = new Vector3(-pose.rx, -pose.ry, -pose.rz);
        Vector3 tvec = new Vector3(pose.x, pose.y, pose.z);   // Convert the vector from left-handed to right-handed

        obj.transform.SetParent(referenceCamera.transform);
        obj.transform.localRotation = ToRotation(rvec);

        // The extrensics we get from the AruCo library are relative to the left camera. We have to 
        // get the corresponding ones relative to the HMD (zigRoot)
        obj.transform.localPosition = tvec*multiplier + posAdjust;// + new Vector3(-0.030f, 0f, -0.10f);

        obj.transform.SetParent(parent);
    }

    void DisableAll()
    {
        foreach (var trackedObj in trackedObjects)
        {
            if(trackedObj.disableOnTrack)
                trackedObj.go.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (cameraCapture.IsReady() && !isInit)
        {
            InitCameraTracker(cameraCapture.GetHeight(), cameraCapture.GetWidth(), cameraCapture.GetCalibration().leftCam, cameraCapture.IsStereo());
        }
        if (isInit && cameraCapture.BufferReady())
        {
           DisableAll(); 
            var markers = GetMarkers(cameraCapture.RenderPtr());
            if (markers.Count > 0)
            {
                foreach (var m in markers)
                {
                    if (m.valid > 0)
                    {
                        if (Vector3.Distance(new Vector3(m.x, m.y, m.z), Vector3.zero) < 1000)
                        {
                            if (trackedDic.ContainsKey(m.id))
                            {
                                trackedDic[m.id].go.SetActive(true);
                                if (trackedDic.ContainsKey(m.id)) UpdateObjectPose(trackedDic[m.id].go, m);
                            }
                            if (placeScene != null)
                                if (m.id == placeScene.id) placeScene.AddPose(new Vector3(m.x, m.y, m.z), new Vector3(-m.rx, -m.ry, -m.rz));
                        }
                        else
                        {
                            //Debug.Log("Distance: " + Vector3.Distance(new Vector3(m.x, m.y, m.z), Vector3.zero));
                        }
                    }
                }
            }
        }
    }
}
