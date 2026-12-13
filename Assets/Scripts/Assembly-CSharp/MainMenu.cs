using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private GameObject seedInput;

	[SerializeField]
	private GameObject blackCover;

	public GameObject aboutNotif;

	public GameObject unlockScreen;

	public GameObject introSounds;

	public GameObject nullStyle;

	public GameObject glitchStyle;

	public SoundObject audWow;

	public SoundObject audBye;

	public ClassicEndlessResults scoreScreen;

	public TMP_Text unlockTmp;

	public Image nullImage;

	private float startDelay;

	private bool unlockNotif;

	private void Start()
	{
		if (Singleton<PlayerFileManager>.Instance.revealUnlock)
		{
			unlockScreen.SetActive(value: true);
			unlockTmp.text = Singleton<PlayerFileManager>.Instance.unlockString;
			startDelay = 7f;
			unlockNotif = true;
			audMan.PlaySingle(audWow);
		}
		if (Singleton<HighScoreManager>.Instance.revealScore && !Singleton<PlayerFileManager>.Instance.CheatsActive)
		{
			Singleton<HighScoreManager>.Instance.revealScore = false;
			scoreScreen.gameObject.SetActive(value: true);
			int rank = -1;
			Singleton<HighScoreManager>.Instance.AddScore(Singleton<HighScoreManager>.Instance.currentScore, "!TEMP", Singleton<HighScoreManager>.Instance.currentStyle, out rank);
			scoreScreen.Initialize(Singleton<HighScoreManager>.Instance.currentScore, rank);
			audMan.PlaySingle(audWow);
		}
		else
		{
			Singleton<HighScoreManager>.Instance.revealScore = false;
		}
		if (Singleton<PlayerFileManager>.Instance.flags[4] && Singleton<PlayerFileManager>.Instance.flags[0])
		{
			nullStyle.SetActive(value: false);
			glitchStyle.SetActive(value: true);
		}
		else if (Singleton<PlayerFileManager>.Instance.flags[0])
		{
			nullImage.raycastTarget = true;
		}
		StartCoroutine(LoadFrameDelay());
	}

	public void UpdateNotif()
	{
		aboutNotif.SetActive(value: false);
		PlayerPrefs.SetInt("NotifChecked", 2);
	}

	public void ToggleSubtitles(bool state)
	{
		Singleton<PlayerFileManager>.Instance.subtitles = state;
	}

	public void Quit()
	{
		audMan.QueueAudio(audBye);
		StartCoroutine(WaitForAudio());
		CursorController.Instance.Hide(hide: true);
	}

	private IEnumerator WaitForAudio()
	{
		while (audMan.IsPlaying)
		{
			yield return null;
		}
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
		blackCover.SetActive(value: true);
		while (Singleton<GlobalCam>.Instance.TransitionActive)
		{
			yield return null;
		}
		yield return null;
		Application.Quit();
	}

	private IEnumerator LoadFrameDelay()
	{
		yield return null;
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.0666666f);
		blackCover.SetActive(value: false);
		if (unlockNotif)
		{
			while (startDelay > 0f)
			{
				startDelay -= Time.unscaledDeltaTime;
				yield return null;
			}
			Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.0666666f);
			blackCover.SetActive(value: false);
			unlockScreen.SetActive(value: false);
			Singleton<PlayerFileManager>.Instance.revealUnlock = false;
		}
		while (scoreScreen.gameObject.activeSelf)
		{
			yield return null;
		}
		unlockTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_Load");
		introSounds.gameObject.SetActive(value: true);
	}

	public void ActivateTransition(float duration)
	{
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, duration);
	}

	public void LoadCredits()
	{
		SceneManager.LoadScene("Credits");
	}
}
