using UnityEngine;
using UnityEngine.Rendering;

public class MirrorMode : MonoBehaviour
{
	private Camera[] cameraToMirror = new Camera[2];

	private bool active;

	public void Initialize()
	{
		active = true;
		cameraToMirror[0] = Singleton<CoreGameManager>.Instance.GetCamera(0).camCom;
		cameraToMirror[1] = Singleton<CoreGameManager>.Instance.GetCamera(0).billboardCam;
		Camera[] array = cameraToMirror;
		foreach (Camera obj in array)
		{
			Matrix4x4 projectionMatrix = obj.projectionMatrix;
			projectionMatrix *= Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
			obj.projectionMatrix = projectionMatrix;
		}
		RenderPipelineManager.beginCameraRendering += ReverseCulling;
		RenderPipelineManager.endCameraRendering += ReturnCulling;
		Singleton<SubtitleManager>.Instance.Reverse();
		Singleton<CoreGameManager>.Instance.GetCamera(0).ReverseAudio();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).Reverse();
	}

	private void OnDisable()
	{
		if (!active)
		{
			return;
		}
		active = false;
		RenderPipelineManager.beginCameraRendering -= ReverseCulling;
		RenderPipelineManager.endCameraRendering -= ReturnCulling;
		Singleton<SubtitleManager>.Instance.Reverse();
		Camera[] array = cameraToMirror;
		foreach (Camera camera in array)
		{
			if (camera != null)
			{
				camera.ResetProjectionMatrix();
			}
		}
	}

	public void ReverseCulling(ScriptableRenderContext context, Camera camera)
	{
		if (camera == cameraToMirror[0] || camera == cameraToMirror[1])
		{
			GL.invertCulling = true;
		}
	}

	public void ReturnCulling(ScriptableRenderContext context, Camera camera)
	{
		if (camera == cameraToMirror[0] || camera == cameraToMirror[1])
		{
			GL.invertCulling = false;
		}
	}
}
