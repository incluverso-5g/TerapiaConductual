//======= Copyright (c) Stereolabs Corporation, All rights reserved. ===============

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.XR;
using Calibration;

using UnityEngine.Rendering;


/// <summary>
/// Responsible for actually mixing the real and virtual images, and displaying them in a 
/// Frame object within the camera rig. 
/// First, it displays the image of the ZED into a quad.
/// Then, it inserts the depth and normals inside the pipeline
/// Third, it computes the data for the light and send it to the shaders.
/// Finally, it post-processes the image, if post-processing is enabled. 
/// </summary>
public class RenderingPlane : MonoBehaviour
{
    public CameraCapture capture;
    public GameObject passthroughPlane;
    public GameObject renderingQuad;
    public GameObject renderingCamera;

    private int lefteyelayer = 28;
    private int righteyelayer = 29;
    private int lefteyelayerfinal = 30;
    private int righteyelayerfinal = 31;

    private Calibration.CalibrationParameters calibration;

    public enum sideEnum // your custom enumeration
    {
        Left,
        Right
    };
    public sideEnum side = sideEnum.Left;

    /// <summary>
    /// The Camera component representing an 'eye' of the ZED. Must be on the same GameObject as this component. 
    /// </summary>
    public Camera cam;
    /// <summary>
    /// Texture of the real world generated from the ZED. It may be the from the left or right 'eye.'
    /// Once created, the ZED SDK automatically updates it with each frame/image the ZED captures. 
    /// </summary>
    private Texture2D textureEye;
    public Texture2D TextureEye { get { return textureEye; } }

    [HideInInspector]
    private RenderTexture renderTextureTarget;
    public RenderTexture target
    {
        get { return renderTextureTarget; }
    }

    /// <summary>
    /// Default near plane value. Overrides camera's settings on start but will update if camera values change at runtime.
    /// </summary>
    private float nearplane = 0.01f;
    /// <summary>
    /// Default far plane value. Overrides camera's settings on start but will update if camera values change at runtime.
    /// </summary>
    private float farplane = 50000.0f;

    private Matrix4x4 projection = new Matrix4x4();

    private bool isInit = false;
    /// <summary>
    /// Configures materials/values/settings needed for post-processing and displaying in proper aspect ratio. 
    /// </summary>
    private void InitRenderingPlane()
    {
        ApplyLayers();
        GetCalibrationParameters();
        FillProjectionMatrix(farplane, nearplane);
        SetProjection(nearplane, farplane);
        if (renderingQuad != null && renderingCamera != null) CreateRenderTexture();
        CreateRigDisplayer();
        Setup();
        isInit = true;
        //this.enabled = false; 
    }

    private void ApplyLayers()
    {
        if (side == sideEnum.Right)
        {
            SetLayerRecursively(cam.gameObject, lefteyelayer);
            passthroughPlane.layer = lefteyelayer;
            cam.cullingMask |= (1 << lefteyelayer);
            cam.cullingMask &= ~(1 << righteyelayer);
            cam.cullingMask &= ~(1 << righteyelayerfinal);
            cam.cullingMask &= ~(1 << lefteyelayerfinal);
        }
        else if (side == sideEnum.Left)
        {
            SetLayerRecursively(cam.gameObject, righteyelayer);
            passthroughPlane.layer = righteyelayer;
            cam.cullingMask |= (1 << righteyelayer);
            cam.cullingMask &= ~(1 << lefteyelayer);
            cam.cullingMask &= ~(1 << lefteyelayerfinal);
            cam.cullingMask &= ~(1 << righteyelayerfinal);
        }
    }

    public static void SetLayerRecursively(GameObject go, int layerNumber)
    {
        if (go == null) return;
        foreach (Transform trans in go.GetComponentsInChildren<Transform>(true))
        {
            trans.gameObject.layer = layerNumber;
        }
    }

    private void GetCalibrationParameters()
    {
        calibration = capture.GetCalibration();
    }

