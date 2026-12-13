using UnityEngine;

public class VertCam : MonoBehaviour
{
	[SerializeField]
	private GameCamera gameCam;

	private Matrix4x4 mat;

	private Matrix4x4 ogMat;

	public AnalogInputData cameraInputData;

	private Vector2 _analogOut;

	private Vector2 _deltaOut;

	[SerializeField]
	private float sensitivity = 0.01f;

	[SerializeField]
	private float limit = 0.8f;

	public bool movementEnabled;

	private void Awake()
	{
		ogMat = gameCam.camCom.projectionMatrix;
		mat = ogMat;
	}

	private void Update()
	{
		if (movementEnabled)
		{
			float num = 0f;
			Singleton<InputManager>.Instance.GetAnalogInput(cameraInputData, out _analogOut, out _deltaOut);
			num = _analogOut.y * Time.deltaTime * Singleton<PlayerFileManager>.Instance.controllerCameraSensitivity + _deltaOut.y * Singleton<PlayerFileManager>.Instance.mouseCameraSensitivity;
			mat[1, 2] = Mathf.Clamp(mat[1, 2] + num * sensitivity * Time.timeScale, 0f - limit, limit);
			gameCam.camCom.projectionMatrix = mat;
			gameCam.overlayCam.projectionMatrix = mat;
		}
		else
		{
			gameCam.camCom.projectionMatrix = ogMat;
			gameCam.overlayCam.projectionMatrix = mat;
		}
	}
}
