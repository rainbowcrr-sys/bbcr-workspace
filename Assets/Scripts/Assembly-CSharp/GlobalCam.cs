using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class GlobalCam : Singleton<GlobalCam>
{
	[SerializeField]
	private Camera cam;

	[SerializeField]
	private Camera renderTexCam;

	[SerializeField]
	private RenderTexture globalCamTexture;

	private RenderTexture currentRenderTexture;

	[SerializeField]
	private RawImage globalCamImage;

	[SerializeField]
	private RawImage transImage;

	[SerializeField]
	private UniversalAdditionalCameraData cameraData;

	[SerializeField]
	private AudioListener listener;

	private IEnumerator transitioner;

	private Texture2D transTexture;

	private Texture2D toCopyTexture;

	private Texture2D transBase;

	private Color[] transparentArray = new Color[0];

	private Rect readPixelsRect;

	private Vector2 _size;

	private IntVector2[] ditherOffset = new IntVector2[16]
	{
		new IntVector2(1, 1),
		new IntVector2(3, 3),
		new IntVector2(1, 3),
		new IntVector2(3, 1),
		new IntVector2(2, 0),
		new IntVector2(0, 2),
		new IntVector2(2, 2),
		new IntVector2(0, 0),
		new IntVector2(1, 2),
		new IntVector2(0, 3),
		new IntVector2(3, 2),
		new IntVector2(1, 0),
		new IntVector2(2, 3),
		new IntVector2(0, 1),
		new IntVector2(2, 1),
		new IntVector2(0, 3)
	};

	private bool transitionActive;

	public Camera Cam => cam;

	public Camera RenderTexCam => renderTexCam;

	public bool TransitionActive => transitionActive;

	public void SetListener(bool val)
	{
		listener.enabled = val;
	}

	public void ChangeType(CameraRenderType type)
	{
		cameraData.renderType = type;
		listener.enabled = type == CameraRenderType.Base;
	}

	public void UpdateResolution(int resX, int resY)
	{
		if (currentRenderTexture == null)
		{
			currentRenderTexture = globalCamTexture;
		}
		currentRenderTexture = new RenderTexture(currentRenderTexture);
		if ((float)resX / (float)resY >= 1.3333f)
		{
			resX = Mathf.RoundToInt((float)resX / (float)resY * 360f);
			resY = 360;
			currentRenderTexture.width = resX;
			currentRenderTexture.height = resY;
		}
		else
		{
			resY = Mathf.RoundToInt((float)resY / (float)resX * 480f);
			resX = 480;
			currentRenderTexture.width = resX;
			currentRenderTexture.height = resY;
		}
		cam.targetTexture = currentRenderTexture;
		globalCamImage.texture = currentRenderTexture;
		transTexture = new Texture2D(currentRenderTexture.width, currentRenderTexture.height, TextureFormat.ARGB32, mipChain: false);
		toCopyTexture = new Texture2D(currentRenderTexture.width, currentRenderTexture.height, TextureFormat.ARGB32, mipChain: false);
		transBase = new Texture2D(currentRenderTexture.width, currentRenderTexture.height, TextureFormat.ARGB32, mipChain: false);
		readPixelsRect = new Rect(0f, 0f, currentRenderTexture.width, currentRenderTexture.height);
		for (int i = 0; i < transBase.width; i++)
		{
			for (int j = 0; j < transBase.height; j++)
			{
				transBase.SetPixel(i, j, Color.clear);
			}
		}
		transBase.Apply();
		_size.x = resX;
		_size.y = resY;
		globalCamImage.rectTransform.sizeDelta = _size;
		transImage.rectTransform.sizeDelta = _size;
		if (transparentArray.Length != currentRenderTexture.width * currentRenderTexture.height)
		{
			transparentArray = new Color[currentRenderTexture.height * currentRenderTexture.width];
			for (int k = 0; k < transparentArray.Length; k++)
			{
				transparentArray[k] = Color.clear;
			}
		}
	}

	public void Transition(UiTransition type, float duration)
	{
		if (CursorController.Instance != null)
		{
			CursorController.Instance.Hide(hide: true);
		}
		cam.Render();
		RenderTexture.active = currentRenderTexture;
		transTexture.ReadPixels(readPixelsRect, 0, 0);
		transTexture.Apply();
		transImage.texture = transTexture;
		transImage.gameObject.SetActive(value: true);
		transImage.color = Color.white;
		if (transitionActive)
		{
			StopCoroutine(transitioner);
		}
		switch (type)
		{
		case UiTransition.SwipeLeft:
			transitioner = SwipeLeft(duration);
			break;
		case UiTransition.SwipeRight:
			transitioner = SwipeRight(duration);
			break;
		case UiTransition.Dither:
			transitioner = Dither(duration, toCopyTexture, updateToCopy: true);
			break;
		}
		transitionActive = true;
		StartCoroutine(transitioner);
	}

	public void FadeIn(UiTransition type, float duration)
	{
		if (CursorController.Instance != null)
		{
			CursorController.Instance.Hide(hide: true);
		}
		cam.Render();
		RenderTexture.active = currentRenderTexture;
		toCopyTexture.ReadPixels(readPixelsRect, 0, 0);
		toCopyTexture.Apply();
		Graphics.CopyTexture(transBase, transTexture);
		transTexture.Apply();
		transImage.texture = transTexture;
		transImage.gameObject.SetActive(value: true);
		globalCamImage.gameObject.SetActive(value: false);
		transImage.color = Color.white;
		if (transitionActive)
		{
			StopCoroutine(transitioner);
		}
		switch (type)
		{
		case UiTransition.SwipeLeft:
			transitioner = SwipeLeft(duration);
			break;
		case UiTransition.SwipeRight:
			transitioner = SwipeRight(duration);
			break;
		case UiTransition.Dither:
			transitioner = Dither(duration, toCopyTexture, updateToCopy: false);
			break;
		}
		transitionActive = true;
		StartCoroutine(transitioner);
	}

	private void EndTransition()
	{
		transitionActive = false;
		transImage.gameObject.SetActive(value: false);
		globalCamImage.gameObject.SetActive(value: true);
		cam.enabled = true;
		if (CursorController.Instance != null)
		{
			CursorController.Instance.Hide(hide: false);
		}
	}

	private IEnumerator SwipeLeft(float totalTime)
	{
		float time = totalTime;
		int clearedColumns = 0;
		yield return null;
		cam.enabled = false;
		while (time > 0f)
		{
			for (int i = transTexture.width - 1 - Mathf.RoundToInt((float)transTexture.width * (1f - time / totalTime)); i < transTexture.width - clearedColumns; i++)
			{
				for (int j = 0; j < transTexture.height; j++)
				{
					transTexture.SetPixel(i, j, Color.clear);
				}
			}
			transTexture.Apply();
			clearedColumns = Mathf.RoundToInt((float)transTexture.width * (1f - time / totalTime));
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		EndTransition();
	}

	private IEnumerator SwipeRight(float totalTime)
	{
		float time = totalTime;
		int clearedColumns = 0;
		yield return null;
		cam.enabled = false;
		while (time > 0f)
		{
			for (int i = clearedColumns; i < Mathf.RoundToInt((float)transTexture.width * (1f - time / totalTime)); i++)
			{
				for (int j = 0; j < transTexture.height; j++)
				{
					transTexture.SetPixel(i, j, Color.clear);
				}
			}
			transTexture.Apply();
			clearedColumns = Mathf.RoundToInt((float)transTexture.width * (1f - time / totalTime));
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		EndTransition();
	}

	private IEnumerator Dither(float timeBetweenAdvance, Texture2D sourceTexture, bool updateToCopy)
	{
		float timeToNext = timeBetweenAdvance;
		int totalFrames = 0;
		yield return null;
		if (updateToCopy)
		{
			RenderTexture.active = currentRenderTexture;
			toCopyTexture.ReadPixels(readPixelsRect, 0, 0);
			toCopyTexture.Apply();
		}
		cam.enabled = false;
		while (totalFrames < 16)
		{
			if (timeToNext <= 0f)
			{
				for (int i = ditherOffset[totalFrames].x; i < transTexture.width; i += 4)
				{
					for (int j = ditherOffset[totalFrames].z; j < transTexture.height; j += 4)
					{
						transTexture.SetPixel(i, j, sourceTexture.GetPixel(i, j));
					}
				}
				transTexture.Apply();
				totalFrames++;
				timeToNext = timeBetweenAdvance;
			}
			else
			{
				timeToNext -= Time.unscaledDeltaTime;
			}
			yield return null;
		}
		EndTransition();
	}
}
