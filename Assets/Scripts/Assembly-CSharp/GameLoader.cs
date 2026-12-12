using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoader : MonoBehaviour
{
	public CoreGameManager cgmPre;

	public GameObject menuCanvas;

	public GameObject loadCanvas;

	public SceneObject classicStory;

	public SceneObject classicEndless;

	public SceneObject partyStory;

	public SceneObject partyEndless;

	public SceneObject demoStory;

	public SceneObject demoEndless;

	public SceneObject nullStory;

	public SceneObject glitchStory;

	public SceneObject classicFree;

	public SceneObject partyFree;

	public SceneObject demoFree;

	public bool initOnStart;

	public bool useSeedOverride;

	public FunSetting mirrorButton;

	public FunSetting lightButton;

	public FunSetting hardButton;

	public FunSetting freeButton;

	public ClassicStyle style;

	private bool mirrorMode;

	private bool lightsOut;

	private bool hardMode;

	private bool freeRun;

	public void UpdateFunSettings()
	{
		if (Singleton<PlayerFileManager>.Instance.classicWon)
		{
			mirrorButton.Enable();
		}
		if (Singleton<PlayerFileManager>.Instance.partyWon)
		{
			lightButton.Enable();
		}
		if (Singleton<PlayerFileManager>.Instance.demoWon)
		{
			hardButton.Enable();
		}
		freeButton.Enable();
	}

	public void Initialize(int lives, int mode)
	{
		Object.Instantiate(cgmPre);
		Singleton<CoreGameManager>.Instance.SetRandomSeed();
		Singleton<CoreGameManager>.Instance.SetLives(lives);
		Singleton<CursorManager>.Instance.LockCursor();
		if (mode == 0 && style != ClassicStyle.Null)
		{
			Singleton<CoreGameManager>.Instance.mirrorMode = mirrorMode;
			Singleton<CoreGameManager>.Instance.lightsOut = lightsOut;
			Singleton<CoreGameManager>.Instance.hardMode = hardMode;
			Singleton<CoreGameManager>.Instance.freeRun = freeRun;
		}
	}

	public void LoadLevel(SceneObject sceneObject)
	{
		menuCanvas.SetActive(value: false);
		loadCanvas.SetActive(value: true);
		Object.DontDestroyOnLoad(loadCanvas);
		Singleton<CoreGameManager>.Instance.loadScreen = loadCanvas;
		StartCoroutine(LoadDelay());
		Singleton<MusicManager>.Instance.StopMidi();
		Singleton<CoreGameManager>.Instance.sceneObject = sceneObject;
	}

	private IEnumerator LoadDelay()
	{
		float delay = 1f;
		while (Singleton<GlobalCam>.Instance.TransitionActive)
		{
			yield return null;
		}
		while (delay > 0f)
		{
			delay -= Time.unscaledDeltaTime;
			yield return null;
		}
		SceneManager.LoadSceneAsync("Game");
	}

	public void StartGame(int mode)
	{
		Initialize(0, mode);
		if (mode == 1)
		{
			switch (style)
			{
			case ClassicStyle.Classic:
				LoadLevel(classicEndless);
				break;
			case ClassicStyle.Party:
				LoadLevel(partyEndless);
				break;
			case ClassicStyle.Demo:
				LoadLevel(demoEndless);
				break;
			case ClassicStyle.Null:
				if (!Singleton<PlayerFileManager>.Instance.flags[4])
				{
					LoadLevel(nullStory);
				}
				else
				{
					LoadLevel(glitchStory);
				}
				break;
			}
		}
		else if (freeRun)
		{
			switch (style)
			{
			case ClassicStyle.Classic:
				LoadLevel(classicFree);
				break;
			case ClassicStyle.Party:
				LoadLevel(partyFree);
				break;
			case ClassicStyle.Demo:
				LoadLevel(demoFree);
				break;
			case ClassicStyle.Null:
				if (!Singleton<PlayerFileManager>.Instance.flags[4])
				{
					LoadLevel(nullStory);
				}
				else
				{
					LoadLevel(glitchStory);
				}
				break;
			}
		}
		else
		{
			if (mode != 0)
			{
				return;
			}
			switch (style)
			{
			case ClassicStyle.Classic:
				LoadLevel(classicStory);
				break;
			case ClassicStyle.Party:
				LoadLevel(partyStory);
				break;
			case ClassicStyle.Demo:
				LoadLevel(demoStory);
				break;
			case ClassicStyle.Null:
				if (!Singleton<PlayerFileManager>.Instance.flags[4])
				{
					LoadLevel(nullStory);
				}
				else
				{
					LoadLevel(glitchStory);
				}
				break;
			}
		}
	}

	public void SetStyle(int style)
	{
		this.style = (ClassicStyle)style;
	}

	public void SetMode(int gameMode)
	{
		Singleton<CoreGameManager>.Instance.currentMode = (Mode)gameMode;
	}

	public void SetSave(bool val)
	{
		Singleton<CoreGameManager>.Instance.SaveEnabled = val;
	}

	public void ToggleMirror()
	{
		if (Singleton<PlayerFileManager>.Instance.classicWon)
		{
			mirrorMode = !mirrorMode;
			mirrorButton.Select(mirrorMode);
		}
	}

	public void ToggleLights()
	{
		if (Singleton<PlayerFileManager>.Instance.partyWon)
		{
			lightsOut = !lightsOut;
			lightButton.Select(lightsOut);
		}
	}

	public void ToggleHard()
	{
		if (Singleton<PlayerFileManager>.Instance.demoWon)
		{
			hardMode = !hardMode;
			hardButton.Select(hardMode);
		}
	}

	public void ToggleFree()
	{
		freeRun = !freeRun;
		freeButton.Select(freeRun);
	}
}
