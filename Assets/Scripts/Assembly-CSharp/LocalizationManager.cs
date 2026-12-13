using System.Collections.Generic;
using System.IO;
using UnityCipher;
using UnityEngine;

public class LocalizationManager : Singleton<LocalizationManager>
{
	private Dictionary<string, string> localizedText;

	private Language currentSubLang;

	private Language currentAudLang;

	private Language currentTextureLang;

	private void Start()
	{
		LoadLocalizedText("Subtitles_En.json", Language.English);
	}

	public void UpdateCurrentLanguage(Language language)
	{
		currentAudLang = language;
	}

	public void UpdateCurrentTextureLanguage(Language language)
	{
		currentTextureLang = language;
	}

	public void LoadLocalizedText(string fileName, Language language)
	{
		currentSubLang = language;
		localizedText = new Dictionary<string, string>();
		string path = Path.Combine(Application.streamingAssetsPath, fileName);
		if (File.Exists(path))
		{
			LocalizationData localizationData = JsonUtility.FromJson<LocalizationData>(File.ReadAllText(path));
			for (int i = 0; i < localizationData.items.Length; i++)
			{
				localizedText.Add(localizationData.items[i].key, localizationData.items[i].value);
			}
		}
		else
		{
			Debug.LogError("Cannot find file!");
		}
	}

	public string GetLocalizedText(string key)
	{
		return GetLocalizedText(key, encrypted: false);
	}

	public string GetLocalizedText(string key, bool encrypted)
	{
		string result = key;
		if (localizedText.ContainsKey(key))
		{
			result = (encrypted ? RijndaelEncryption.Decrypt(localizedText[key], "baldi") : localizedText[key]);
		}
		return result;
	}

	public AudioClip GetLocalizedAudioClip(SoundObject sound)
	{
		AudioClip audioClip = null;
		audioClip = currentAudLang switch
		{
			Language.English => sound.soundClip, 
			Language.Test => sound.testLanguageClip, 
			Language.French => sound.frenchClip, 
			Language.Japanese => sound.japaneseClip, 
			_ => sound.soundClip, 
		};
		if (audioClip == null)
		{
			audioClip = sound.soundClip;
		}
		return audioClip;
	}

	public Material[] GetLocalizedPoster(PosterObject poster)
	{
		Material[] array = null;
		return currentTextureLang switch
		{
			Language.English => poster.material, 
			Language.Test => poster.testMaterial, 
			Language.French => poster.frenchMaterial, 
			Language.Japanese => poster.japaneseMaterial, 
			_ => poster.material, 
		};
	}
}
