using UnityEngine;
using System.Collections.Generic;

/*Left 2.839335491269117 [[864.48435752   0.         680.50825   ]
 [  0.         862.12681662 443.34404901]
 [  0.           0.           1.        ]] [[-0.46547608  0.39920524  0.00961082 -0.00130632 -0.25853387]]
Right 3.0379183842973156 [[857.83435086   0.         714.13761045]
 [  0.         858.94201716 495.94082508]
 [  0.           0.           1.        ]] [[-4.28509921e-01  3.33469669e-01  4.06844469e-04 -1.15900523e-03
  -3.05151797e-01]]*/


// - 0.0255, 0.002
namespace Calibration
{


    public struct CameraCalibration
    {
        public CameraCalibration(float _cx, float _cy, float _fx, float _fy, float _vFOV, float _hFOV, float _dFOV, float _distK1 = -1, float _distK2 = -1, float _distK3 = -1, float _distP1 = -1, float _distP2 = -1)
        {
            cx = _cx;
            cy = _cy;
            fx = _fx;
            fy = _fy;
            vFOV = _vFOV;
            hFOV = _hFOV;
            dFOV = _dFOV;
            distK1 = _distK1;
            distK2 = _distK2;
            distK3 = _distK3;
            distP1 = _distP1;
            distP2 = _distP2;
        }

        public float cx;
        public float cy;
        public float fx;
        public float fy;
        public float vFOV;
        public float hFOV;
        public float dFOV;
        public float distK1;
        public float distK2;
        public float distK3;
        public float distP1;
        public float distP2; 
    }

    public struct CalibrationParameters
    {
        public CalibrationParameters(Vector3 _trans, Vector3 _rot, CameraCalibration _left, CameraCalibration _right, float _sizeAdjust, int _timeDelay)
        {
            Trans = _trans;
            Rot = _rot;
            leftCam = _left;
            rightCam = _right;
            sizeAdjust = _sizeAdjust;
            timeDelay = _timeDelay;
        }
        public Vector3 Trans;
        public Vector3 Rot;
        public CameraCalibration leftCam;
        public CameraCalibration rightCam;
        public float sizeAdjust;
        public int timeDelay;
    }

    static class Calibration
    {


        static public Dictionary<string, CalibrationParameters> calibrationParams = new Dictionary<string, CalibrationParameters>()
        {
            { "Default", new CalibrationParameters(new Vector3(0.063f, 0.00f, 0.115f),
                                                 new Vector3(0f, 0f, 0f),
                                                 new CameraCalibration(628.49f, 365.31f, 678.38f ,678.38f, 55.91f, 86.66f, 94.53f),
                                                 new CameraCalibration(628.49f, 365.31f, 678.38f ,678.38f, 55.91f, 86.66f, 94.53f), 1.3f, 0) },
            {  "ZED-M", new CalibrationParameters(new Vector3(0.063f, 0.00f, 0.115f),
                                                 new Vector3(0f, 0f, 0f),
                                                 new CameraCalibration(628.49f, 365.31f, 678.38f ,678.38f, 55.91f, 86.66f, 94.53f),
                                                 new CameraCalibration(628.49f, 365.31f, 678.38f ,678.38f, 55.91f, 86.66f, 94.53f), 1.3f, 250) },
            { "PACO",  new CalibrationParameters(new Vector3(0.063f, 0.00f, 0.115f),
                                                 new Vector3(0f, 0f, 0f),
                                                 new CameraCalibration(703.82f, 440.39f, 856.29f, 852.04f, 55.91f, 86.66f, 94.53f, -0.465f, 0.399f, -0.258f, 0.00961082f,-0.00130632f),
                                                 new CameraCalibration(703.82f, 440.39f, 856.29f, 852.04f, 55.91f, 86.66f, 94.53f, -0.465f, 0.399f, -0.258f, 0.00961082f,-0.00130632f), 1.2f, 100) }
        };
    }
}


