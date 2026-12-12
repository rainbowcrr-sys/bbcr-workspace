using System;
using System.Collections.Generic;
using System.IO;
using UnityCipher;
using UnityEngine;
using UnityEngine.Audio;

public class PlayerFileManager : Singleton<PlayerFileManager>
{
	public const int saveVersion = 0;

	public bool loadOnAwake;

	public bool crtFilter;

	public string fileName;

	public Language currentLanguage;

	public Language subLanguage;

	public Language textureLanguage;

	public Language speechLanguage;

	public float mouseCameraSensitivity;

	public float mouseCursorSensitivity;

	public float controllerCameraSensitivity;

	public float controllerCursorSensitivity;

	public float[] volume = new float[3];

	public AudioMixerGroup[] mixer = new AudioMixerGroup[3];

	public int resolutionX;

	public int resolutionY;

	public int gamesSinceError;

	public int errorCount;

	public bool rumble;

	public bool analogMovement;

	public bool antiAnnoyance;

	public bool skipLauncher;

	public bool subtitles;

	public bool fullscreen;

	public bool vsync;

	public bool pixelFilter;

	public bool reduceFlashing;

	public bool authenticMode;

	public bool chaosMode;

	public bool debugMode;

	public bool revealUnlock;

	public string unlockString = "NULL";

	public List<ControllerData> controllers;

	public bool classicWon;

	public bool partyWon;

	public bool demoWon;

	public bool glitchWon;

	public bool bossSeen;

	public bool[] flags = new bool[6];

	public bool CheatsActive
	{
		get
		{
			if (Singleton<CoreGameManager>.Instance != null)
			{
				if (!chaosMode && !debugMode)
				{
					return Singleton<CoreGameManager>.Instance.freeRun;
				}
				return true;
			}
			if (!chaosMode)
			{
				return debugMode;
			}
			return true;
		}
	}

	public void Start()
	{
		SetDefaults();
		Application.targetFrameRate = -1;
		QualitySettings.vSyncCount = 1;
		if (PlayerPrefs.GetString("lastFile") != "" && File.Exists(Application.persistentDataPath + "/PlayerFile_" + PlayerPrefs.GetString("lastFile") + ".sav"))
		{
			fileName = PlayerPrefs.GetString("lastFile");
		}
		else
		{
			fileName = "!UnassignedFile";
		}
		if (PlayerPrefs.GetInt("ControlMapVersion") < 2)
		{
			SetDefaultControls();
		}
		PlayerPrefs.SetInt("ControlMapVersion", 2);
		if (loadOnAwake)
		{
			Load();
			Save();
		}
	}

