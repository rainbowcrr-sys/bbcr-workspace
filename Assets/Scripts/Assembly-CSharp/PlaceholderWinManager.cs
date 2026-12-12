using System.Collections;
using UnityEngine;

public class PlaceholderWinManager : BaseGameManager
{
	private MovementModifier moveMod = new MovementModifier(default, 0f);

	[SerializeField]
	private BaldiDance dancingBaldi;

	[SerializeField]
	private GameObject endingError;

	[SerializeField]
	private GameObject blackScreen;

	[SerializeField]
	private Balloon[] balloonPre = new Balloon[0];

	public int balloonCount = 4;

	public override void Initialize()
	{
		if (Singleton<CoreGameManager>.Instance.currentMode == Mode.Free)
		{
			Object.Destroy(Singleton<ElevatorScreen>.Instance.gameObject);
			Singleton<CoreGameManager>.Instance.Quit();
			Object.Destroy(base.gameObject);
		}
		else
		{
			Singleton<CoreGameManager>.Instance.SpawnPlayers(ec);
			Singleton<CoreGameManager>.Instance.SaveEnabled = false;
			Singleton<CoreGameManager>.Instance.readyToStart = true;
		}
	}

	public override void BeginPlay()
	{
		Time.timeScale = 1f;
		AudioListener.pause = false;
		Singleton<MusicManager>.Instance.PlayMidi("DanceV0_5", loop: false);
		dancingBaldi.gameObject.SetActive(value: true);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).Am.moveMods.Add(moveMod);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.enabled = false;
		StartCoroutine(FreakOut());
		for (int i = 0; i < balloonCount; i++)
		{
			Object.Instantiate(balloonPre[Random.Range(0, balloonPre.Length)], ec.transform).Initialize(ec.rooms[0]);
		}
	}

	private IEnumerator FreakOut()
	{
		float time = Random.Range(25f, 35f);
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		time = 2f;
		float swapTime = 0.5f;
		Shader.SetGlobalInt("_ColorGlitching", 1);
		Shader.SetGlobalFloat("_ColorGlitchVal", Random.Range(0f, 4096f));
		Shader.SetGlobalFloat("_ColorGlitchPercent", 1f);
		Shader.SetGlobalInt("_SpriteColorGlitching", 1);
		Shader.SetGlobalFloat("_SpriteColorGlitchVal", Random.Range(0f, 1f));
		Shader.SetGlobalFloat("_SpriteColorGlitchPercent", 1f);
		dancingBaldi.glitching = true;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			swapTime -= Time.deltaTime;
			if (swapTime <= 0f)
			{
				if (!Singleton<PlayerFileManager>.Instance.reduceFlashing)
				{
					Shader.SetGlobalFloat("_ColorGlitchVal", Random.Range(0f, 1f));
					Shader.SetGlobalFloat("_SpriteColorGlitchVal", Random.Range(0f, 1f));
				}
				swapTime = 0.5f;
			}
			dancingBaldi.SwapSprites();
			yield return null;
		}
		if (Singleton<PlayerFileManager>.Instance.reduceFlashing)
		{
			Shader.SetGlobalInt("_SpriteColorGlitching", 0);
		}
		endingError.SetActive(value: true);
		dancingBaldi.CrashSound();
		while (!Input.anyKeyDown && !Singleton<InputManager>.Instance.GetDigitalInput("MouseSubmit", onDown: true) && !Singleton<InputManager>.Instance.GetDigitalInput("Pause", onDown: true) && !Singleton<InputManager>.Instance.AnyButton(onDown: true))
		{
			yield return null;
		}
		endingError.SetActive(value: false);
		blackScreen.SetActive(value: true);
		dancingBaldi.crashAudioSource.Stop();
		dancingBaldi.glitching = false;
		Singleton<CoreGameManager>.Instance.Quit();
	}
}
