using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WarningScreen : MonoBehaviour
{
	[SerializeField]
	private GameObject blackCover;

	public TMP_Text textBox;

	[SerializeField]
	private AudioSource audSource;

	public string scene;

	private void Start()
	{
		if (Singleton<InputManager>.Instance.SteamInputActive)
		{
			textBox.text = string.Format(Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_Warning"), Singleton<InputManager>.Instance.GetInputButtonName("MouseSubmit"));
		}
		else
		{
			textBox.text = string.Format(Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_Warning"), "ANY BUTTON");
		}
	}

	private void Update()
	{
		if (Input.anyKeyDown || Singleton<InputManager>.Instance.GetDigitalInput("MouseSubmit", onDown: true) || Singleton<InputManager>.Instance.GetDigitalInput("Pause", onDown: true) || Singleton<InputManager>.Instance.AnyButton(onDown: true))
		{
			Advance();
		}
	}

	private void Advance()
	{
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
		blackCover.SetActive(value: true);
		StartCoroutine(WaitForTransition());
	}

	private IEnumerator WaitForTransition()
	{
		yield return null;
		float time = 1f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			audSource.volume = time;
			yield return null;
		}
		audSource.Stop();
		yield return null;
		SceneManager.LoadScene(scene);
	}
}
