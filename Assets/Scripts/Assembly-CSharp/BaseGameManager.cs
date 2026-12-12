using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseGameManager : Singleton<BaseGameManager>
{
	protected delegate void SpecialManagerFunction(GameObject source);

	public static BaseGameManager currentManager;

	public bool spawnImmediately = true;

	public bool beginPlayImmediately;

	public bool spawnNpcsOnInit;

	protected int foundNotebooks;

	[SerializeField]
	protected EnvironmentController ec;

	public LevelObject levelObject;

	protected Activity lastActivity;

	protected SpecialManagerFunction[] specialManagerFunction = new SpecialManagerFunction[0];

	protected IEnumerator waitToExitSpawn;

	protected float previousTimeScale;

	protected float time;

	protected float notebookAngerVal = 1f;

	[SerializeField]
	protected int levelNo;

	[SerializeField]
	protected int defaultLives = 2;

	protected int elevatorsToClose;

	protected int elevatorsClosed;

	protected int problems;

	protected int correctProblems;

	protected int missedNotebooks;

	protected bool allNotebooksFound;

	protected bool playStarted;

	protected bool completeMapOnReady;

	protected bool generatorFinished;

	protected bool elevatorsNullified;

	protected bool forceCloseAllElevators;

	protected bool freezeAllElevators;

	public int CurrentLevel
	{
		get
		{
			return levelNo;
		}
		set
		{
			levelNo = value;
		}
	}

	public int NotebookTotal => ec.notebookTotal;

	public int FoundNotebooks => foundNotebooks;

	public EnvironmentController Ec
	{
		get
		{
			return ec;
		}
		set
		{
			ec = value;
		}
	}

	public float NotebookAngerVal => notebookAngerVal;

	protected void Start()
	{
	}

	protected virtual void OnEnable()
	{
		Baldi.OnBaldiSlap += BaldiSlapped;
	}

	protected virtual void OnDisable()
	{
		Baldi.OnBaldiSlap -= BaldiSlapped;
	}

	protected virtual void Update()
	{
		if (ec.Active)
		{
			time += Time.deltaTime * ec.EnvironmentTimeScale;
		}
	}

	protected void PrepareToLoad()
	{
		StopAllCoroutines();
		ec.ResetEvents();
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.readyToStart = false;
		Singleton<CoreGameManager>.Instance.disablePause = true;
	}

	public virtual void LoadNextLevel()
	{
		PrepareToLoad();
		Singleton<CoreGameManager>.Instance.PrepareForReload();
		Singleton<CoreGameManager>.Instance.SetLives(defaultLives);
		Singleton<CoreGameManager>.Instance.tripPlayed = false;
		Singleton<CoreGameManager>.Instance.PrepareForReload();
		Time.timeScale = 0f;
		Singleton<SubtitleManager>.Instance.DestroyAll();
		Singleton<CoreGameManager>.Instance.sceneObject = Singleton<CoreGameManager>.Instance.sceneObject.nextLevel;
		SceneManager.LoadSceneAsync("Game");
	}

	public virtual void RestartLevel()
	{
		PrepareToLoad();
		Singleton<CoreGameManager>.Instance.PrepareForReload();
		Singleton<CoreGameManager>.Instance.RestorePlayers();
		SceneManager.LoadSceneAsync("Game");
	}

	public virtual void EndGame(Transform player, Baldi baldi, bool fieldTrip)
	{
		Singleton<CoreGameManager>.Instance.EndGame(player, baldi, fieldTrip);
	}

	public virtual void CollectNotebook(Notebook notebook)
	{
		if (notebook.activity.GetType().Name == "NoActivity")
		{
			lastActivity = null;
		}
		CollectNotebooks(1);
		if (Singleton<PlayerFileManager>.Instance.chaosMode)
		{
			ec.SpawnNPCs();
			ec.RandomizeEvents(ec.EventsCount, 30f, 30f, 180f, new System.Random());
			ec.StartEventTimers();
		}
	}

	public virtual void CollectNotebooks(int count)
	{
		foundNotebooks += count;
		if (foundNotebooks >= ec.notebookTotal)
		{
			AllNotebooks();
		}
		if (ec.GetBaldi() != null)
		{
			AngerBaldi((float)count * notebookAngerVal);
		}
		else
		{
			missedNotebooks += count;
			notebookAngerVal = 1f;
		}
		Singleton<CoreGameManager>.Instance.GetHud(0).UpdateText(0, foundNotebooks + "/" + Mathf.Max(ec.notebookTotal, foundNotebooks) + " " + Singleton<LocalizationManager>.Instance.GetLocalizedText("Hud_Notebooks"));
	}

	public void PleaseBaldi(float time)
	{
		foreach (NPC npc in ec.Npcs)
		{
			if (npc.Character == Character.Baldi)
			{
				npc.GetComponent<Baldi>().Pause(time);
			}
		}
	}

	public virtual void AngerBaldi(float val)
	{
		foreach (NPC npc in ec.Npcs)
		{
			if (npc.Character == Character.Baldi)
			{
				npc.GetComponent<Baldi>().GetAngry(val);
			}
		}
	}

	public void AddNotebookTotal(int count)
	{
		ec.notebookTotal += count;
	}

	protected virtual void AllNotebooks()
	{
		if (allNotebooksFound)
		{
			return;
		}
		allNotebooksFound = true;
		ec.SetElevators(enable: true);
		elevatorsToClose = ec.elevators.Count - 1;
		foreach (Elevator elevator in ec.elevators)
		{
			if (ec.elevators.Count > 1)
			{
				elevator.PrepareToClose();
			}
			StartCoroutine(ReturnSpawnFinal(elevator));
		}
	}

	public virtual void CallSpecialManagerFunction(int val, GameObject source)
	{
		if (val < specialManagerFunction.Length)
		{
			specialManagerFunction[val](source);
		}
	}

	public virtual void Initialize()
	{
		Singleton<CoreGameManager>.Instance.SpawnPlayers(ec);
		ec.AssignPlayers();
		ApplyMap(ec.map);
		if (completeMapOnReady)
		{
			ec.map.CompleteMap();
		}
		generatorFinished = true;
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			ec.map.AddArrow(Singleton<CoreGameManager>.Instance.GetPlayer(i).transform, Color.white);
		}
		CollectNotebooks(0);
		GC.Collect();
		if (ec.elevators.Count > 0)
		{
			for (int j = 0; j < ec.elevators.Count; j++)
			{
				if (ec.elevators[j].IsSpawn)
				{
					waitToExitSpawn = WaitToExitSpawn(ec.elevators[j].ColliderGroup);
					StartCoroutine(waitToExitSpawn);
					break;
				}
			}
		}
		Singleton<CoreGameManager>.Instance.ResetCameras();
		Singleton<CoreGameManager>.Instance.ResetShaders();
		Singleton<CoreGameManager>.Instance.readyToStart = true;
		if (beginPlayImmediately)
		{
			BeginPlay();
		}
		if (spawnNpcsOnInit)
		{
			ec.SpawnNPCs();
		}
	}

	public void ApplyMap(Map map)
	{
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(i);
			map.targets.Add(player.transform);
		}
		foreach (Notebook notebook in ec.notebooks)
		{
			notebook.icon = UnityEngine.Object.Instantiate(notebook.iconPre, map.tiles[IntVector2.GetGridPosition(notebook.transform.position).x, IntVector2.GetGridPosition(notebook.transform.position).z].transform);
		}
		foreach (Pickup item in ec.items)
		{
			item.icon = UnityEngine.Object.Instantiate(item.iconPre, map.tiles[IntVector2.GetGridPosition(item.transform.position).x, IntVector2.GetGridPosition(item.transform.position).z].transform);
		}
	}

	public virtual void ActivityCompleted(bool correct, Activity activity)
	{
		problems++;
		if (correct)
		{
			correctProblems++;
		}
		lastActivity = activity;
	}

	public virtual void BeginPlay()
	{
		Time.timeScale = 1f;
		Singleton<CoreGameManager>.Instance.BackupPlayers();
		Singleton<CoreGameManager>.Instance.disablePause = false;
		Singleton<InputManager>.Instance.ActivateActionSet("InGame");
		Singleton<CoreGameManager>.Instance.PlayBegins();
		ec.Active = true;
		playStarted = true;
		AudioListener.pause = false;
		if (Singleton<CoreGameManager>.Instance.loadScreen != null)
		{
			Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
			UnityEngine.Object.Destroy(Singleton<CoreGameManager>.Instance.loadScreen);
		}
	}

	public virtual void BaldiSlapped(Baldi baldi)
	{
	}

	public virtual void BeginSpoopMode()
	{
	}

	protected IEnumerator WaitToExitSpawn(ColliderGroup group)
	{
		yield return new WaitForSeconds(1f);
		while (group.HasPlayer)
		{
			yield return null;
		}
		ExitedSpawn();
	}

	protected virtual void ExitedSpawn()
	{
		ec.SetElevators(enable: false);
		if (spawnImmediately)
		{
			ec.SpawnNPCs();
		}
	}

	protected IEnumerator ReturnSpawnFinal(Elevator elevator)
	{
		while ((!elevator.ColliderGroup.HasPlayer && elevatorsToClose > 0 && !forceCloseAllElevators) || freezeAllElevators)
		{
			yield return null;
		}
		if (elevatorsToClose > 0)
		{
			elevator.Door.Shut();
			elevator.ColliderGroup.Enable(enable: false);
			elevator.Close();
			elevatorsToClose--;
			elevatorsClosed++;
			ec.MakeNoise(elevator.transform.position + elevator.dir.ToVector3() * 10f, 31);
			ElevatorClosed(elevator);
		}
		else
		{
			elevator.InsideCollider.Enable(enable: true);
			StartCoroutine(EnterExit(elevator.InsideCollider));
		}
		if (elevatorsToClose > 0 || elevatorsNullified)
		{
			yield break;
		}
		foreach (Elevator elevator2 in ec.elevators)
		{
			if (elevator2.IsOpen)
			{
				elevator2.PrepareForExit();
			}
		}
	}

	protected virtual void ElevatorClosed(Elevator elevator)
	{
	}

	protected IEnumerator EnterExit(ColliderGroup group)
	{
		while (!group.HasPlayer)
		{
			yield return null;
		}
		LoadNextLevel();
	}

	public void CompleteMapOnReady()
	{
		if (!generatorFinished)
		{
			completeMapOnReady = true;
		}
		else
		{
			ec.map.CompleteMap();
		}
	}
}
