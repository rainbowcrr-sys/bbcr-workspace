using System.Collections;
using System.Collections.Generic;
using MidiPlayerTK;
using UnityEngine;

public class ClassicNullManager : ClassicBaseManager
{
	private TimeScaleModifier environmentModifier = new TimeScaleModifier();

	private NullNPC nullNpc;

	[SerializeField]
	private NullProjectile[] projectilePre = new NullProjectile[0];

	[SerializeField]
	private NullBlocker[] blockerPre = new NullBlocker[0];

	private NullProjectile currentProjectile;

	[SerializeField]
	private NullCanvas nullCanvasPre;

	private NullCanvas nullCanvas;

	private List<TileController> blockableTiles = new List<TileController>();

	private List<TileController> potentialProjectileTiles = new List<TileController>();

	[SerializeField]
	private SoundObject audRun;

	[SerializeField]
	private float projectileSpawnRate = 10f;

	[SerializeField]
	private float initMusicSpeed = 0.8f;

	[SerializeField]
	private float musicSpeedInc = 0.1f;

	private float projectileSpawnTime;

	[SerializeField]
	private IntVector2[] initProjectileSpawns = new IntVector2[0];

	private List<NullProjectile> initProjectiles = new List<NullProjectile>();

	private Elevator finalElevator;

	private TileController finalElevatorTargetTile;

	private float glitchVal;

	private int health = 10;

	public bool doorsUnlocked;

	private bool bossActive;

	private bool prebossActive;

	private bool nullRushing;

	private bool initialSpawned;

	private bool holdBeat;

	public NullProjectile CurrentProjectile => currentProjectile;

	protected override void AwakeFunction()
	{
		base.AwakeFunction();
		specialManagerFunction = new SpecialManagerFunction[1];
		specialManagerFunction[0] = NullHit;
		elevatorsNullified = true;
	}

	public override void Initialize()
	{
		base.Initialize();
		SpawnHallQuarter();
		originalColors = new Color[ec.levelSize.x, ec.levelSize.z];
		potentialProjectileTiles = new List<TileController>(ec.mainHall.AllTilesNoGarbage(includeOffLimits: false, includeWithObjects: false));
		foreach (Elevator elevator in ec.elevators)
		{
			elevator.Close();
		}
	}

	public override void BeginPlay()
	{
		base.BeginPlay();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = 16f;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = 10f;
		bool flag = false;
		foreach (TileController newTile in ec.mainHall.GetNewTileList())
		{
			flag = true;
			if (newTile.AllOpenNavDirections.Count < 3 || newTile.open)
			{
				continue;
			}
			foreach (Direction allOpenNavDirection in newTile.AllOpenNavDirections)
			{
				if (ec.TileFromPos(newTile.position + allOpenNavDirection.ToIntVector2()).room != newTile.room || ec.TileFromPos(newTile.position + allOpenNavDirection.ToIntVector2()).offLimits)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				blockableTiles.Add(newTile);
			}
		}
	}

