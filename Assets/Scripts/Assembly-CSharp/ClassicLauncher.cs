using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ClassicLauncher : MonoBehaviour
{
	private delegate void WaitFunction();

	private IntVector2 startResolution;

	private bool fullscreen;

	private bool steamActive;

	[SerializeField]
	private GameObject screen;

	[SerializeField]
	private GameObject cover;

	[SerializeField]
	private CanvasScaler canvasScaler;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private AudioManager musicMan;

	[SerializeField]
	private SoundObject audIntro;

	[SerializeField]
	private SoundObject audSlap;

	[SerializeField]
	private SoundObject audConfirm;

	private WaitFunction waitFunction;

	private float controlTime;

	private float altTime;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Return) || Singleton<InputManager>.Instance.GetDigitalInput("Pause", onDown: true))
		{
			audMan.PlaySingle(audSlap);
			Play();
		}
		if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
		{
			controlTime += Time.unscaledDeltaTime;
			if (controlTime >= 5f)
			{
				Singleton<PlayerFileManager>.Instance.SetDefaultControls();
				Debug.Log("Control held for five seconds on launcher. Resetting controls.");
				audMan.PlaySingle(audConfirm);
				controlTime = -99999f;
			}
		}
		else
		{
			controlTime = Mathf.Min(controlTime, 0f);
		}
		if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
		{
			altTime += Time.unscaledDeltaTime;
			if (altTime >= 5f)
			{
				Singleton<PlayerFileManager>.Instance.SetDefaults();
				Singleton<PlayerFileManager>.Instance.UpdateResolution();
				if (Singleton<PlayerFileManager>.Instance.vsync)
				{
					QualitySettings.vSyncCount = 1;
				}
				else
				{
					QualitySettings.vSyncCount = 0;
				}
				Singleton<PlayerFileManager>.Instance.Save();
				Debug.Log("Alt held for five seconds on launcher. Resetting settings.");
				audMan.PlaySingle(audConfirm);
				altTime = -99999f;
			}
		}
		else
		{
			altTime = Mathf.Min(altTime, 0f);
		}
		UpdateScreen();
	}

	private void Start()
	{
		if (!Singleton<PlayerFileManager>.Instance.skipLauncher)
		{
			musicMan.PlaySingle(audIntro);
			UpdateScreen();
			Debug.Log("screen size y = " + Screen.height);
			cover.SetActive(value: false);
		}
		else
		{
			SceneManager.LoadScene("Logo");
		}
	}

	private void UpdateScreen()
	{
		canvasScaler.scaleFactor = Mathf.Min((float)Screen.height / 380f, (float)Singleton<PlayerFileManager>.Instance.resolutionY / 380f);
		if (canvasScaler.scaleFactor > 1f)
		{
			canvasScaler.scaleFactor = Mathf.FloorToInt(canvasScaler.scaleFactor);
		}
	}

	public void Play()
	{
		waitFunction = ReallyPlay;
		StopAllCoroutines();
		StartCoroutine(Wait());
	}

	private void ReallyPlay()
	{
		screen.SetActive(value: false);
		SceneManager.LoadScene("Logo");
	}

	public void Exit()
	{
		waitFunction = ReallyExit;
		StopAllCoroutines();
		StartCoroutine(Wait());
	}

	private void ReallyExit()
	{
		Application.Quit();
	}

	private IEnumerator Wait()
	{
		yield return null;
		while (audMan.IsPlaying)
		{
			yield return null;
		}
		waitFunction();
	}
}
