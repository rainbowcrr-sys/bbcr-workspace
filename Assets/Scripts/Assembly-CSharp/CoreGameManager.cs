using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class CoreGameManager : Singleton<CoreGameManager>
{
	public bool spawnOnStart;

	public bool randomizeSeedOnStart;

	public bool setSeedOnStart;

	public int seedToSet;

	public EnvironmentController environmentToSpawn;

	public SceneObject sceneObject;

	private PlayerManager[] players = new PlayerManager[4];

	public PlayerManager playerPref;

	public AuthenticScreenManager authenticScreen;

	private GameCamera[] cameras = new GameCamera[4];

	public GameCamera cameraPref;

	public LanternMode lanternMode;

	private HudManager[] huds = new HudManager[4];

	[SerializeField]
	private HudManager hudPref;

	[SerializeField]
	private HudManager authenticHud;

	public Canvas[] pauseScreens;

	[SerializeField]
	private GameObject nullEndPre;

	public GameObject pauseScreen;

	public AudioManager audMan;

	public AudioManager musicMan;

	public SoundObject[] initLoadedSounds = new SoundObject[32];

	public Texture2D lightMapTexture;

	private static string[] grades = new string[18]
	{
		"A+", "A", "A-", "B+", "B", "B-", "C+", "C", "C-", "D+",
		"D", "D-", "E+", "E", "E-", "F+", "F", "F-"
	};

	public static int[] gradeBonuses = new int[18]
	{
		100, 95, 90, 85, 80, 75, 70, 65, 60, 55,
		50, 40, 30, 20, 10, 5, 1, 0
	};

	public static int[] gradeBonusVal = new int[18]
	{
		100, 95, 90, 85, 80, 75, 70, 65, 60, 55,
		50, 40, 30, 20, 10, 5, 1, 0
	};

	private int grade = 7;

	public Mode currentMode;

	private float previousScale;

	private int[] thoughtPoints = new int[4];

	private int[] thoughtPointsThisLevel = new int[4];

	public bool disablePause;

	public bool readyToStart;

	public bool tripPlayed;

	public bool hardMode;

	public bool mirrorMode;

	public bool lightsOut;

	public bool freeRun;

	public static bool lightMapPaused;

	private bool paused;

	private bool updateLightMap;

	private bool restoreItemsOnSpawn;

	private bool saveEnabled;

	private bool[,] foundTilesToRestore = new bool[0, 0];

	public int setPlayers = 1;

	private int seed;

	private int lives;

	private int extraLives;

	private List<ItemObject[]> backupItems = new List<ItemObject[]>();

	private List<NPC> backupNpcs = new List<NPC>();

	public GameObject loadScreen;

	[SerializeField]
	private ClassicErrorScreen errorScreen;

	public bool Paused => paused;

	public int Lives => lives;

	public int GradeVal
	{
		get
		{
			return grade;
		}
		set
		{
			grade = value;
			if (grade < 0)
			{
				grade = 0;
			}
			else if (grade >= grades.Length)
			{
				grade = grades.Length - 1;
			}
		}
	}

	public string Grade => grades[grade];

	public bool SaveEnabled
	{
		get
		{
			return saveEnabled;
		}
		set
		{
			saveEnabled = value;
		}
	}

	private void Start()
	{
		if (spawnOnStart)
		{
			SpawnPlayers(environmentToSpawn);
		}
		disablePause = true;
		Canvas[] array = pauseScreens;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].worldCamera = Singleton<GlobalCam>.Instance.Cam;
		}
		for (int j = 0; j < 4; j++)
		{
			if (backupItems.Count <= j)
			{
				backupItems.Add(new ItemObject[6]);
			}
		}
		if (randomizeSeedOnStart)
		{
			SetRandomSeed();
		}
		else if (setSeedOnStart)
		{
			SetSeed(seedToSet);
		}
		Shader.SetGlobalColor("_FogColor", Color.white);
		Shader.SetGlobalFloat("_FogStartDistance", 5f);
		Shader.SetGlobalFloat("_FogMaxDistance", 100f);
		Shader.SetGlobalFloat("_FogStrength", 0f);
		for (int k = 0; k < AudioManager.audioMemory.Length && k < initLoadedSounds.Length; k++)
		{
			AudioManager.audioMemory[k] = initLoadedSounds[k];
		}
		Singleton<PlayerFileManager>.Instance.gamesSinceError++;
		Singleton<PlayerFileManager>.Instance.Save();
	}

	private void LateUpdate()
	{
		if (updateLightMap && !lightMapPaused)
		{
			lightMapTexture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
			updateLightMap = false;
		}
	}

	public void SpawnPlayers(EnvironmentController ec)
	{
		bool flag = false;
		for (int i = 0; i < setPlayers; i++)
		{
			if (players[i] == null)
			{
				if (!Singleton<PlayerFileManager>.Instance.authenticMode)
				{
					huds[i] = Object.Instantiate(hudPref);
				}
				else
				{
					huds[i] = authenticHud;
				}
				huds[i].hudNum = i;
				players[i] = Object.Instantiate(playerPref);
				players[i].playerNumber = i;
				cameras[i] = Object.Instantiate(cameraPref);
				cameras[i].canvasCam.transform.parent = null;
				Object.DontDestroyOnLoad(cameras[i].canvasCam);
				cameras[i].UpdateTargets(players[i].transform, 30);
				cameras[i].offestPos = Vector3.zero;
				cameras[i].camNum = i;
				if (!Singleton<PlayerFileManager>.Instance.authenticMode)
				{
					huds[i].Canvas().worldCamera = cameras[i].canvasCam;
				}
				if (i == 0 && !Singleton<PlayerFileManager>.Instance.authenticMode)
				{
					Singleton<GlobalCam>.Instance.ChangeType(CameraRenderType.Overlay);
					cameras[i].camCom.GetUniversalAdditionalCameraData().cameraStack.Add(Singleton<GlobalCam>.Instance.RenderTexCam);
				}
			}
			else
			{
				PlayerManager playerManager = players[i];
				if (ec.Players[i] == null)
				{
					players[i] = Object.Instantiate(playerPref);
					players[i].playerNumber = i;
					players[i].itm.items = playerManager.itm.items;
					cameras[i].UpdateTargets(players[i].transform, 30);
					cameras[i].offestPos = Vector3.zero;
					cameras[i].controllable = true;
					cameras[i].matchTargetRotation = true;
					cameras[i].cameraModifiers = new List<CameraModifier>(players[i].camMods);
					playerManager.gameObject.SetActive(value: false);
					playerManager.gameObject.SetActive(value: false);
				}
				else
				{
					players[i] = ec.Players[i];
					players[i].itm.items = playerManager.itm.items;
					cameras[i].UpdateTargets(players[i].transform, 30);
					cameras[i].offestPos = Vector3.zero;
					cameras[i].controllable = true;
					cameras[i].matchTargetRotation = true;
					cameras[i].cameraModifiers = new List<CameraModifier>(players[i].camMods);
					playerManager.gameObject.SetActive(value: false);
					players[i].gameObject.SetActive(value: true);
					flag = true;
				}
				if (playerManager.ec == null)
				{
					Object.Destroy(playerManager.gameObject);
				}
			}
			if (!flag)
			{
				players[i].transform.position = ec.spawnPoint;
				players[i].transform.rotation = ec.spawnRotation;
				players[i].plm.height = ec.spawnPoint.y;
				ec.AssignPlayers();
			}
			if (ec.map != null)
			{
				if (ec.map.cams.Count <= i)
				{
					ec.map.targets.Add(players[i].transform);
					cameras[i].mapCam = Object.Instantiate(cameras[i].mapCamPre, ec.map.transform);
					ec.map.cams.Add(cameras[i].mapCam);
					cameras[i].mapCam.transform.rotation = Quaternion.identity;
					cameras[i].camCom.GetUniversalAdditionalCameraData().cameraStack.Insert(1, cameras[i].mapCam);
				}
				else
				{
					cameras[i].mapCam = ec.map.cams[i];
				}
			}
		}
		if (restoreItemsOnSpawn)
		{
			RestorePlayers();
			restoreItemsOnSpawn = false;
		}
		Singleton<GlobalCam>.Instance.SetListener(val: false);
	}

	public void PlayBegins()
	{
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			authenticScreen.gameObject.SetActive(value: true);
		}
	}

	public PlayerManager GetPlayer(int num)
	{
		return players[num];
	}

	public void BackupPlayers()
	{
		for (int i = 0; i < setPlayers; i++)
		{
			for (int j = 0; j < players[i].itm.items.Length; j++)
			{
				backupItems[i][j] = players[i].itm.items[j];
			}
			thoughtPointsThisLevel[i] = 0;
		}
	}

	public void RestorePlayers()
	{
		for (int i = 0; i < setPlayers; i++)
		{
			for (int j = 0; j < players[i].itm.items.Length; j++)
			{
				players[i].itm.items[j] = backupItems[i][j];
			}
			players[i].itm.UpdateItems();
		}
	}

	public GameCamera GetCamera(int num)
	{
		return cameras[num];
	}

	public void ResetCameras()
	{
		for (int i = 0; i < setPlayers; i++)
		{
			cameras[i].UpdateTargets(players[i].transform, 30);
			cameras[i].offestPos = Vector3.zero;
			cameras[i].camCom.farClipPlane = 1000f;
			cameras[i].billboardCam.farClipPlane = 1000f;
			cameras[i].StopRendering(val: false);
		}
	}

	public HudManager GetHud(int num)
	{
		return huds[num];
	}

	public void Pause(bool openScreen)
	{
		if (disablePause || Singleton<GlobalCam>.Instance.TransitionActive)
		{
			return;
		}
		if (!paused)
		{
			previousScale = Time.timeScale;
			Time.timeScale = 0f;
			paused = true;
			AudioListener.pause = true;
			Singleton<InputManager>.Instance.ActivateActionSet("Interface");
			StartCoroutine(CameraShutoffDelay());
			if (openScreen)
			{
				if (Singleton<PlayerFileManager>.Instance.authenticMode)
				{
					Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
					pauseScreen.SetActive(value: true);
					if (Singleton<PlayerFileManager>.Instance.authenticMode)
					{
						authenticScreen.gameObject.SetActive(value: false);
					}
				}
				else
				{
					pauseScreen.SetActive(value: true);
					Singleton<GlobalCam>.Instance.FadeIn(UiTransition.Dither, 0.01666667f);
				}
			}
		}
		else
		{
			Time.timeScale = previousScale;
			paused = false;
			GetCamera(0).StopRendering(val: false);
			AudioListener.pause = false;
			Singleton<InputManager>.Instance.ActivateActionSet("InGame");
			Singleton<InputManager>.Instance.StopFrame();
			if (openScreen)
			{
				if (Singleton<PlayerFileManager>.Instance.authenticMode)
				{
					Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
					authenticScreen.gameObject.SetActive(value: true);
				}
				else
				{
					Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
				}
			}
			pauseScreen.SetActive(value: false);
			Singleton<CursorManager>.Instance.LockCursor();
		}
		Singleton<MusicManager>.Instance.PauseMidi(paused);
	}

	private IEnumerator CameraShutoffDelay()
	{
		yield return null;
		while (Singleton<GlobalCam>.Instance.TransitionActive)
		{
			yield return null;
		}
		GetCamera(0).StopRendering(val: true);
	}

	public void PrepareForReload()
	{
		Singleton<InputManager>.Instance.ActivateActionSet("Interface");
		authenticScreen.gameObject.SetActive(value: false);
		for (int i = 0; i < setPlayers; i++)
		{
			if (cameras[i] != null && cameras[i].mapCam != null)
			{
				cameras[i].camCom.GetUniversalAdditionalCameraData().cameraStack.Remove(cameras[i].mapCam);
			}
		}
	}

	public void Quit()
	{
		if (!NullNPC.active || Singleton<PlayerFileManager>.Instance.flags[4])
		{
			Singleton<GlobalCam>.Instance.SetListener(val: true);
			Singleton<SubtitleManager>.Instance.DestroyAll();
			ReturnToMenu();
		}
	}

	public void HoverQuit()
	{
		if (NullNPC.active && !Singleton<PlayerFileManager>.Instance.flags[4])
		{
			Singleton<BaseGameManager>.Instance.Ec.GetBaldi().transform.position = GetPlayer(0).transform.position + GetPlayer(0).transform.forward;
			Pause(openScreen: false);
		}
	}

	public void ReturnToMenu()
	{
		Singleton<BaseGameManager>.Instance.Ec.ResetEvents();
		Object.Destroy(Singleton<BaseGameManager>.Instance);
		Singleton<InputManager>.Instance.ActivateActionSet("Interface");
		Singleton<GlobalCam>.Instance.ChangeType(CameraRenderType.Base);
		SceneManager.LoadScene("MainMenu");
		Time.timeScale = 1f;
		AudioListener.pause = false;
		Singleton<MusicManager>.Instance.StopFile();
		Singleton<MusicManager>.Instance.SetCorruption(val: false);
		DestroyPlayers();
		Object.Destroy(base.gameObject);
		if (Singleton<PlayerFileManager>.Instance.vsync)
		{
			QualitySettings.vSyncCount = 1;
		}
		else
		{
			QualitySettings.vSyncCount = 0;
		}
		ResetShaders();
	}

	public void ResetShaders()
	{
		Shader.SetGlobalInt("_ColorGlitching", 0);
		Shader.SetGlobalInt("_SpriteColorGlitching", 0);
		Shader.SetGlobalFloat("_VertexGlitchIntensity", 0f);
		Shader.SetGlobalFloat("_TileVertexGlitchIntensity", 0f);
	}

	private void DestroyPlayers()
	{
		for (int i = 0; i < setPlayers; i++)
		{
			Object.Destroy(players[i].gameObject);
			Object.Destroy(cameras[i].camCom.gameObject);
			Object.Destroy(cameras[i].canvasCam.gameObject);
			Object.Destroy(cameras[i].overlayCam.gameObject);
			Object.Destroy(cameras[i].gameObject);
			Object.Destroy(huds[i].gameObject);
		}
	}

	public void EndGame(Transform player, Baldi baldi, bool fieldTrip)
	{
		Time.timeScale = 0f;
		if (baldi.transform.name.Contains("NULL"))
		{
			Singleton<MusicManager>.Instance.HangMidi(stop: true);
		}
		else
		{
			Singleton<MusicManager>.Instance.StopMidi();
		}
		disablePause = true;
		GetCamera(0).UpdateTargets(baldi.transform, 0);
		GetCamera(0).offestPos = (player.position - baldi.transform.position).normalized * 2f + Vector3.up;
		GetCamera(0).controllable = false;
		GetCamera(0).matchTargetRotation = false;
		if (baldi.transform.name.Contains("NULL"))
		{
			audMan.audioDevice.ignoreListenerPause = true;
			audMan.PlaySingle(baldi.loseSounds[0].selection);
		}
		else
		{
			audMan.volumeModifier = 0.6f;
			AudioManager audioManager = audMan;
			WeightedSelection<SoundObject>[] loseSounds = baldi.loseSounds;
			audioManager.PlaySingle(WeightedSelection<SoundObject>.RandomSelection(loseSounds));
		}
		if (!baldi.transform.name.Contains("NULL"))
		{
			Singleton<InputManager>.Instance.Rumble(1f, 2f);
		}
		StartCoroutine(EndSequence(baldi));
	}

	private IEnumerator EndSequence(Baldi baldi)
	{
		if (baldi.transform.name.Contains("NULL"))
		{
			float time = 0f;
			float glitchRate = 0.5f;
			Shader.SetGlobalInt("_ColorGlitching", 1);
			Shader.SetGlobalInt("_SpriteColorGlitching", 1);
			if (Singleton<PlayerFileManager>.Instance.reduceFlashing)
			{
				Shader.SetGlobalInt("_ColorGlitchVal", Random.Range(0, 4096));
				Shader.SetGlobalInt("_SpriteColorGlitchVal", Random.Range(0, 4096));
			}
			yield return null;
			while (time <= 5f)
			{
				time += Time.unscaledDeltaTime * 0.5f;
				Shader.SetGlobalFloat("_VertexGlitchSeed", Random.Range(0f, 1000f));
				Shader.SetGlobalFloat("_TileVertexGlitchSeed", Random.Range(0f, 1000f));
				Singleton<InputManager>.Instance.Rumble(time / 5f, 0.05f);
				if (!Singleton<PlayerFileManager>.Instance.reduceFlashing)
				{
					glitchRate -= Time.unscaledDeltaTime;
					Shader.SetGlobalFloat("_VertexGlitchIntensity", Mathf.Pow(time, 2.2f));
					Shader.SetGlobalFloat("_TileVertexGlitchIntensity", Mathf.Pow(time, 2.2f));
					Shader.SetGlobalFloat("_ColorGlitchPercent", time * 0.05f);
					Shader.SetGlobalFloat("_SpriteColorGlitchPercent", time * 0.05f);
					if (glitchRate <= 0f)
					{
						Shader.SetGlobalInt("_ColorGlitchVal", Random.Range(0, 4096));
						Shader.SetGlobalInt("_SpriteColorGlitchVal", Random.Range(0, 4096));
						Singleton<InputManager>.Instance.SetColor(new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f)));
						glitchRate = 0.55f - time * 0.1f;
					}
				}
				else
				{
					Shader.SetGlobalFloat("_ColorGlitchPercent", time * 0.25f);
					Shader.SetGlobalFloat("_SpriteColorGlitchPercent", time * 0.25f);
					Shader.SetGlobalFloat("_VertexGlitchIntensity", time * 2f);
					Shader.SetGlobalFloat("_TileVertexGlitchIntensity", time * 2f);
				}
				yield return null;
			}
			NullNPC.active = false;
			Application.Quit();
			yield return null;
		}
		else
		{
			float glitchRate = 1f;
			Shader.SetGlobalColor("_SkyboxColor", Color.black);
			while (glitchRate > 0f)
			{
				glitchRate -= Time.unscaledDeltaTime;
				GetCamera(0).camCom.farClipPlane = 500f * glitchRate;
				GetCamera(0).billboardCam.farClipPlane = 500f * glitchRate;
				yield return null;
			}
			GetCamera(0).camCom.farClipPlane = 1000f;
			GetCamera(0).billboardCam.farClipPlane = 1000f;
			GetCamera(0).StopRendering(val: true);
			audMan.FlushQueue(endCurrent: true);
			AudioListener.pause = true;
			glitchRate = 2f;
			while (glitchRate > 0f)
			{
				glitchRate -= Time.unscaledDeltaTime;
				yield return null;
			}
		}
		if (lives < 1 && extraLives < 1)
		{
			if (ErrorNow() && !Singleton<HighScoreManager>.Instance.revealScore && !baldi.name.Contains("NULL"))
			{
				errorScreen.gameObject.SetActive(value: true);
				Singleton<PlayerFileManager>.Instance.gamesSinceError = 0;
				Singleton<PlayerFileManager>.Instance.errorCount++;
				Singleton<PlayerFileManager>.Instance.Save();
				if (Singleton<PlayerFileManager>.Instance.flags[4] && !Singleton<PlayerFileManager>.Instance.flags[5])
				{
					errorScreen.Initialize(Random.Range(3f, 8f));
					StartCoroutine(NullEndDelay(Random.Range(10f, 20f)));
				}
				else
				{
					StartCoroutine(ForceCloseDelay());
				}
			}
			else
			{
				Singleton<GlobalCam>.Instance.SetListener(val: true);
				ReturnToMenu();
			}
		}
		else
		{
			if (lives > 0)
			{
				lives--;
			}
			else
			{
				extraLives--;
			}
			Singleton<BaseGameManager>.Instance.RestartLevel();
		}
	}

	private bool ErrorNow()
	{
		if (Singleton<PlayerFileManager>.Instance.errorCount == 0)
		{
			if (Singleton<PlayerFileManager>.Instance.gamesSinceError > 4)
			{
				return Random.Range(0, 16) == 0;
			}
		}
		else if (Singleton<PlayerFileManager>.Instance.errorCount == 1)
		{
			if (Singleton<PlayerFileManager>.Instance.gamesSinceError > 4)
			{
				return Random.Range(0, 32) == 0;
			}
		}
		else if (Singleton<PlayerFileManager>.Instance.errorCount == 2)
		{
			if (Singleton<PlayerFileManager>.Instance.gamesSinceError > 4)
			{
				return Random.Range(0, 64) == 0;
			}
		}
		else if (Singleton<PlayerFileManager>.Instance.gamesSinceError > 8)
		{
			return Random.Range(0, 128) == 0;
		}
		return false;
	}

	private IEnumerator ForceCloseDelay()
	{
		float time = 5f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		Application.Quit();
		yield return null;
		Singleton<GlobalCam>.Instance.SetListener(val: true);
		ReturnToMenu();
	}

	private IEnumerator NullEndDelay(float time)
	{
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		errorScreen.gameObject.SetActive(value: false);
		Object.Instantiate(nullEndPre);
	}

	public void Boom()
	{
		Object.Destroy(base.gameObject);
	}

	public void SetSeed(int value)
	{
		seed = value;
	}

	public void SetRandomSeed()
	{
		seed = Random.Range(-2147483647, 2147483391);
	}

	public void SetLives(int val)
	{
		lives = val;
	}

	public void AddLives(int val)
	{
		extraLives += val;
	}

	public void AddPoints(int points, int player, bool playAnimation)
	{
	}

	public void AwardGradeBonus()
	{
		AddPoints(gradeBonusVal[grade], 0, playAnimation: false);
	}

	public void UpdateLighting(Color color, IntVector2 pos)
	{
		lightMapTexture.SetPixel(pos.x, pos.z, color);
		updateLightMap = true;
	}

	public int GetPoints(int player)
	{
		return thoughtPoints[player];
	}

	public int GetPointsThisLevel(int player)
	{
		return thoughtPointsThisLevel[player];
	}

	public int Seed()
	{
		return seed;
	}
}