    /// <summary>
    /// Configures numerous settings that can't be set until the ZED is fully initialized. 
    /// Subscribed to ZEDManager.OnZEDReady in OnEnable(). 
    /// </summary>
    void Setup()
    {
        //Move the plane with the optical centers.
        float plane_distance = 1f;
        Vector4 opticalCenters = ComputeOpticalCenterOffsets(plane_distance);
        if (passthroughPlane != null) passthroughPlane.transform.localPosition = new Vector3(0f, 0f, plane_distance); // opticalCenters.x + calibration.Trans.x / 2, -1.0f * opticalCenters.y, plane_distance);
        //if (side == sideEnum.Left) transform.localPosition = new Vector3(-calibration.Trans.x / 2, 0, calibration.Trans.z); // opticalCenters.x + calibration.Trans.x / 2, -1.0f * opticalCenters.y, plane_distance);
        //if (side == sideEnum.Right) transform.localPosition = new Vector3(calibration.Trans.x / 2, 0, calibration.Trans.z); // opticalCenters.x + calibration.Trans.x / 2, -1.0f * opticalCenters.y, plane_distance);

        //if (side == sideEnum.Left) transform.localPosition = Vector3.zero; // opticalCenters.x + calibration.Trans.x / 2, -1.0f * opticalCenters.y, plane_distance);
        //if (side == sideEnum.Right) transform.localPosition = Vector3.zero; // opticalCenters.x + calibration.Trans.x / 2, -1.0f * opticalCenters.y, plane_distance);

        //Set the camera's parameters based on the ZED's, and scale the screen based on its distance.
        if (capture.IsReady())
        {
            float vFOV = GetFOVForPassthrough();
            Debug.Log("POV :" + vFOV * Mathf.Rad2Deg);
            cam.fieldOfView = vFOV * Mathf.Rad2Deg;
            //mainCamera.projectionMatrix = zedCamera.Projection;
            SetProjection(nearplane, farplane);
            cam.nearClipPlane = nearplane;
            cam.farClipPlane = farplane;
            //mainCamera.nearClipPlane = 0.1f;
            //mainCamera.farClipPlane = 500.0f;
            if (passthroughPlane != null) scale(passthroughPlane.gameObject, vFOV);
        }
        else //Just scale the screen. 
        {
            if (passthroughPlane != null) scale(passthroughPlane.gameObject, cam.fieldOfView);
        }
        if (passthroughPlane != null)
        {
            passthroughPlane.transform.localPosition = new Vector3(0f, 0f, plane_distance);// *calibration.sizeAdjust);
            //passthroughPlane.transform.localScale = new Vector3(calibration.sizeAdjust* passthroughPlane.transform.localScale.x, calibration.sizeAdjust* passthroughPlane.transform.localScale.y, calibration.sizeAdjust* passthroughPlane.transform.localScale.z);
        }
        // opticalCenters.x + calibration.Trans.x / 2, -1.0f * opticalCenters.y, plane_distance);

    }

    /// <summary>
    /// Holds a camera resolution as two pointers (for height and width) for easy
    /// passing back and forth to the ZED Unity wrapper. 
    /// </summary>
    struct Resolution
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public Resolution(uint width, uint height)
        {
            this.width = (System.UIntPtr)width;
            this.height = (System.UIntPtr)height;
        }

