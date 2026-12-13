using System.Collections;
using Steamworks;
using TMPro;
using UnityEngine;

public class ClassicEndlessResults : MonoBehaviour
{
	public TMP_Text titleTmp;

	public TMP_Text nameTmp;

	public TMP_Text scoreTmp;

	public TMP_Text instructionsTmp;

	public GameObject continueButton;

	[SerializeField]
	private CursorInitiator mainMenuCursor;

	private string newName = "";

	private Color underscoreColor = Color.white;

	private float blinkTime;

	private int currentRank;

	private bool highScore;

	private bool virtualKeyboardActive;

	private Callback<GamepadTextInputDismissed_t> m_TextInputDismissed;

	private void Awake()
	{
		if (SteamManager.Initialized)
		{
			m_TextInputDismissed = Callback<GamepadTextInputDismissed_t>.Create(OnGamepadTextInputDismissed_t);
		}
	}

	private void Start()
	{
		if (SteamManager.Initialized && SteamUtils.IsSteamInBigPictureMode())
		{
			nameTmp.gameObject.tag = "Button";
			if (SteamUtils.ShowGamepadTextInput(EGamepadTextInputMode.k_EGamepadTextInputModeNormal, EGamepadTextInputLineMode.k_EGamepadTextInputLineModeSingleLine, Singleton<LocalizationManager>.Instance.GetLocalizedText("Steam_NameEntry"), 8u, ""))
			{
				virtualKeyboardActive = true;
				Singleton<InputManager>.Instance.FreezeInput(freeze: true);
			}
		}
	}

	private void Update()
	{
		if (!highScore)
		{
			return;
		}
		blinkTime -= Time.unscaledDeltaTime;
		if (blinkTime <= 0f)
		{
			blinkTime += 0.5f;
		}
		if (!virtualKeyboardActive)
		{
			if (Input.anyKeyDown && Input.inputString.Length > 0 && char.IsLetter(Input.inputString, 0) && newName.Length < 8)
			{
				newName += Input.inputString[0];
			}
			if (newName.Length > 0)
			{
				if (Input.GetKeyDown(KeyCode.Backspace))
				{
					newName = newName.Remove(newName.Length - 1);
				}
				else if (Input.GetKeyDown(KeyCode.Return))
				{
					SubmitName();
				}
			}
		}
		string text = ((newName.Length >= 8) ? newName : (newName + "_"));
		nameTmp.text = text;
		if (newName.Length <= 0)
		{
			continueButton.SetActive(value: false);
		}
		else
		{
			continueButton.SetActive(value: true);
		}
	}

	public void Initialize(int score, int rank)
	{
		scoreTmp.text = score + " " + Singleton<LocalizationManager>.Instance.GetLocalizedText("Hud_Notebooks");
		currentRank = rank;
		if (rank < 0)
		{
			titleTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_Score");
			return;
		}
		highScore = true;
		titleTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_HighScore");
		nameTmp.gameObject.SetActive(value: true);
		instructionsTmp.gameObject.SetActive(value: true);
	}

	public void SubmitName()
	{
		if (currentRank >= 0)
		{
			if (Singleton<HighScoreManager>.Instance.currentStyle == ClassicStyle.Classic)
			{
				Singleton<HighScoreManager>.Instance.csd.classicNames[currentRank] = newName;
			}
			else if (Singleton<HighScoreManager>.Instance.currentStyle == ClassicStyle.Party)
			{
				Singleton<HighScoreManager>.Instance.csd.partyNames[currentRank] = newName;
			}
			else if (Singleton<HighScoreManager>.Instance.currentStyle == ClassicStyle.Demo)
			{
				Singleton<HighScoreManager>.Instance.csd.demoNames[currentRank] = newName;
			}
		}
		Singleton<HighScoreManager>.Instance.Save();
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.0666666f);
		base.gameObject.SetActive(value: false);
		mainMenuCursor.Inititate();
	}

	public void OpenKeyboard()
	{
		if (!virtualKeyboardActive && SteamManager.Initialized && SteamUtils.IsSteamInBigPictureMode() && SteamUtils.ShowGamepadTextInput(EGamepadTextInputMode.k_EGamepadTextInputModeNormal, EGamepadTextInputLineMode.k_EGamepadTextInputLineModeSingleLine, Singleton<LocalizationManager>.Instance.GetLocalizedText("Steam_NameEntry"), 8u, ""))
		{
			virtualKeyboardActive = true;
			Singleton<InputManager>.Instance.FreezeInput(freeze: true);
		}
	}

	private void OnGamepadTextInputDismissed_t(GamepadTextInputDismissed_t pCallback)
	{
		if (pCallback.m_bSubmitted)
		{
			string pchText = "";
			SteamUtils.GetEnteredGamepadTextInput(out pchText, pCallback.m_unSubmittedText);
			newName = "";
			for (int i = 0; i < pchText.Length; i++)
			{
				if (newName.Length >= 8)
				{
					break;
				}
				if (char.IsLetter(pchText[i]))
				{
					newName += pchText[i];
				}
			}
		}
		StartCoroutine(UnfreezeInput());
	}

	private IEnumerator UnfreezeInput()
	{
		float time = 0.5f;
		yield return null;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		Singleton<InputManager>.Instance.FreezeInput(freeze: false);
		virtualKeyboardActive = false;
	}
}