	public bool Load()
	{
		Singleton<HighScoreManager>.Instance.Load();
		string path = Application.persistentDataPath + "/PlayerFile_" + fileName + ".sav";
		if (File.Exists(path))
		{
			bool flag = true;
			bool flag2 = true;
			PlayerPrefs.SetString("lastFile", fileName);
			PlayerFileData playerFileData;
			try
			{
				playerFileData = JsonUtility.FromJson<PlayerFileData>(RijndaelEncryption.Decrypt(File.ReadAllText(path), fileName));
			}
			catch
			{
				playerFileData = new PlayerFileData();
				flag = false;
			}
			if (!flag)
			{
				SetDefaults();
				ResetSaveData();
				UpdateResolution();
				Debug.Log("Loading save data for file " + fileName + " unsuccessful!");
				return false;
			}
			Debug.Log("Save data for file " + fileName + " loaded successfully!");
			Debug.Log("Save file version = " + playerFileData.saveVersion);
			gamesSinceError = playerFileData.gamesSinceError;
			errorCount = playerFileData.errorCount;
			classicWon = playerFileData.classicWon;
			partyWon = playerFileData.partyWon;
			demoWon = playerFileData.demoWon;
			glitchWon = playerFileData.glitchWon;
			bossSeen = playerFileData.bossSeen;
			flags = playerFileData.flags;
			reduceFlashing = playerFileData.reduceFlashing;
			Singleton<AchievementManager>.Instance.Load(playerFileData.achievementData);
			Singleton<HighScoreManager>.Instance.CheckForAchievements();
			NullCheck();
			path = Application.persistentDataPath + "/PlayerConfig_" + fileName + ".cfg";
			FileConfigData fileConfigData;
			try
			{
				fileConfigData = JsonUtility.FromJson<FileConfigData>(File.ReadAllText(path));
			}
			catch
			{
				fileConfigData = new FileConfigData();
				flag2 = false;
				Debug.Log("Loading config data for file " + fileName + " unsuccessful!");
			}
			if (flag2)
			{
				Debug.Log("Config for file " + fileName + " loaded successfully!");
				currentLanguage = fileConfigData.language;
				mouseCameraSensitivity = fileConfigData.mouseCameraSensitivity;
				mouseCursorSensitivity = fileConfigData.mouseCursorSensitivity;
				controllerCameraSensitivity = fileConfigData.controllerCameraSensitivity;
				controllerCursorSensitivity = fileConfigData.controllerCursorSensitivity;
				volume[0] = fileConfigData.volume[0];
				volume[1] = fileConfigData.volume[1];
				volume[2] = fileConfigData.volume[2];
				resolutionX = fileConfigData.resolutionX;
				resolutionY = fileConfigData.resolutionY;
				if (resolutionX == 0)
				{
					resolutionX = Screen.currentResolution.width;
					resolutionY = Screen.currentResolution.height;
				}
				rumble = fileConfigData.rumble;
				analogMovement = fileConfigData.analogMovement;
				antiAnnoyance = fileConfigData.antiAnnoyance;
				skipLauncher = fileConfigData.skipLauncher;
				subtitles = fileConfigData.subtitles;
				crtFilter = fileConfigData.crtFilter;
				fullscreen = fileConfigData.fullscreen;
				vsync = fileConfigData.vsync;
				pixelFilter = fileConfigData.pixelFilter;
				controllers = fileConfigData.controllers;
			}
			else
			{
				Save();
				Debug.Log("No config file for " + fileName + " found. A new one will be created on save. Settings will be reset to default.");
			}
			UpdateResolution();
			if (vsync)
			{
				QualitySettings.vSyncCount = 1;
			}
			else
			{
				QualitySettings.vSyncCount = 0;
			}
			UpdateVolume();
			return true;
		}
		Debug.Log("Save data for " + fileName + " does not exist. Setting defaults.");
		ResetSaveData();
		SetDefaults();
		UpdateResolution();
		Save();
		return false;
	}

	public void ResetSaveData()
	{
		classicWon = false;
		partyWon = false;
		demoWon = false;
		glitchWon = false;
		bossSeen = false;
		flags[0] = false;
		flags[1] = false;
		flags[2] = false;
		flags[3] = false;
		reduceFlashing = false;
		Singleton<AchievementManager>.Instance.Reset();
	}

	public void SetDefaults()
	{
		subLanguage = Language.English;
		textureLanguage = Language.English;
		speechLanguage = Language.English;
		mouseCameraSensitivity = 0.29f;
		mouseCursorSensitivity = 1f;
		controllerCameraSensitivity = 400f;
		controllerCursorSensitivity = 400f;
		volume[0] = 1f;
		volume[1] = 1f;
		volume[2] = 0.8f;
		UpdateVolume();
		rumble = true;
		analogMovement = true;
		antiAnnoyance = false;
		skipLauncher = false;
		subtitles = false;
		crtFilter = false;
		pixelFilter = true;
		resolutionX = Screen.currentResolution.width;
		resolutionY = Screen.currentResolution.height;
		fullscreen = true;
		vsync = true;
		reduceFlashing = false;
	}

	public void Save()
	{
		Save(0);
	}

