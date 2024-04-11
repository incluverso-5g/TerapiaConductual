
Shader "WebcamChromaGood"
{
	Properties{
	_MainTex("Base (RGB)", 2D) = "white" {}
	_fslider("fslider", Range(0, 2)) = 1
	_cslider("cslider", Range(0, 2)) = 1
	_k1slider("k1slider", Range(0, 2)) = 1
	_k2slider("k2slider", Range(0, 2)) = 1
	_k3slider("k3slider", Range(0, 2)) = 1
	_p1slider("p1slider", Range(-10, 10)) = 1
	_p2slider("p2slider", Range(-10, 10)) = 1
	}

		SubShader{
		Tags { "Queue" = "Overlay" "RenderType" = "Opaque"}
		//Tags { "Queue" = "Overlay" "RenderType" = "Opaque"}
		Cull back
		//Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent"}    
		//ZTest Off ZWrite On Lighting Off Cull Off Fog{ Mode Off} Blend One Zero

	  /***** For AnDroid *****/
		ZWrite On
		ZTest Off
		Blend srcalpha oneminussrcalpha
		/****** For Android ****/

		  LOD 100

		  Pass{
			AlphaToMask On

			  CGPROGRAM
		// compile directives
#pragma vertex vert
#pragma fragment frag
#pragma target 2.0
#pragma multi_compile_fog

#include "UnityCG.cginc"

  struct appdata_t {
	float4 vertex : POSITION;
	float2 texcoord : TEXCOORD0;
	UNITY_VERTEX_INPUT_INSTANCE_ID
  };

	struct v2f {
		float4 pos : SV_POSITION;
		float2 tex0 : TEXCOORD0;
	UNITY_FOG_COORDS(1)
	UNITY_VERTEX_OUTPUT_STEREO
  };

  sampler2D _MainTex;
	float4 _MainTex_ST;
  sampler2D _MaskTex;
  float _K1;
  float _K2;
  float _K3;
  float _P1;
  float _P2;
  float _k1slider;
  float _k2slider;
  float _k3slider;
  float _p1slider;
  float _p2slider;
  float _fslider;
  float _cslider;
  float _FX;
  float _FY;
  float _CX;
  float _CY;
  float _W;
  float _H;
  int _doRect;
  int _flip;
  int _applyOffloading;
  int _applyGreen;
  int _applyChroma;
  int _applyThreshold;

  // Thresholds variables
  float4 _thresCbCr;
  float _alphaThres;
  int _debug = false; 

  float3 RGBToHSV(float3 c)
  {
	  float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
	  float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
	  float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));
	  float d = q.x - min(q.w, q.y);
	  float e = 1.0e-10;
	  return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
  }

  float3 RGBToYCbCr(float3 c)
  {
	  float3 lumi = float3(0.2990, 0.5870, 0.1140);
	  float3 u_chroma = float3(0.5000, -0.4186, -0.0813);
	  float3 v_chroma = float3(-0.1687, -0.3312, 0.5000);

	  float cr = u_chroma.r * c.r + u_chroma.g * c.g + u_chroma.b * c.b;
	  float cb = v_chroma.r * c.r + v_chroma.g * c.g + v_chroma.b * c.b;
	  float  y = lumi.r * c.r + lumi.g * c.g + lumi.b * c.b;

	  return float3(y, cb, cr);
  }

  float2 RectifyImage(float2 uv)
  {
	  float2 xy;
	  float k1 = _K1 * _k1slider;  // constant for radial distortion correction
	  float k2 = _K2 * _k2slider;
	  float k3 = _K3 * _k3slider;
	  float p1 = _P1 * _p1slider;
	  float p2 = _P2 * _p2slider;
	  float fx = _FX * _fslider;
	  float fy = _FY * _fslider;
	  float cx = _CX * _cslider;
	  float cy = _CY * _cslider;
	  float2 imSize = float2(_W, _H);

	  /*float p1 = 0.0042254;
	  float p2 = -0.00151511;
	  float fx = 856.29;
	  float fy = 856.29;
	  float cx = 703.82;
	  float cy = 440.39f;
	  float2 imSize = float2(1280, 960);*/

	  float2 ff = float2(fx, fy) / imSize;
	  float2 cc = float2(cx, cy) / imSize;
	  xy = ((uv.xy) - cc) / ff;

	  float r = dot(xy, xy);
	  float r2 = r * r;
	  float r4 = r2 * r2;
	  float r6 = r2 * r2 * r2;
	  float coeff = (k1 * r2 + k2 * r4 + k3 * r6);
	  float dx = p1 * 2.0 * xy.x * xy.y + p2 * (r2 + 2.0 * xy.x * xy.x);
	  float dy = p1 * (r2 + 2.0 * xy.y * xy.y) + p2 * 2.0 * xy.x * xy.y;
	  xy = (xy + xy * coeff.xx + float2(dx, dy));

	  xy = xy * ff + cc;
	  return xy;
  }

  int ApplySkinChroma(float3 rgb)
  {
	  int chroma = 0;
	  float3 ycbcr = RGBToYCbCr(rgb);

	  float2 u_crth = float2(0.03525f, 0.0625f);

	  float alpha = ycbcr.z - u_crth.x;
	  float denom = u_crth.y;
	  float ag1 = clamp(alpha / denom, 0.0, 1.0);

	  if (rgb.g > 0.9 || ag1 > 0.0) {
		  chroma = 1;
	  }
	  return chroma;
  }
  int ApplyGreenChroma(float3 rgb)
  {
	  float _minHue = 0.25;
	  float _minSaturation = 0.33;
	  float _minValue = 0.16;
	  float _hue = 0.52;
	  float _saturation = 1;
	  float _value = 0.72;
	  float _y = 1;
	  float _cb = 1;
	  float _cr = -0.2;
	  float _miny = 0;
	  float _mincb = 0;
	  float _mincr = 0;
	  float _R = 0.53;
	  float _G = 0.21;
	  float _B = 0.71;

	  int green = 0;
	  float3 hsv = RGBToHSV(rgb);
	  float3 ycbcr = RGBToYCbCr(rgb);
	  if ((_minHue < hsv.x && hsv.x < _hue) && (_minSaturation < hsv.y && hsv.y < _saturation) && (_minValue < hsv.z && hsv.z < _value))
	  {
		  green = 1;
	  }

	  float2 u_crth = float2(_mincr, _cr);

	  float a = ycbcr.z - u_crth.x;
	  float denom = u_crth.y;
	  float ag1 = clamp(a / denom, 0.0, 1.0);

	  if (ag1 > 0 && rgb.g > _G && rgb.b < _B && rgb.r < _R) //((_miny < ycbcr.x && ycbcr.x < _y) && (_mincb < ycbcr.y && ycbcr.y < _cb) && (_mincr < ycbcr.z && ycbcr.z < _cr))
	  {
		  green = green;
	  }
	  else
	  {
		  green = 0;
	  }
	  return green;
  }

  int ApplyThresholdedChroma(float3 rgb)
  {
	  float3 ycbcr = RGBToYCbCr(rgb);
	  
	  // Cb
	  bool cr = abs(ycbcr.z - _thresCbCr.x) < (_alphaThres * _thresCbCr.y);
	  // Cr
	  bool cb = abs(ycbcr.y - _thresCbCr.z) < (_alphaThres * _thresCbCr.w);

	  return cb;
  }

  // vertex shader
  v2f vert(appdata_t v) {
	  v2f o;
	  UNITY_SETUP_INSTANCE_ID(v);
	  UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
	  o.pos = UnityObjectToClipPos(v.vertex);
  UNITY_TRANSFER_FOG(o, o.pos);

  if (_flip == 0) v.texcoord.y = 1.0 - v.texcoord.y;
  v.texcoord.x = v.texcoord.x;
  if (unity_StereoEyeIndex == 1) {
	  v.texcoord.x = v.texcoord.x; // +0.5;
  }
  else {
	  v.texcoord.x = v.texcoord.x;
  }

  o.tex0 = TRANSFORM_TEX(v.texcoord, _MainTex);

  return o;
  }

   fixed4 frag(v2f i) : SV_Target{
   fixed4 col = tex2D(_MainTex, i.tex0);
   UNITY_APPLY_FOG(i.fogCoord, col);
   UNITY_OPAQUE_ALPHA(col.a);

   float2 uv = i.tex0;
   float2 xy;
   if (_K1 != -1 && _doRect > 0)
   {
	   xy = RectifyImage(uv);
	   if (unity_StereoEyeIndex == 1) {
		   xy.x = xy.x + 0.5;
	   }

   }
   else xy = uv.xy;


   int isGreen = 0;
   if (_applyGreen)
   {
	   isGreen = ApplyGreenChroma(tex2D(_MainTex, xy).rgb);
   }

   int isSkin = 0;
   if (_applyChroma)
   {
	   isSkin = ApplySkinChroma(tex2D(_MainTex, xy).rgb);
   }

   int isThres = 0;
   if (_applyThreshold)
   {
	   isThres = ApplyThresholdedChroma(tex2D(_MainTex, xy).rgb);
   }

   float4 color = tex2D(_MainTex, xy).bgra;
   float4 colorMask = tex2D(_MaskTex, xy).bgra;


   float alpha = 0;
   if (_applyOffloading)
   {
	   alpha = colorMask.r;
   }
   if (isGreen == 1 || isSkin == 1 || isThres == 1)
   {
	   alpha = 1;
   }

   if (!_applyChroma && !_applyGreen && !_applyOffloading && !_applyThreshold)
   {
	   alpha = 1;
   }
   if (_debug)
   {
	   if (isSkin && _applyChroma && colorMask.r && _applyOffloading) {
		   color.b = 0;
		   color.g = 1;
		   color.r = 1;
	   }
	   else if (colorMask.r && _applyOffloading) {
		   color.b = 0;
		   color.g = 1;
		   color.r = 0;
	   }
	   else if (isSkin && _applyChroma) {
		   color.b = 0;
		   color.g = 0;
		   color.r = 1;
	   }
   }
   col = float4(color.b, color.g, color.r, alpha);

   return col;

  }

  ENDCG

  }
	}

}