        public System.UIntPtr width;
        public System.UIntPtr height;
    };

    private void CreateRenderTexture()
    {
        //transform.localRotation = Quaternion.identity;
        //transform.localPosition = new Vector3(0, 0, 0);
        if (cam.stereoTargetEye != StereoTargetEyeMask.None)
        {
            if (capture.IsReady())
            {
                // TODO CHECK THIS
                renderTextureTarget = new RenderTexture((int)(1.5f * cam.pixelWidth), (int)(1.5f * cam.pixelHeight), 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = renderTextureTarget;
            }
        }
    }

    /// <summary>
	/// Create a GameObject to display the ZED in an headset (ZED-M Only).
    /// </summary>
    /// <returns></returns>
    private void CreateRigDisplayer()
    {

        float perception_distance = 0.2f;
        float zed2eye_distance = 0.1f;
        float plane_distance = 10f;

        if (side == sideEnum.Left)
        {

            /*Screens left and right */
            if (renderingQuad != null && renderingCamera != null)
            {
                MeshRenderer meshLeftScreen = renderingQuad.GetComponent<MeshRenderer>();
                meshLeftScreen.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                meshLeftScreen.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
                meshLeftScreen.receiveShadows = false;
                meshLeftScreen.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
                meshLeftScreen.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                GameObject.Destroy(renderingQuad.GetComponent<MeshCollider>());
                renderingQuad.GetComponent<Renderer>().material.mainTexture = renderTextureTarget;

                renderingCamera.transform.localPosition = Vector3.zero;
                Camera camL = renderingCamera.GetComponent<Camera>();
                camL.nearClipPlane = 0.01f;
                camL.stereoTargetEye = StereoTargetEyeMask.Left; //Temporary setting to fix loading screen issue.
                camL.renderingPath = RenderingPath.Forward;//Minimal overhead
                camL.clearFlags = CameraClearFlags.Color;
                camL.backgroundColor = Color.black;
                camL.allowHDR = false;
                camL.allowMSAA = false;

                float vFOV = GetFOVYFromProjectionMatrix(projection);
                scaleXY(renderingQuad.gameObject, vFOV, vFOV);
                //camL.projectionMatrix = projection; 
                //var scale_height = 2.0f * Mathf.Tan(0.5f * camL.fieldOfView * Mathf.Deg2Rad) * plane_distance;
                //var scale_width = scale_height * capture.GetWidth() / capture.GetHeight();
                //leftScreen.transform.localScale = new Vector3(0.01f*UnityEngine.XR.XRSettings.eyeTextureHeight, 0.01f * UnityEngine.XR.XRSettings.eyeTextureWidth, 1f);
            }
            /*Camera left and right*/

            //renderingQuad.transform.localPosition = new Vector3(0f, 0f, plane_distance);
            Quaternion rendRot = passthroughPlane.transform.localRotation;
            Vector3 rendPos = passthroughPlane.transform.localPosition;
            Vector3 rendSca = passthroughPlane.transform.localScale;
            passthroughPlane.transform.localPosition = rendPos;
            passthroughPlane.transform.localRotation = rendRot;
            passthroughPlane.transform.localScale = rendSca;



        }
        else if (side == sideEnum.Right)
        {

            if (renderingQuad != null && renderingCamera != null)
            {
                MeshRenderer meshRightScreen = renderingQuad.GetComponent<MeshRenderer>();
                meshRightScreen.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                meshRightScreen.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
                meshRightScreen.receiveShadows = false;
                meshRightScreen.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
                meshRightScreen.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                GameObject.Destroy(renderingQuad.GetComponent<MeshCollider>());
                renderingQuad.GetComponent<Renderer>().material.mainTexture = renderTextureTarget;

                renderingCamera.transform.localPosition = Vector3.zero;
                Camera camR = renderingCamera.GetComponent<Camera>();
                camR.nearClipPlane = 0.01f;
                camR.renderingPath = RenderingPath.Forward;//Minimal overhead
                camR.clearFlags = CameraClearFlags.Color;
                camR.backgroundColor = Color.black;
                camR.stereoTargetEye = StereoTargetEyeMask.Right; //Temporary setting to fix loading screen issue.
                camR.allowHDR = false;
                camR.allowMSAA = false;

                float vFOV = GetFOVYFromProjectionMatrix(projection);
                scaleXY(renderingQuad.gameObject, vFOV, vFOV);
                //rightScreen.transform.localScale = new Vector3(0.01f * UnityEngine.XR.XRSettings.eyeTextureHeight, 0.01f * UnityEngine.XR.XRSettings.eyeTextureWidth, 1f);
            }


            //renderingQuad.transform.localPosition = new Vector3(0f, 0f, plane_distance);
            //var scale_height = 2.0f * Mathf.Tan(0.5f * camR.fieldOfView * Mathf.Deg2Rad) * plane_distance;
            //var scale_width = scale_height * capture.GetWidth() / capture.GetHeight();

            Quaternion rendRot = passthroughPlane.transform.localRotation;
            Vector3 rendPos = passthroughPlane.transform.localPosition;
            Vector3 rendSca = passthroughPlane.transform.localScale;
            passthroughPlane.transform.localPosition = rendPos;
            passthroughPlane.transform.localRotation = rendRot;
            passthroughPlane.transform.localScale = rendSca;

            //rightScreen.transform.localScale = new Vector3(scale_width, scale_height, 1f);
        }

        return;
    }


    public Vector4 ComputeOpticalCenterOffsets(float planeDistance)
    {
        IntPtr p = IntPtr.Zero;
        Resolution imageResolution = new Resolution((uint)capture.GetWidth(), (uint)capture.GetHeight());


        Vector4 calibLeft = new Vector4(calibration.leftCam.fx, calibration.leftCam.fy, calibration.leftCam.cx, calibration.leftCam.cy);

        var l_shiftX = -(calibration.leftCam.cx - capture.GetWidth() / 2.0f) / capture.GetWidth();
        var l_shiftY = (calibration.leftCam.cy - capture.GetHeight() / 2.0f) / capture.GetHeight();
        var shift3D = projection.transpose * (new Vector3(l_shiftX, l_shiftY, 1));
        Debug.Log(shift3D.ToString("F6"));

        Vector4 calibRight = new Vector4(calibration.rightCam.fx, calibration.rightCam.fy, calibration.rightCam.cx, calibration.rightCam.cy);
        /*
        p = dllz_compute_optical_center_offsets(ref calibLeft, ref calibRight, imageResolution, planeDistance);

        if (p == IntPtr.Zero)
        {
            return new Vector4();
        }
        Vector4 parameters = (Vector4)Marshal.PtrToStructure(p, typeof(Vector4));
        return parameters;*/
        return new Vector4();

    }

    public void FillProjectionMatrix(float zFar = 500, float zNear = 0.1f)
    {
        float fovx = 4 * calibration.leftCam.vFOV * Mathf.Deg2Rad;
        float fovy = 4 * calibration.leftCam.vFOV * Mathf.Deg2Rad;
        Debug.Log("FOVX: " + fovx);

        float f_imageWidth = (float)capture.GetWidth();
        float f_imageHeight = (float)capture.GetWidth();

        projection = cam.projectionMatrix;

        //Manually construct the matrix based on initialization/calibration values. 
        projection[0, 0] = 1.0f / Mathf.Tan(fovx * 0.5f); //Horizontal FoV.
        projection[0, 1] = 0;
        //projection[0, 2] = 2.0f * ((f_imageWidth - 1.3f * calibration.leftCam.cx) / f_imageWidth) - 1.0f; //Horizontal offset.
        projection[0, 3] = 0;

        projection[1, 0] = 0;
        projection[1, 1] = 1.0f / Mathf.Tan(fovy * 0.5f); //Vertical FoV.
        //projection[1, 2] = -(2.0f * ((f_imageHeight - 1.3f * calibration.leftCam.cy) / f_imageHeight) - 1.0f); //Vertical offset.
        projection[1, 3] = 0;

        projection[2, 0] = 0;
        projection[2, 1] = 0;
        projection[2, 2] = -(zFar + zNear) / (zFar - zNear); //Near and far planes.
        projection[2, 3] = -(2.0f * zFar * zNear) / (zFar - zNear); //Near and far planes.

        projection[3, 0] = 0;
        projection[3, 1] = 0;
        projection[3, 2] = -1;
        projection[3, 3] = 0.0f;

    }

    /// <summary>
    /// Gets the vertical field of view from the given projection matrix, to bypass a round number.
    /// </summary>
    /// <param name="projection">Projection matrix from a camera.</param>
    /// <returns></returns>
    float GetFOVYFromProjectionMatrix(Matrix4x4 _projection)
    {
        return Mathf.Atan(1 / _projection[1, 1]) * 2.0f;
        //return Mathf.Atan(1 / (1.0f / Mathf.Tan(calibration.leftCam.vFOV * Mathf.Deg2Rad * 0.5f))) * 2.0f;
    }

    float GetFOVForPassthrough()
    {
        return Mathf.Atan(capture.GetHeight() / (2f * calibration.leftCam.fy / capture.divider)) * 2.0f;
    }

    /// <summary>
    /// Gets the horizontal field of view from the given projection matrix.
    /// </summary>
    /// <param name="projection">Projection matrix from a camera.</param>
    /// <returns></returns>
	float GetFOVXFromProjectionMatrix(Matrix4x4 projection)
    {
        return Mathf.Atan(1 / projection[0, 0]) * 2.0f;
    }

    /// <summary>
    /// Scales the canvas in front of the camera so that it fills the whole screen exactly. 
    /// </summary>
    /// <param name="screen">Canvas object.</param>
    /// <param name="fov">Camera's vertical field of view. </param>
	private void scale(GameObject screen, float fov)
    {
        float height = Mathf.Tan(0.5f * fov) * Vector3.Distance(screen.transform.localPosition, Vector3.zero) * 2;
        screen.transform.localScale = new Vector3((height * capture.GetWidth() / capture.GetHeight()), height, 1);
    }

    private void scaleXY(GameObject screen, float fovH, float fovV)
    {
        float height = Mathf.Tan(0.5f * fovV) * Vector3.Distance(screen.transform.localPosition, Vector3.zero) * 2;
        float width = Mathf.Tan(0.5f * fovH) * Vector3.Distance(screen.transform.localPosition, Vector3.zero) * 2;
        screen.transform.localScale = new Vector3(width, height, 1);
    }


    /// <summary>
    /// Updates the output size to fit the window at 16:9 and the bounds for light filtering, and calculates the lighting. 
    /// </summary>
    void Update()
    {
        if (!isInit && capture.IsReady())
        {
            InitRenderingPlane();
        }
        else if (capture.IsReady() && (cam.nearClipPlane != nearplane || cam.farClipPlane != farplane))
        {
            SetProjection(nearplane, farplane); //If the camera's near/far planes changed, update the matrix. 
        }

    }

    /// <summary>
    /// Assigns the projection matrix from the ZED to this camera with the specified near/far planes. 
    /// </summary><remarks>
    /// Adjusts the matrix values from a copy rather than reassigning them in ZEDCamera to avoid getting applied
    /// to all copies of the camera. 
    ///</remarks>
    ///<param name="near">Desired near plane distance.</param>
    ///<param name="far">Desired far plane distance.</param>
    private void SetProjection(float near = 0.01f, float far = 500f)
    {
        //float near = mainCamera.nearClipPlane;
        //float far = mainCamera.farClipPlane;

        Matrix4x4 newmat = projection;
        newmat[2, 2] = -(far + near) / (far - near);
        newmat[2, 3] = -(2.0f * far * near) / (far - near);
        cam.projectionMatrix = newmat;
        //cam.aspect *= 1 / cam.aspect;
        //cam.fieldOfView *= cam.aspect; 
        nearplane = near;
        farplane = far;
    }

}