	public void Save(int version)
	{
		NullCheck();
		string path = Application.persistentDataPath + "/PlayerFile_" + fileName + ".sav";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		PlayerFileData playerFileData = new PlayerFileData();
		playerFileData.saveVersion = version;
		playerFileData.gamesSinceError = gamesSinceError;
		playerFileData.errorCount = errorCount;
		playerFileData.classicWon = classicWon;
		playerFileData.partyWon = partyWon;
		playerFileData.demoWon = demoWon;
		playerFileData.glitchWon = glitchWon;
		playerFileData.bossSeen = bossSeen;
		playerFileData.flags = flags;
		playerFileData.reduceFlashing = reduceFlashing;
		playerFileData.achievementData = Singleton<AchievementManager>.Instance.Save();
		File.WriteAllText(path, RijndaelEncryption.Encrypt(JsonUtility.ToJson(playerFileData), fileName));
		PlayerPrefs.SetString("lastFile", fileName);
		Debug.Log("File progress for " + fileName + " saved");
		path = Application.persistentDataPath + "/PlayerConfig_" + fileName + ".cfg";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		FileConfigData fileConfigData = new FileConfigData();
		fileConfigData.language = currentLanguage;
		fileConfigData.mouseCameraSensitivity = mouseCameraSensitivity;
		fileConfigData.mouseCursorSensitivity = mouseCursorSensitivity;
		fileConfigData.controllerCameraSensitivity = controllerCameraSensitivity;
		fileConfigData.controllerCursorSensitivity = controllerCursorSensitivity;
		fileConfigData.volume[0] = volume[0];
		fileConfigData.volume[1] = volume[1];
		fileConfigData.volume[2] = volume[2];
		fileConfigData.resolutionX = resolutionX;
		fileConfigData.resolutionY = resolutionY;
		fileConfigData.rumble = rumble;
		fileConfigData.analogMovement = analogMovement;
		fileConfigData.antiAnnoyance = antiAnnoyance;
		fileConfigData.skipLauncher = skipLauncher;
		fileConfigData.subtitles = subtitles;
		fileConfigData.crtFilter = crtFilter;
		fileConfigData.fullscreen = fullscreen;
		fileConfigData.vsync = vsync;
		fileConfigData.pixelFilter = pixelFilter;
		fileConfigData.controllers = controllers;
		File.WriteAllText(path, JsonUtility.ToJson(fileConfigData));
		Debug.Log("Config for " + fileName + " saved");
	}

	public void Delete(string deleteName)
	{
		if (File.Exists(Application.persistentDataPath + "/PlayerFile_" + deleteName + ".sav"))
		{
			File.Delete(Application.persistentDataPath + "/PlayerFile_" + deleteName + ".sav");
			File.Delete(Application.persistentDataPath + "/PlayerConfig_" + fileName + ".cfg");
			Debug.Log("File for " + deleteName + " successfully deleted");
		}
		else
		{
			Debug.Log("Delete attempt failed. File for " + deleteName + " does not exist.");
		}
	}

	public void UpdateLocalization()
	{
		if (subLanguage == Language.English)
		{
			Singleton<LocalizationManager>.Instance.LoadLocalizedText("Subtitles_En.json", Language.English);
		}
		else if (subLanguage == Language.French)
		{
			Singleton<LocalizationManager>.Instance.LoadLocalizedText("Subtitles_Fr.json", Language.French);
		}
		else
		{
			Singleton<LocalizationManager>.Instance.LoadLocalizedText("Subtitles_En.json", Language.English);
		}
		Singleton<LocalizationManager>.Instance.UpdateCurrentLanguage(speechLanguage);
		Singleton<LocalizationManager>.Instance.UpdateCurrentTextureLanguage(textureLanguage);
	}

	public void Find(bool[] type, int value)
	{
		if (!type[value])
		{
			type[value] = true;
			Save();
		}
	}

	public void UpdateResolution()
	{
		Screen.SetResolution(resolutionX, resolutionY, fullscreen, 0);
		if (Singleton<GlobalCam>.Instance != null)
		{
			Singleton<GlobalCam>.Instance.UpdateResolution(resolutionX, resolutionY);
		}
		UpdateTpp();
	}

	public void UpdateTpp()
	{
		if (pixelFilter)
		{
			if ((float)resolutionX / (float)resolutionY >= 1.3333f)
			{
				Shader.SetGlobalFloat("_texelsPerPixel", 360f / (float)resolutionY);
			}
			else
			{
				Shader.SetGlobalFloat("_texelsPerPixel", 480f / (float)resolutionX);
			}
		}
		else
		{
			Shader.SetGlobalFloat("_texelsPerPixel", 0f);
		}
	}

