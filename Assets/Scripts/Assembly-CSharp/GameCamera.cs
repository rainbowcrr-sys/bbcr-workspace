using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameCamera : MonoBehaviour
{
	public Camera mapCamPre;

	public Camera camCom;

	public Camera mapCam;

	public Camera canvasCam;

	public Camera overlayCam;

	public Camera billboardCam;

	[SerializeField]
	private RenderTexture authenticTexture;

	[SerializeField]
	private RenderTexture authenticHudTexture;

	[SerializeField]
	private UniversalAdditionalCameraData canvasCamData;

	[SerializeField]
	private UniversalAdditionalCameraData comCamData;

	public Transform[] targets = new Transform[32];

	[SerializeField]
	private Transform listenerTra;

	private Transform targetTra;

	private Matrix4x4 _billboardCullingMatrix;

	public Vector3 offestPos;

	private Vector3 _offsetRot;

	private Vector3 _eulerAngles;

	private Vector3 _lookAtPos;

	private LayerMask initialMainMask;

	private LayerMask initialBillboardMask;

	private LayerMask initialCanvasMask;

	private float timeToNextAuthenticFrame;

	public int camNum;

	public bool controllable;

	public bool matchTargetRotation = true;

	private bool audioReversed;

	private bool authenticMode;

	public List<CameraModifier> cameraModifiers = new List<CameraModifier>();

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		if (targetTra == null)
		{
			UpdateTargets(base.transform, targets.Length - 1);
		}
		initialMainMask = camCom.cullingMask;
		initialBillboardMask = billboardCam.cullingMask;
		initialCanvasMask = canvasCam.cullingMask;
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			camCom.targetTexture = authenticTexture;
			camCom.enabled = false;
			comCamData.cameraStack.Remove(canvasCam);
			canvasCam.targetTexture = authenticHudTexture;
			canvasCamData.renderType = CameraRenderType.Base;
			canvasCam.clearFlags = CameraClearFlags.Color;
			canvasCam.backgroundColor = Color.clear;
			authenticMode = true;
		}
	}

	public void UpdateTargets(Transform trans, int val)
	{
		targets[val] = trans;
		for (int i = 0; i < targets.Length; i++)
		{
			if (targets[i] != null)
			{
				targetTra = targets[i];
				break;
			}
		}
	}

	private void Start()
	{
		_ = Singleton<PlayerFileManager>.Instance.crtFilter;
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
		int num = 0;
		if (controllable & Singleton<InputManager>.Instance.GetDigitalInput("LookBack", onDown: false))
		{
			num = 180;
		}
		if (targetTra == null)
		{
			UpdateTargets(base.transform, targets.Length - 1);
		}
		base.transform.position = targetTra.position + offestPos;
		_offsetRot = Vector3.zero;
		for (int i = 0; i < cameraModifiers.Count; i++)
		{
			_offsetRot += cameraModifiers[i].rotOffset;
		}
		if (matchTargetRotation)
		{
			base.transform.rotation = targetTra.rotation * Quaternion.Euler(0f + _offsetRot.x, (float)num + _offsetRot.y, 0f + _offsetRot.z);
		}
		else
		{
			_lookAtPos.x = targetTra.transform.position.x;
			_lookAtPos.y = base.transform.position.y;
			_lookAtPos.z = targetTra.transform.position.z;
			base.transform.LookAt(_lookAtPos);
		}
		Shader.SetGlobalFloat("_CamRotZ", camCom.transform.rotation.eulerAngles.z);
		billboardCam.ResetCullingMatrix();
		billboardCam.fieldOfView = 120f;
		_billboardCullingMatrix = billboardCam.cullingMatrix;
		billboardCam.fieldOfView = 60f;
		billboardCam.cullingMatrix = _billboardCullingMatrix;
		if (authenticMode)
		{
			timeToNextAuthenticFrame -= Time.unscaledDeltaTime;
			if (timeToNextAuthenticFrame <= 0f)
			{
				timeToNextAuthenticFrame = 1f / 15f;
				camCom.Render();
			}
		}
	}

	public void StopRendering(bool val)
	{
		if (val)
		{
			camCom.cullingMask = 0;
			billboardCam.cullingMask = 0;
			canvasCam.cullingMask = 0;
		}
		else
		{
			camCom.cullingMask = initialMainMask;
			billboardCam.cullingMask = initialBillboardMask;
			canvasCam.cullingMask = initialCanvasMask;
		}
	}

	public void ReverseAudio()
	{
		audioReversed = !audioReversed;
		if (!audioReversed)
		{
			listenerTra.transform.localEulerAngles = Vector3.zero;
		}
		else
		{
			listenerTra.transform.localEulerAngles = Vector3.forward * 180f;
		}
	}
}
