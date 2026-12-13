using System;
using System.Collections;
using Steamworks;
using TMPro;
using UnityEngine;

public class SeedInput : MonoBehaviour
{
	private Callback<GamepadTextInputDismissed_t> m_TextInputDismissed;

	[SerializeField]
	private TMP_Text tmp;

	private string currentValue = "";

	private int value;

	private bool useSeed;

	public int Seed => value;

	public bool UseSeed
	{
		get
		{
			if (currentValue == "")
			{
				return false;
			}
			return useSeed;
		}
	}

	private void Awake()
	{
		if (SteamManager.Initialized)
		{
			m_TextInputDismissed = Callback<GamepadTextInputDismissed_t>.Create(OnGamepadTextInputDismissed_t);
		}
		UpdateText();
	}

	private void Update()
	{
		if (!Input.anyKeyDown || !useSeed)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
		{
			if (currentValue.Length > 0 && (value < 0 || currentValue == "-"))
			{
				currentValue = currentValue.Remove(0, 1);
			}
			else
			{
				currentValue = "-" + currentValue;
			}
			UpdateValue();
			UpdateText();
		}
		else if (Input.GetKeyDown(KeyCode.Backspace))
		{
			if (currentValue.Length > 0)
			{
				currentValue = currentValue.Substring(0, currentValue.Length - 1);
				if (currentValue == "-" || currentValue == "")
				{
					currentValue = "";
				}
				UpdateValue();
				UpdateText();
			}
		}
		else if (Input.inputString.Length > 0 && char.IsNumber(Input.inputString, 0))
		{
			SetValue(currentValue + Input.inputString[0]);
			UpdateValue();
			UpdateText();
		}
		else if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand)) && Input.GetKeyDown(KeyCode.V))
		{
			string systemCopyBuffer = GUIUtility.systemCopyBuffer;
			if (ValueIsValid(systemCopyBuffer))
			{
				currentValue = systemCopyBuffer;
				UpdateValue();
				UpdateText();
			}
		}
	}

	private bool ValueIsValid(string value)
	{
		if (value.Length > 11 || !long.TryParse(value, out var result) || result > 2147483615 || result < -2147483615)
		{
			return false;
		}
		return true;
	}

	public void SetValue(int newValue)
	{
		value = newValue;
		currentValue = newValue.ToString();
		useSeed = true;
		UpdateText();
	}

	private void SetValue(string newValue)
	{
		if (Convert.ToInt64(newValue) <= 2147483615 && Convert.ToInt64(newValue) >= -2147483615)
		{
			currentValue = newValue;
		}
	}

	public void UpdateValue()
	{
		if (currentValue == "-" || currentValue == "")
		{
			value = 0;
			return;
		}
		value = Convert.ToInt32(currentValue);
		currentValue = value.ToString();
	}

	private void UpdateText()
	{
		if (useSeed)
		{
			tmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("But_Seed") + currentValue;
		}
		else
		{
			tmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("But_Seed") + Singleton<LocalizationManager>.Instance.GetLocalizedText("But_SeedRandom");
		}
	}

	public void ChangeMode()
	{
		useSeed = !useSeed;
		UpdateText();
		if (useSeed && SteamManager.Initialized && (SteamUtils.IsSteamInBigPictureMode() || SteamUtils.IsSteamRunningOnSteamDeck()) && SteamUtils.ShowGamepadTextInput(EGamepadTextInputMode.k_EGamepadTextInputModeNormal, EGamepadTextInputLineMode.k_EGamepadTextInputLineModeSingleLine, Singleton<LocalizationManager>.Instance.GetLocalizedText("Steam_SeedInput"), 11u, currentValue))
		{
			Singleton<InputManager>.Instance.FreezeInput(freeze: true);
		}
	}

	private void OnGamepadTextInputDismissed_t(GamepadTextInputDismissed_t pCallback)
	{
		if (pCallback.m_bSubmitted)
		{
			string pchText = "";
			SteamUtils.GetEnteredGamepadTextInput(out pchText, pCallback.m_unSubmittedText);
			if (!ValueIsValid(pchText))
			{
				StartCoroutine(KeyboardReset());
				return;
			}
			currentValue = pchText;
			UpdateValue();
			UpdateText();
			StartCoroutine(InputUnfreezeDelay());
		}
		else
		{
			StartCoroutine(InputUnfreezeDelay());
		}
	}

	private IEnumerator KeyboardReset()
	{
		float time = 1f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		SteamUtils.ShowGamepadTextInput(EGamepadTextInputMode.k_EGamepadTextInputModeNormal, EGamepadTextInputLineMode.k_EGamepadTextInputLineModeSingleLine, Singleton<LocalizationManager>.Instance.GetLocalizedText("Steam_SeedBad"), 11u, currentValue);
	}

	private IEnumerator InputUnfreezeDelay()
	{
		float time = 0.25f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		Singleton<InputManager>.Instance.FreezeInput(freeze: false);
	}
}
