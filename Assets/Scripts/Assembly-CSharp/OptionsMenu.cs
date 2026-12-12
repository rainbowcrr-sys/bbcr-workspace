using System.Collections;
using System.Collections.Generic;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionsMenu : MonoBehaviour
{
	[SerializeField]
	private AdjustmentBars[] soundAdj = new AdjustmentBars[0];

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audEffectTest;

	[SerializeField]
	private SoundObject audVoiceTest;

	[SerializeField]
	private SoundObject audDelete;

	[SerializeField]
	private string musicTest = "titleFixed";

	[SerializeField]
	private AdjustmentBars[] sensitivityAdj = new AdjustmentBars[0];

	[SerializeField]
	private GameObject[] categories = new GameObject[0];

	[SerializeField]
	private GameObject[] sensitivityCategories = new GameObject[0];

	[SerializeField]
	private GameObject[] controlCategories = new GameObject[0];

	[SerializeField]
	private GameObject[] inGameDisabledCovers = new GameObject[0];

	[SerializeField]
	private GameObject steamMapperButton;

	[SerializeField]
	private GameObject rewiredMapperButton;

	[SerializeField]
	private GameObject deleteScreen;

	[SerializeField]
	private GameObject deleteCover;

	[SerializeField]
	private GameObject deleteName;

	[SerializeField]
	private GameObject confirmScreen;

	[SerializeField]
	private GameObject continueScreen;

	[SerializeField]
	private GameObject dataMain;

	[SerializeField]
	private MenuToggle subtitlesToggle;

	[SerializeField]
	private MenuToggle fullScreenToggle;

	[SerializeField]
	private MenuToggle vsyncToggle;

	[SerializeField]
	private MenuToggle pixelFilterToggle;

	[SerializeField]
	private MenuToggle flashToggle;

	[SerializeField]
	private MenuToggle rumbleToggle;

	[SerializeField]
	private MenuToggle launcherToggle;

	[SerializeField]
	private TMP_Text[] nameTmp = new TMP_Text[0];

	[SerializeField]
	private TMP_Text resolutionTMP;

	[SerializeField]
	private TMP_Text confirmTmp;

	[SerializeField]
	private TMP_Text continueTmp;

	private List<Resolution> availableResolutions = new List<Resolution>();

	private ConfirmAction currentConfirmAction;

	private float midiStopperTime;

	private int currentCategory;

	private int currentResolution;

	private int currentSensitivityCategory;

	private int currentControlCategory;

	private bool midiStopperRunning;

	private bool saveDisabled;

	private void Awake()
	{
		availableResolutions.Clear();
		Resolution item = default;
		Resolution item2 = default;
		Resolution item3 = default;
		item.width = 480;
		item.height = 360;
		item2.width = Singleton<PlayerFileManager>.Instance.resolutionX;
		item2.height = Singleton<PlayerFileManager>.Instance.resolutionY;
		item3.width = Screen.width;
		item3.height = Screen.height;
		availableResolutions.Add(item);
		bool flag = true;
		bool flag2 = true;
		Resolution[] resolutions = Screen.resolutions;
		for (int i = 0; i < resolutions.Length; i++)
		{
			Resolution item4 = resolutions[i];
			bool flag3 = false;
			foreach (Resolution availableResolution in availableResolutions)
			{
				if (availableResolution.width == item4.width && availableResolution.height == item4.height)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				availableResolutions.Add(item4);
			}
			if (item4.width == Singleton<PlayerFileManager>.Instance.resolutionX && item4.height == Singleton<PlayerFileManager>.Instance.resolutionY)
			{
				flag = false;
			}
			if (item4.width == item3.width && item4.height == item3.height)
			{
				flag2 = false;
			}
		}
		if (flag)
		{
			availableResolutions.Add(item2);
		}
		if (flag2)
		{
			availableResolutions.Add(item3);
		}
		for (int j = 0; j < availableResolutions.Count; j++)
		{
			if (Singleton<PlayerFileManager>.Instance.resolutionX == availableResolutions[j].width && Singleton<PlayerFileManager>.Instance.resolutionY == availableResolutions[j].height)
			{
				currentResolution = j;
				break;
			}
		}
		ChangeResolution(0);
		UpdateNameText();
		for (int k = 0; k < soundAdj.Length; k++)
		{
			soundAdj[k].SetVal(Singleton<PlayerFileManager>.Instance.volume[k]);
		}
		sensitivityAdj[0].SetVal(Singleton<PlayerFileManager>.Instance.mouseCameraSensitivity);
		sensitivityAdj[1].SetVal(Singleton<PlayerFileManager>.Instance.mouseCursorSensitivity);
		sensitivityAdj[2].SetVal(Singleton<PlayerFileManager>.Instance.controllerCameraSensitivity);
		sensitivityAdj[3].SetVal(Singleton<PlayerFileManager>.Instance.controllerCursorSensitivity);
		subtitlesToggle.Set(Singleton<PlayerFileManager>.Instance.subtitles);
		fullScreenToggle.Set(Singleton<PlayerFileManager>.Instance.fullscreen);
		vsyncToggle.Set(Singleton<PlayerFileManager>.Instance.vsync);
		pixelFilterToggle.Set(Singleton<PlayerFileManager>.Instance.pixelFilter);
		flashToggle.Set(Singleton<PlayerFileManager>.Instance.reduceFlashing);
		rumbleToggle.Set(Singleton<PlayerFileManager>.Instance.rumble);
		launcherToggle.Set(Singleton<PlayerFileManager>.Instance.skipLauncher);
		if (Singleton<CoreGameManager>.Instance != null)
		{
			GameObject[] array = inGameDisabledCovers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
		}
		if (SteamManager.Initialized && Singleton<InputManager>.Instance.SteamInputActive)
		{
			steamMapperButton.SetActive(value: true);
		}
	}

	private void Update()
	{
		if (Singleton<InputManager>.Instance.RewiredControllerAvailable)
		{
			rewiredMapperButton.SetActive(value: true);
		}
		else
		{
			rewiredMapperButton.SetActive(value: false);
		}
	}

	private void OnDisable()
	{
		Close();
	}

	public void Close()
	{
		if (!saveDisabled)
		{
			Singleton<PlayerFileManager>.Instance.Save();
		}
		if (Singleton<MusicManager>.Instance.MidiPlaying)
		{
			PauseMidi();
		}
		dataMain.SetActive(value: true);
		confirmScreen.SetActive(value: false);
		continueScreen.SetActive(value: false);
	}

	public void ChangeCategory(int direction)
	{
		categories[currentCategory].SetActive(value: false);
		currentCategory += direction;
		if (currentCategory >= categories.Length)
		{
			currentCategory = 0;
		}
		else if (currentCategory < 0)
		{
			currentCategory = categories.Length - 1;
		}
		categories[currentCategory].SetActive(value: true);
	}

	public void VolumeChanged(int category)
	{
		Singleton<PlayerFileManager>.Instance.volume[category] = soundAdj[category].FloatVal;
		Singleton<PlayerFileManager>.Instance.UpdateVolume();
		audMan.FlushQueue(endCurrent: true);
		switch (category)
		{
		case 0:
			audMan.QueueAudio(audVoiceTest);
			break;
		case 1:
			audMan.QueueAudio(audEffectTest);
			break;
		case 2:
			if (!Singleton<MusicManager>.Instance.MidiPlaying)
			{
				Singleton<MusicManager>.Instance.PlayMidi(musicTest, loop: false);
				break;
			}
			Singleton<MusicManager>.Instance.PauseMidi(pause: false);
			midiStopperTime = 5f;
			if (!midiStopperRunning)
			{
				StartCoroutine(MidiPauser());
			}
			break;
		}
	}

	private IEnumerator MidiPauser()
	{
		midiStopperRunning = true;
		while (midiStopperTime > 0f)
		{
			midiStopperTime -= Time.unscaledDeltaTime;
			yield return null;
		}
		PauseMidi();
	}

	private void PauseMidi()
	{
		Singleton<MusicManager>.Instance.PauseMidi(pause: true);
		StopAllCoroutines();
		midiStopperTime = 0f;
		midiStopperRunning = false;
	}

	public void FlashingChanged()
	{
		Singleton<PlayerFileManager>.Instance.reduceFlashing = flashToggle.Value;
	}

	public void SubtitlesChanged()
	{
		Singleton<PlayerFileManager>.Instance.subtitles = subtitlesToggle.Value;
	}

	public void RumbleChanged()
	{
		Singleton<PlayerFileManager>.Instance.rumble = rumbleToggle.Value;
	}

	public void LauncherChanged()
	{
		Singleton<PlayerFileManager>.Instance.skipLauncher = launcherToggle.Value;
	}

	public void ChangeResolution(int direction)
	{
		currentResolution += direction;
		if (currentResolution >= availableResolutions.Count)
		{
			currentResolution = 0;
		}
		else if (currentResolution < 0)
		{
			currentResolution = availableResolutions.Count - 1;
		}
		resolutionTMP.text = availableResolutions[currentResolution].width + "x" + availableResolutions[currentResolution].height;
	}

	public void ApplyGraphics()
	{
		Singleton<PlayerFileManager>.Instance.resolutionX = availableResolutions[currentResolution].width;
		Singleton<PlayerFileManager>.Instance.resolutionY = availableResolutions[currentResolution].height;
		Singleton<PlayerFileManager>.Instance.fullscreen = fullScreenToggle.Value;
		Singleton<PlayerFileManager>.Instance.vsync = vsyncToggle.Value;
		Singleton<PlayerFileManager>.Instance.pixelFilter = pixelFilterToggle.Value;
		Singleton<PlayerFileManager>.Instance.UpdateResolution();
		if (Singleton<PlayerFileManager>.Instance.vsync)
		{
			QualitySettings.vSyncCount = 1;
		}
		else
		{
			QualitySettings.vSyncCount = 0;
		}
	}

	private void UpdateNameText()
	{
		TMP_Text[] array = nameTmp;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = Singleton<PlayerFileManager>.Instance.fileName;
		}
	}

	public void SensitivityChanged(int type)
	{
		float floatVal = sensitivityAdj[type].FloatVal;
		switch (type)
		{
		case 0:
			Singleton<PlayerFileManager>.Instance.mouseCameraSensitivity = floatVal;
			break;
		case 1:
			Singleton<PlayerFileManager>.Instance.mouseCursorSensitivity = floatVal;
			break;
		case 2:
			Singleton<PlayerFileManager>.Instance.controllerCameraSensitivity = floatVal;
			break;
		case 3:
			Singleton<PlayerFileManager>.Instance.controllerCursorSensitivity = floatVal;
			break;
		}
	}

	public void ChangeSensitivityCategory()
	{
		sensitivityCategories[currentSensitivityCategory].gameObject.SetActive(value: false);
		currentSensitivityCategory = 1 - currentSensitivityCategory;
		sensitivityCategories[currentSensitivityCategory].gameObject.SetActive(value: true);
	}

	public void ChangeControlCategory(int direction)
	{
		controlCategories[currentControlCategory].SetActive(value: false);
		currentControlCategory += direction;
		if (currentControlCategory >= controlCategories.Length)
		{
			currentControlCategory = 0;
		}
		else if (currentControlCategory < 0)
		{
			currentControlCategory = controlCategories.Length - 1;
		}
		controlCategories[currentControlCategory].SetActive(value: true);
	}

	public void OpenRewiredMapper(bool opening)
	{
		Singleton<InputManager>.Instance.FreezeInput(opening);
		if (!opening)
		{
			Singleton<InputManager>.Instance.CheckMouseMap();
		}
	}

	public void OpenSteamMapper()
	{
		SteamInput.ShowBindingPanel(Singleton<InputManager>.Instance.LastUsedInputHandle);
	}

	public void OptionConfirmed()
	{
		switch (currentConfirmAction)
		{
		case ConfirmAction.Null:
			break;
		case ConfirmAction.DeleteFile:
			DeleteFile();
			break;
		case ConfirmAction.ResetEndless:
			ResetEndless();
			break;
		case ConfirmAction.ResetTrip:
		case ConfirmAction.ChangeName:
			break;
		}
	}

	public void SetConfirmAction(int actionId)
	{
		currentConfirmAction = (ConfirmAction)actionId;
		switch (currentConfirmAction)
		{
		case ConfirmAction.Null:
			confirmTmp.text = "How did we get here?";
			break;
		case ConfirmAction.ChangeName:
			confirmTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Opt_ConfirmNameChange");
			deleteName.SetActive(value: false);
			break;
		case ConfirmAction.DeleteFile:
			confirmTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Opt_ConfirmDelete");
			deleteName.SetActive(value: false);
			break;
		case ConfirmAction.ResetEndless:
			confirmTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Opt_ConfirmEndlessReset");
			deleteName.SetActive(value: false);
			break;
		case ConfirmAction.ResetTrip:
			confirmTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Opt_ConfirmTripReset");
			deleteName.SetActive(value: false);
			break;
		}
	}

	private void ResetEndless()
	{
		Singleton<HighScoreManager>.Instance.SetDefaultsEndless();
		Singleton<HighScoreManager>.Instance.Save();
		continueScreen.SetActive(value: true);
		continueTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Opt_EndlessReset");
	}

	private void DeleteFile()
	{
		Singleton<PlayerFileManager>.Instance.ResetSaveData();
		Singleton<PlayerFileManager>.Instance.SetDefaults();
		Singleton<AchievementManager>.Instance.Reset();
		deleteScreen.SetActive(value: true);
		Singleton<InputManager>.Instance.FreezeInput(freeze: true);
		StartCoroutine(DeleteAnimation());
	}

	private IEnumerator DeleteAnimation()
	{
		float time = 1f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		audMan.PlaySingle(audDelete);
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.25f);
		deleteCover.SetActive(value: true);
		while (Singleton<GlobalCam>.Instance.TransitionActive)
		{
			yield return null;
		}
		time = 1f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		Singleton<InputManager>.Instance.FreezeInput(freeze: false);
		SceneManager.LoadScene("MainMenu");
	}
}
