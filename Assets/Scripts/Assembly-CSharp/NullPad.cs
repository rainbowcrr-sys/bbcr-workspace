using UnityEngine;
using UnityEngine.UI;

public class NullPad : YCTP
{
	[SerializeField]
	private Image nullImage;

	[SerializeField]
	private Sprite glitchSprite;

	[SerializeField]
	private int id;

	private void Start()
	{
		float num = 0.002f;
		float num2 = 0.1f;
		indicator[0].gameObject.SetActive(value: true);
		indicator[1].gameObject.SetActive(value: true);
		indicator[2].gameObject.SetActive(value: true);
		if (!Singleton<PlayerFileManager>.Instance.flags[1])
		{
			indicator[0].sprite = wrongSprite;
			num += 0.005f;
			num2 += 0.2f;
		}
		if (!Singleton<PlayerFileManager>.Instance.flags[2])
		{
			indicator[1].sprite = wrongSprite;
			num += 0.005f;
			num2 += 0.2f;
		}
		if (!Singleton<PlayerFileManager>.Instance.flags[3])
		{
			indicator[2].sprite = wrongSprite;
			num += 0.005f;
			num2 += 0.2f;
		}
		if (Singleton<PlayerFileManager>.Instance.flags[4])
		{
			nullImage.sprite = glitchSprite;
		}
		nullImage.gameObject.SetActive(value: true);
		if (!Singleton<PlayerFileManager>.Instance.debugMode)
		{
			if (Singleton<PlayerFileManager>.Instance.flags[1] && Singleton<PlayerFileManager>.Instance.flags[2] && Singleton<PlayerFileManager>.Instance.flags[3])
			{
				if (Singleton<PlayerFileManager>.Instance.flags[4])
				{
					problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText($"YCTP_Glitch_Ready{Random.Range(1, 4)}");
				}
				else
				{
					problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText($"Enc_NullPad_Ready{Random.Range(1, 10)}", encrypted: true);
				}
			}
			else if (Singleton<PlayerFileManager>.Instance.flags[4])
			{
				problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText($"YCTP_Glitch_NotReady{Random.Range(1, 4)}");
			}
			else
			{
				problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText($"Enc_NullPad_NotReady{Random.Range(1, 4)}", encrypted: true);
			}
		}
		else if (Singleton<PlayerFileManager>.Instance.flags[4])
		{
			problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(string.Format("YCTP_Glitch_Cheater", Random.Range(1, 4)));
		}
		else
		{
			problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(string.Format("Enc_NullPad_Cheater", Random.Range(1, 10)), encrypted: true);
		}
		Shader.SetGlobalFloat("_ShiftIntensity", num);
		Shader.SetGlobalFloat("_StaticMax", num2);
	}

	private void Update()
	{
		Shader.SetGlobalFloat("_ShiftSeed", Random.Range(0, 4096));
		Shader.SetGlobalFloat("_UnscaledTime", Time.unscaledTime);
	}

	public void Okay()
	{
		Time.timeScale = originalTimeScale;
		AudioListener.pause = false;
		Singleton<InputManager>.Instance.ActivateActionSet("InGame");
		Singleton<InputManager>.Instance.StopFrame();
		Singleton<CoreGameManager>.Instance.disablePause = false;
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			Singleton<CoreGameManager>.Instance.authenticScreen.gameObject.SetActive(value: true);
		}
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
		Object.Destroy(base.gameObject);
		_ = cbm.FoundNotebooks;
		_ = 7;
	}
}