	protected override void Update()
	{
		base.Update();
		projectileSpawnTime -= Time.deltaTime;
		if (projectileSpawnTime <= 0f)
		{
			projectileSpawnTime = projectileSpawnRate - (float)((10 - health) / 2);
			if (bossActive)
			{
				SpawnBlocker();
			}
		}
		if (bossActive)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.stamina = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.staminaMax * 2f;
			Singleton<MusicManager>.Instance.ReservedPlayer.MPTK_ChannelVolumeSet(9, Mathf.Clamp(1f - (Vector3.Distance(ec.GetBaldi().transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position) - 75f) / 150f, 0f, 1f));
			ec.MakeNoise(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position, 127);
		}
		if (!prebossActive)
		{
			return;
		}
		if (!nullRushing)
		{
			if (ec.NavigableDistance(ec.TileFromPos(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position), finalElevatorTargetTile, PathType.Nav) < 10)
			{
				nullNpc.Navigator.passableObstacles.Clear();
				ec.GetBaldi().Navigator.FindPathAvoid(finalElevatorTargetTile.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
				ec.GetBaldi().Navigator.SetSpeed(200f);
				nullNpc.HideSprite(val: false);
				nullRushing = true;
			}
		}
		else if (!nullNpc.Navigator.HasDestination)
		{
			freezeAllElevators = false;
			forceCloseAllElevators = true;
			prebossActive = false;
			nullRushing = false;
			holdBeat = true;
			nullNpc.StartBossIntro();
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MusicManager.OnMidiEvent += MidiEvent;
		MusicManager.OnMidiTransitionComplete += MidiTransitionComplete;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MusicManager.OnMidiEvent -= MidiEvent;
		MusicManager.OnMidiTransitionComplete -= MidiTransitionComplete;
	}

	private void MidiEvent(MPTKEvent midiEvent)
	{
		if (bossActive && !holdBeat && midiEvent.Command == MPTKCommand.MetaEvent && midiEvent.Meta == MPTKMeta.TextEvent)
		{
			if (glitchVal <= 0f)
			{
				StartCoroutine(UnGlitch());
			}
			glitchVal = 1f;
			Shader.SetGlobalFloat("_VertexGlitchSeed", Random.Range(0f, 1000f));
			Shader.SetGlobalFloat("_VertexGlitchIntensity", glitchVal * 3f);
			Shader.SetGlobalFloat("_TileVertexGlitchSeed", Random.Range(0f, 1000f));
			Shader.SetGlobalFloat("_TileVertexGlitchIntensity", glitchVal * 3f);
		}
	}

	public override void BaldiSlapped(Baldi baldi)
	{
		base.BaldiSlapped(baldi);
		_ = bossActive;
	}

	private IEnumerator UnGlitch()
	{
		yield return null;
		while (glitchVal > 0f)
		{
			glitchVal -= Time.deltaTime * 4f;
			Shader.SetGlobalFloat("_VertexGlitchIntensity", glitchVal * 3f);
			Shader.SetGlobalFloat("_TileVertexGlitchIntensity", glitchVal * 3f);
			yield return null;
		}
		glitchVal = 0f;
		Shader.SetGlobalFloat("_VertexGlitchIntensity", 0f);
		Shader.SetGlobalFloat("_TileVertexGlitchIntensity", 0f);
	}

	protected override void ExitedSpawn()
	{
		base.ExitedSpawn();
		nullNpc = base.Ec.GetBaldi().GetComponent<NullNPC>();
	}

	private void SpawnInitialProjectiles()
	{
		if (!initialSpawned)
		{
			initProjectiles = new List<NullProjectile>();
			for (int i = 0; i < initProjectileSpawns.Length; i++)
			{
				initProjectiles.Add(null);
			}
			initialSpawned = true;
		}
		for (int j = 0; j < initProjectileSpawns.Length; j++)
		{
			if (initProjectiles[j] == null)
			{
				NullProjectile nullProjectile = Object.Instantiate(projectilePre[Random.Range(0, projectilePre.Length)], ec.TileFromPos(initProjectileSpawns[j]).transform);
				nullProjectile.transform.localPosition = Vector3.up * 5f;
				nullProjectile.Initialize(this);
				initProjectiles[j] = nullProjectile;
			}
		}
	}

	private void SpawnProjectile()
	{
		int index = Random.Range(0, potentialProjectileTiles.Count);
		NullProjectile nullProjectile = Object.Instantiate(projectilePre[Random.Range(0, projectilePre.Length)], potentialProjectileTiles[index].transform);
		nullProjectile.transform.localPosition = Vector3.up * 5f;
		nullProjectile.Initialize(this);
		potentialProjectileTiles.RemoveAt(index);
	}

	public void PickupProjectile(NullProjectile projectile)
	{
		currentProjectile = projectile;
	}

	public void DropProjectile()
	{
		currentProjectile = null;
	}

	private void SpawnBlocker()
	{
		if (blockableTiles.Count > 0 && Random.Range(0, Mathf.FloorToInt(health / 3)) == 0)
		{
			TileController tileController = blockableTiles[Random.Range(0, blockableTiles.Count)];
			Object.Instantiate(blockerPre[Random.Range(0, blockerPre.Length)], tileController.transform).Init(tileController, this);
			blockableTiles.Remove(tileController);
		}
	}

	public void BlockerDespawned(TileController tile)
	{
		blockableTiles.Add(tile);
	}

	public override void CollectNotebook(Notebook notebook)
	{
		if (Singleton<PlayerFileManager>.Instance.flags[1] && Singleton<PlayerFileManager>.Instance.flags[2] && Singleton<PlayerFileManager>.Instance.flags[3] && !Singleton<PlayerFileManager>.Instance.debugMode)
		{
			base.CollectNotebook(notebook);
		}
		else
		{
			notebook.Hide(hide: false);
		}
		if (notebook.activity.GetType().Name == "NoActivity")
		{
			OpenNotebook();
			NullNPC.timeSinceExcitingThing = 0f;
		}
		ec.MakeNoise(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position, 126);
	}

	public override void CollectNotebooks(int count)
	{
		base.CollectNotebooks(count);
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

	protected override void AllNotebooks()
	{
		foreach (Elevator elevator in ec.elevators)
		{
			elevator.Open();
		}
		base.AllNotebooks();
		elevatorsToClose = 3;
	}

	protected override void ElevatorClosed(Elevator elevator)
	{
		base.ElevatorClosed(elevator);
		List<Elevator> list = new List<Elevator>();
		list.AddRange(ec.elevators);
		for (int i = 0; i < list.Count; i++)
		{
			if (!list[i].IsOpen)
			{
				list.RemoveAt(i);
				i--;
			}
		}
		if (list.Count > 0)
		{
			int index = Random.Range(0, list.Count);
			ec.MakeNoise(list[index].transform.position + list[index].dir.ToVector3() * 10f, 31);
		}
		if (elevatorsClosed == 1 || elevatorsClosed == 2)
		{
			return;
		}
		if (elevatorsClosed == 3)
		{
			int index2 = Random.Range(0, list.Count);
			nullNpc.controlOverride = true;
			nullNpc.SetSlideMode(val: true);
			nullNpc.GetAngry(100f);
			freezeAllElevators = true;
			finalElevator = list[index2];
			nullNpc.Navigator.passableObstacles.Clear();
			nullNpc.Navigator.FindPathAvoid(new Vector3(195f, 0f, 215f), Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
			if (nullNpc.Navigator.NewListOfDestinationPoints().Count < 5)
			{
				nullNpc.Navigator.FindPath(nullNpc.transform.position, new Vector3(195f, 0f, 215f));
			}
			nullNpc.HideSprite(val: true);
			finalElevatorTargetTile = ec.TileFromPos(list[index2].transform.position + list[index2].dir.ToVector3() * 10f);
			prebossActive = true;
			elevatorsToClose++;
		}
		else if (elevatorsClosed == 4)
		{
			nullNpc.SetSlideMode(val: true);
			nullNpc.Pause(999999f);
			SpawnInitialProjectiles();
			Singleton<MusicManager>.Instance.PlayMidi("BossIntro", loop: true);
			Singleton<MusicManager>.Instance.QueueMidi("BossLoop", emptyQueue: true);
			Singleton<MusicManager>.Instance.SetSpeed(initMusicSpeed);
			Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.disabled = true;
			Singleton<CoreGameManager>.Instance.GetHud(0).Hide(val: true);
			if (!Singleton<PlayerFileManager>.Instance.bossSeen)
			{
				Singleton<PlayerFileManager>.Instance.bossSeen = true;
				Singleton<PlayerFileManager>.Instance.Save();
			}
		}
	}

	private void MidiTransitionComplete()
	{
		holdBeat = false;
		nullNpc.CancelTimer();
		nullNpc.controlOverride = false;
	}

	private void NullHit(GameObject source)
	{
		health--;
		if (!bossActive)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed + 5f;
			nullNpc.GetAngry(-103f);
			Singleton<MusicManager>.Instance.bossTransitionWaiting = true;
			bossActive = true;
			StartCoroutine(AngerGlitch());
			foreach (NullProjectile initProjectile in initProjectiles)
			{
				if (initProjectile != null)
				{
					Object.Destroy(initProjectile.gameObject);
				}
			}
			initProjectiles.Clear();
			initProjectiles = new List<NullProjectile>();
		}
		else
		{
			Singleton<MusicManager>.Instance.SetSpeed(initMusicSpeed + (float)(9 - health) * musicSpeedInc);
		}
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed + 4f;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed;
		for (int i = 0; i < Mathf.FloorToInt((health - 1) / 3); i++)
		{
			SpawnProjectile();
		}
		if (health == 1)
		{
			Singleton<MusicManager>.Instance.HangMidi(stop: true, keepDrums: true);
		}
		if (health <= 0)
		{
			LoadNextLevel();
		}
	}

	private IEnumerator AngerGlitch()
	{
		float time = 9.5f;
		float glitchRate = 0.5f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		time = 0f;
		Shader.SetGlobalInt("_ColorGlitching", 1);
		Shader.SetGlobalInt("_SpriteColorGlitching", 1);
		while (time < 3f)
		{
			time = (Singleton<PlayerFileManager>.Instance.flags[4] ? (time + Time.deltaTime / 2f) : (time + Time.deltaTime));
			Shader.SetGlobalFloat("_VertexGlitchSeed", Random.Range(0f, 1000f));
			Shader.SetGlobalFloat("_TileVertexGlitchSeed", Random.Range(0f, 1000f));
			Singleton<InputManager>.Instance.Rumble(time / 6f, 0.05f);
			if (!Singleton<PlayerFileManager>.Instance.reduceFlashing)
			{
				glitchRate -= Time.unscaledDeltaTime;
				Shader.SetGlobalFloat("_VertexGlitchIntensity", Mathf.Pow(time, 2f));
				Shader.SetGlobalFloat("_TileVertexGlitchIntensity", Mathf.Pow(time, 2f));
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
		Shader.SetGlobalFloat("_VertexGlitchIntensity", 0f);
		Shader.SetGlobalFloat("_TileVertexGlitchIntensity", 0f);
		Shader.SetGlobalInt("_ColorGlitching", 0);
		Shader.SetGlobalInt("_SpriteColorGlitching", 0);
	}

	public override void LoadNextLevel()
	{
		base.LoadNextLevel();
		NullNPC.active = false;
		bossActive = false;
		Singleton<AchievementManager>.Instance.Set(Achievement.glitchWon, status: true);
		if (!Singleton<PlayerFileManager>.Instance.glitchWon && !Singleton<PlayerFileManager>.Instance.CheatsActive)
		{
			Singleton<PlayerFileManager>.Instance.glitchWon = true;
			Singleton<PlayerFileManager>.Instance.Save();
		}
		Singleton<MusicManager>.Instance.KillMidi();
	}

	public override void EndGame(Transform player, Baldi baldi, bool fieldTrip)
	{
		base.EndGame(player, baldi, fieldTrip);
		StopAllCoroutines();
	}

	private IEnumerator SlowMusic()
	{
		float time = 5f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			environmentModifier.npcTimeScale = time / 5f;
			Singleton<MusicManager>.Instance.SetSpeed(Mathf.Max(time / 5f, 0.1f));
			yield return null;
		}
		Singleton<MusicManager>.Instance.StopMidi();
	}

	private IEnumerator SpeedUp()
	{
		ec.AddTimeScale(environmentModifier);
		float time = 5f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			environmentModifier.npcTimeScale = time / 5f;
			Singleton<MusicManager>.Instance.SetSpeed(Mathf.Max(time / 5f, 0.1f));
			yield return null;
		}
		environmentModifier.npcTimeScale = 0f;
		Singleton<MusicManager>.Instance.StopMidi();
		time = 3f;
		bool runPlayed = false;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			if (time < 1f && !runPlayed)
			{
				runPlayed = true;
				Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audRun);
			}
			yield return null;
		}
		time = 1f;
		float initialSpeed = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed;
		ec.GetBaldi().GetAngry(38f);
		while (time > 0f)
		{
			time -= Time.deltaTime;
			environmentModifier.npcTimeScale = 1f - time;
			Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = initialSpeed + (1f - time) * 50f;
			Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = initialSpeed + (1f - time) * 50f;
			yield return null;
		}
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = initialSpeed + 80f;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = initialSpeed + 80f;
		environmentModifier.npcTimeScale = 1f;
	}

	public void Hide()
	{
	}
}
