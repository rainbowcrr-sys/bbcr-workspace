using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DemoOptionsMenu : MonoBehaviour
{
	[SerializeField]
	private TMP_Dropdown resolutionsDropdown;

	[SerializeField]
	private Slider[] volumeSlider;

	[SerializeField]
	private Slider mouseSlider;

	[SerializeField]
	private Toggle fullscreenToggle;

	[SerializeField]
	private Toggle subtitlesToggle;

	[SerializeField]
	private GameObject controlMapper;

	[SerializeField]
	private GameObject mapperButton;

	private void Start()
	{
		resolutionsDropdown.options.Clear();
		Resolution[] resolutions = Screen.resolutions;
		for (int i = 0; i < resolutions.Length; i++)
		{
			Resolution resolution = resolutions[i];
			resolutionsDropdown.options.Add(new TMP_Dropdown.OptionData(resolution.ToString()));
		}
		UpdateScreen();
	}

	public void UpdateScreen()
	{
		mouseSlider.value = Singleton<PlayerFileManager>.Instance.mouseCameraSensitivity;
		fullscreenToggle.isOn = Singleton<PlayerFileManager>.Instance.fullscreen;
		subtitlesToggle.isOn = Singleton<PlayerFileManager>.Instance.subtitles;
		for (int i = 0; i < Screen.resolutions.Length; i++)
		{
			if (Screen.resolutions[i].width == Singleton<PlayerFileManager>.Instance.resolutionX && Screen.resolutions[i].height == Singleton<PlayerFileManager>.Instance.resolutionY)
			{
				resolutionsDropdown.value = i;
				break;
			}
		}
		Screen.SetResolution(Singleton<PlayerFileManager>.Instance.resolutionX, Singleton<PlayerFileManager>.Instance.resolutionY, Singleton<PlayerFileManager>.Instance.fullscreen, 0);
		for (int j = 0; j < volumeSlider.Length; j++)
		{
			volumeSlider[j].value = Singleton<PlayerFileManager>.Instance.volume[j];
		}
		if (controlMapper == null)
		{
			mapperButton.SetActive(value: false);
		}
	}

	public void UpdateMouseSensitivity()
	{
		Singleton<PlayerFileManager>.Instance.mouseCameraSensitivity = mouseSlider.value;
	}

	public void UpdateVolume(int sliderId)
	{
		Singleton<PlayerFileManager>.Instance.volume[sliderId] = volumeSlider[sliderId].value;
	}

	public void UpdateFullscreen()
	{
		Singleton<PlayerFileManager>.Instance.fullscreen = fullscreenToggle.isOn;
		Screen.fullScreen = Singleton<PlayerFileManager>.Instance.fullscreen;
	}

	public void UpdateSubtitles()
	{
		Singleton<PlayerFileManager>.Instance.subtitles = subtitlesToggle.isOn;
	}

	public void UpdateResolution()
	{
		Singleton<PlayerFileManager>.Instance.resolutionX = Screen.resolutions[resolutionsDropdown.value].width;
		Singleton<PlayerFileManager>.Instance.resolutionY = Screen.resolutions[resolutionsDropdown.value].height;
		Screen.SetResolution(Singleton<PlayerFileManager>.Instance.resolutionX, Singleton<PlayerFileManager>.Instance.resolutionY, Singleton<PlayerFileManager>.Instance.fullscreen, 0);
	}

	private void OnDisable()
	{
		Save();
	}

	public void Save()
	{
		Singleton<PlayerFileManager>.Instance.Save();
	}

	public void LoadDefaults()
	{
		Singleton<PlayerFileManager>.Instance.SetDefaults();
		UpdateScreen();
	}

	public void Close()
	{
		Singleton<CursorManager>.Instance.LockCursor();
	}
}