	public void UpdateVolume()
	{
		if (volume[0] != 0f)
		{
			mixer[0].audioMixer.SetFloat("voiceVol", Mathf.Log10(Mathf.Pow(volume[0], 2f)) * 20f);
		}
		else
		{
			mixer[0].audioMixer.SetFloat("voiceVol", -80f);
		}
		if (volume[1] != 0f)
		{
			mixer[1].audioMixer.SetFloat("effectVol", Mathf.Log10(Mathf.Pow(volume[1], 2f)) * 20f);
		}
		else
		{
			mixer[1].audioMixer.SetFloat("effectVol", -80f);
		}
		if (volume[2] != 0f)
		{
			mixer[2].audioMixer.SetFloat("musicVol", Mathf.Log10(Mathf.Pow(volume[2], 2f)) * 20f);
		}
		else
		{
			mixer[2].audioMixer.SetFloat("musicVol", -80f);
		}
	}

	public void SetDefaultControls()
	{
		Singleton<InputManager>.Instance.ResetControlMaps();
	}

	public void GetInputStringsForAction(InputAction action, string controllerId, out List<string> output)
	{
		output = new List<string>();
		for (int i = 0; i < controllers.Count; i++)
		{
			if (!(controllers[i].id == controllerId))
			{
				continue;
			}
			for (int j = 0; j < controllers[i].inputs.Count; j++)
			{
				if (output.Count >= 3)
				{
					break;
				}
				if (controllers[i].inputs[j].action == action)
				{
					output.Add(controllers[i].inputs[j].name);
				}
			}
			break;
		}
	}

	private void NullCheck()
	{
		if (PlayerPrefs.HasKey("DiagInfo"))
		{
			if (PlayerPrefs.GetInt("DiagInfo") > 0)
			{
				flags[4] = true;
			}
			if (PlayerPrefs.GetInt("DiagInfo") > 1)
			{
				flags[5] = true;
			}
		}
		if (Singleton<HighScoreManager>.Instance.csd.flags[0])
		{
			flags[4] = true;
		}
		if (Singleton<HighScoreManager>.Instance.csd.flags[1])
		{
			flags[5] = true;
		}
		int hashCode = Application.persistentDataPath.GetHashCode();
		string text = "";
		string text2 = "";
		string text3 = "abcdef0123456789";
		System.Random random = new System.Random(hashCode);
		int num = random.Next(18, 22) * 2;
		for (int i = 0; i < num; i++)
		{
			text += text3[random.Next(text3.Length)];
			text2 += text3[random.Next(text3.Length)];
		}
		string text4 = "";
		string text5 = "";
		if (Application.temporaryCachePath.Contains("Basically Games/Baldi's Basics Classic Remastered"))
		{
			text4 = Application.temporaryCachePath.Replace("Basically Games/Baldi's Basics Classic Remastered", text);
			text5 = Application.temporaryCachePath.Replace("Basically Games/Baldi's Basics Classic Remastered", text2);
		}
		if (text4 != "" && Directory.Exists(text4))
		{
			flags[4] = true;
		}
		if (text5 != "" && Directory.Exists(text5))
		{
			flags[5] = true;
		}
		if (flags[5])
		{
			flags[4] = true;
		}
		if (flags[4])
		{
			PlayerPrefs.SetInt("DiagInfo", 1);
			Singleton<HighScoreManager>.Instance.csd.flags[0] = true;
			Singleton<AchievementManager>.Instance.Set(Achievement.NULL, status: true);
		}
		if (flags[5])
		{
			PlayerPrefs.SetInt("DiagInfo", 2);
			Singleton<HighScoreManager>.Instance.csd.flags[1] = true;
		}
		if (flags[4] && text4 != "")
		{
			Directory.CreateDirectory(text4);
		}
		if (flags[5] && text5 != "")
		{
			Directory.CreateDirectory(text5);
		}
		Singleton<HighScoreManager>.Instance.Save();
	}
}
