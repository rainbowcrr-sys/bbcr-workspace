using System.Collections.Generic;
using UnityEngine;

public class ClassicGameManager : ClassicBaseManager
{
	[SerializeField]
	private MirrorMode mirrorMode;

	[SerializeField]
	private float lanternStrength = 6f;

	[SerializeField]
	private Color lanternColor = Color.white;

	[SerializeField]
	private LanternMode lanternMode;

	[SerializeField]
	private Ambience ambience;

	[SerializeField]
	private HappyBaldi happyBaldiPre;

	private HappyBaldi currentHappy;

	public ClassicWin winScreen;

	private AudioManager happyBaldiMan;

	[SerializeField]
	private SoundObject[] audQuarter = new SoundObject[4];

	[SerializeField]
	private SoundObject audAllNotebooks;

	[SerializeField]
	private SoundObject audAllNotebooksNorm;

	[SerializeField]
	private LoopingSoundObject chaos1;

	[SerializeField]
	private LoopingSoundObject chaos2;

	private Pickup quarter;

	public float speakerDelay = 0.05f;

	public int speakerCount = 18;

	public bool doorsUnlocked;

	public override void Initialize()
	{
		base.Initialize();
		CreateHappyBaldi();
		SpawnHallQuarter();
		if (Singleton<CoreGameManager>.Instance.lightsOut)
		{
			lanternMode.Initialize(ec);
			lanternMode.AddSource(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform, lanternStrength, lanternColor);
		}
		if (Singleton<CoreGameManager>.Instance.mirrorMode)
		{
			mirrorMode.Initialize();
		}
		originalColors = new Color[ec.levelSize.x, ec.levelSize.z];
	}

	public override void BeginPlay()
	{
		base.BeginPlay();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = 16f;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = 10f;
		Singleton<MusicManager>.Instance.PlayMidi("school", loop: true);
	}

	private void CreateHappyBaldi()
	{
		HappyBaldi happyBaldi = Object.Instantiate(happyBaldiPre, ec.transform);
		happyBaldi.Ec = ec;
		happyBaldi.transform.position = ec.spawnPoint + Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.forward * 15f;
		currentHappy = happyBaldi;
		quarter = currentHappy.GetComponentInChildren<Pickup>();
		quarter.gameObject.SetActive(value: false);
		happyBaldiMan = currentHappy.GetComponent<AudioManager>();
	}

	public override void CollectNotebook(Notebook notebook)
	{
		base.CollectNotebook(notebook);
		if (notebook.activity.GetType().Name == "NoActivity")
		{
			OpenNotebook();
		}
	}

	public override void CollectNotebooks(int count)
	{
		base.CollectNotebooks(count);
		if (ec.GetBaldi() != null && !Singleton<CoreGameManager>.Instance.hardMode)
		{
			ec.GetBaldi().GetAngry((float)(-count) * notebookAngerVal);
		}
		if (base.FoundNotebooks >= 2)
		{
			CorruptMath();
		}
		if (foundNotebooks < 2 || doorsUnlocked)
		{
			return;
		}
		foreach (ClassicSwingDoor allClassicDoor in ClassicSwingDoor.allClassicDoors)
		{
			allClassicDoor.Unlock();
		}
		doorsUnlocked = true;
	}

	public virtual void CorruptMath()
	{
		corruptMath = true;
	}

	protected override void AllNotebooks()
	{
		if (Singleton<PlayerFileManager>.Instance.flags[4])
		{
			Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audAllNotebooksNorm);
		}
		else
		{
			Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audAllNotebooks);
		}
		foreach (Elevator elevator in ec.elevators)
		{
			elevator.Open();
		}
		base.AllNotebooks();
	}

	public override void SpawnQuarter()
	{
		quarter.gameObject.SetActive(value: true);
		happyBaldiMan.FlushQueue(endCurrent: true);
		for (int i = 0; i < audQuarter.Length; i++)
		{
			happyBaldiMan.QueueAudio(audQuarter[i]);
		}
	}

	public override void ActivateSpoopMode()
	{
		base.ActivateSpoopMode();
		ec.SpawnNPCs();
		spoopMode = true;
		currentHappy.gameObject.SetActive(value: false);
		ambience.Initialize(ec);
		foreach (Elevator elevator in ec.elevators)
		{
			elevator.Close();
		}
	}

	protected override void ElevatorClosed(Elevator elevator)
	{
		base.ElevatorClosed(elevator);
		List<TileController> list = new List<TileController>();
		if (elevatorsClosed == 1)
		{
			foreach (TileController light in ec.lights)
			{
				if (light.lightStrength <= 1)
				{
					light.lightColor = Color.red;
					ec.SetLight(on: true, light);
				}
				else
				{
					list.Add(light);
				}
			}
			Shader.SetGlobalColor("_SkyboxColor", Color.red);
			Singleton<MusicManager>.Instance.SetSpeed(0.1f);
			StartCoroutine(LightChanger(list, on: true, 0.2f));
		}
		else if (elevatorsClosed == 2)
		{
			Singleton<MusicManager>.Instance.QueueFile(chaos1, loop: true);
			Singleton<MusicManager>.Instance.MidiPlayer.MPTK_Transpose = Random.Range(-24, -12);
		}
		else if (elevatorsClosed == 3)
		{
			Singleton<MusicManager>.Instance.QueueFile(chaos2, loop: true);
			if (!Singleton<PlayerFileManager>.Instance.reduceFlashing)
			{
				ec.standardDarkLevel = new Color(0.2f, 0f, 0f);
				ec.FlickerLights(val: true);
			}
			for (int i = 0; i < Singleton<MusicManager>.Instance.MidiPlayer.Channels.Length; i++)
			{
				Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(i, enable: false);
			}
		}
	}

	public override void LoadNextLevel()
	{
		StopAllCoroutines();
		AudioListener.pause = true;
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.disablePause = true;
		Singleton<MusicManager>.Instance.StopFile();
		Singleton<AchievementManager>.Instance.Set(Achievement.classicWon, status: true);
		if (ec.SurpassedRealTime <= 300f)
		{
			Singleton<AchievementManager>.Instance.Set(Achievement.speedy, status: true);
		}
		if (!Singleton<PlayerFileManager>.Instance.classicWon && !Singleton<PlayerFileManager>.Instance.CheatsActive)
		{
			Singleton<PlayerFileManager>.Instance.classicWon = true;
			Singleton<PlayerFileManager>.Instance.revealUnlock = true;
			Singleton<PlayerFileManager>.Instance.unlockString = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_UnlockNotif") + Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_MirrorMode");
			Singleton<PlayerFileManager>.Instance.Save();
		}
		if (secretAvailable && !Singleton<PlayerFileManager>.Instance.debugMode)
		{
			LoadSecretEnding();
			Object.Instantiate(winScreen).InitiateSelfDestruct();
			if (!Singleton<PlayerFileManager>.Instance.flags[1] && !Singleton<PlayerFileManager>.Instance.CheatsActive)
			{
				Singleton<PlayerFileManager>.Instance.flags[1] = true;
				Singleton<PlayerFileManager>.Instance.Save();
			}
		}
		else
		{
			Object.Instantiate(winScreen).Initialize();
			Singleton<GlobalCam>.Instance.FadeIn(UiTransition.Dither, 0.01666667f);
		}
		CheckForNullUnlock();
	}

	public void LoadSecretEnding()
	{
		Singleton<AchievementManager>.Instance.Set(Achievement.classicSecret, status: true);
		base.LoadNextLevel();
	}
}
