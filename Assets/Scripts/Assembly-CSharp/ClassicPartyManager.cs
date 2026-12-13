using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassicPartyManager : ClassicBaseManager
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

	public ClassicPartyWin winScreen;

	private AudioManager happyBaldiMan;

	[SerializeField]
	private SoundObject[] audQuarter = new SoundObject[4];

	[SerializeField]
	private SoundObject audAllNotebooks;

	[SerializeField]
	private SoundObject audAllNotebooksNorm;

	[SerializeField]
	private SoundObject audBlow;

	[SerializeField]
	private LoopingSoundObject chaos1;

	[SerializeField]
	private LoopingSoundObject chaos2;

	[SerializeField]
	private LoopingSoundObject glitchAmbience;

	private Pickup quarter;

	[SerializeField]
	private WeightedItemObject[] potentialPrizeItems = new WeightedItemObject[0];

	[SerializeField]
	private GameObject[] surpriseCharacters = new GameObject[0];

	[SerializeField]
	private GameObject elevator;

	[SerializeField]
	private GameObject surprise;

	[SerializeField]
	private GameObject covers;

	[SerializeField]
	private GameObject secretNull;

	[SerializeField]
	private GameObject angryNull;

	[SerializeField]
	private GameObject surpriseColliders;

	[SerializeField]
	private GameObject secretBaldi;

	[SerializeField]
	private ClassicSpoopBalloon spoopBalloonPre;

	[SerializeField]
	private List<Vector3> spoopSpawns = new List<Vector3>();

	[SerializeField]
	private Sprite presentSprite;

	public float speakerDelay = 0.05f;

	public int speakerCount = 18;

	private int blueVal;

	private int purpleVal;

	private int greenVal;

	private int orangeVal;

	public bool doorsUnlocked;

	public bool elevatorReady;

	private bool infiniteStamina;

	[SerializeField]
	private EnvironmentController ecPre;

	private EnvironmentController endingEc;

	[SerializeField]
	private LevelBuilder loaderPre;

	private LevelBuilder lb;

	[SerializeField]
	private LevelAsset levelAsset;

	private Color standardDarkLevel;

	public Balloon blueBalloon;

	public Balloon greenBalloon;

	public Balloon orangeBalloon;

	public Balloon purpleBalloon;

	private MovementModifier moveMod = new MovementModifier(Vector3.zero, 1f);

	private float corruptionPercent;

	[SerializeField]
	private int objectsToDestroy = 1024;

	[SerializeField]
	private int spoopLimit = 10000;

	private int objectsDestroyed;

	private int spoopTotal;

	private bool endingActivated;

	private bool endingReached;

	public override void Initialize()
	{
		base.Initialize();
		CreateHappyBaldi();
		SpawnHallQuarter();
		Singleton<CoreGameManager>.Instance.environmentToSpawn = ec;
		endingEc = Object.Instantiate(ecPre);
		lb = Object.Instantiate(loaderPre);
		lb.levelAsset = levelAsset;
		lb.Ec = endingEc;
		lb.UpdateLighting = false;
		lb.StartGenerate();
		standardDarkLevel = ec.standardDarkLevel;
		StartCoroutine(WaitForGenerator(lb));
		Singleton<CoreGameManager>.Instance.readyToStart = false;
		List<Vector3> list = new List<Vector3>();
		List<Transform> list2 = new List<Transform>();
		foreach (Pickup item in ec.items)
		{
			item.itemSprite.sprite = presentSprite;
			list2.Add(item.transform);
			list.Add(item.transform.position);
		}
		while (list.Count > 0 && list2.Count > 0)
		{
			int index = Random.Range(0, list2.Count);
			int index2 = Random.Range(0, list.Count);
			list2[index].position = list[index2];
			list2.RemoveAt(index);
			list.RemoveAt(index2);
		}
		originalColors = new Color[ec.levelSize.x, ec.levelSize.z];
		if (Singleton<CoreGameManager>.Instance.lightsOut)
		{
			lanternMode.Initialize(ec);
			lanternMode.AddSource(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform, lanternStrength, lanternColor);
		}
		if (Singleton<CoreGameManager>.Instance.mirrorMode)
		{
			mirrorMode.Initialize();
		}
		ec.TileFromPos(new IntVector2(13, 33)).permanentLight = true;
	}

	protected override void Update()
	{
		base.Update();
		if (infiniteStamina)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.stamina = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.staminaMax * 2f;
		}
	}

	protected IEnumerator WaitForGenerator(LevelBuilder lb)
	{
		while (lb.levelInProgress && !lb.levelCreated)
		{
			yield return null;
		}
		List<RoomController> list = new List<RoomController>();
		foreach (RoomController room in endingEc.rooms)
		{
			if (room.category == RoomCategory.Class || room.category == RoomCategory.Office)
			{
				list.Add(room);
			}
		}
		while (blueVal + purpleVal + greenVal + orangeVal < 10)
		{
			blueVal = Random.Range(0, 10);
			purpleVal = Random.Range(0, 10);
			greenVal = Random.Range(0, 10);
			orangeVal = Random.Range(0, 10);
		}
		PartyPuzzle.blueVal = blueVal;
		PartyPuzzle.purpleVal = purpleVal;
		PartyPuzzle.greenVal = greenVal;
		PartyPuzzle.orangeVal = orangeVal;
		for (int i = 0; i < blueVal; i++)
		{
			RoomController roomController = list[Random.Range(0, list.Count)];
			Balloon balloon = Object.Instantiate(blueBalloon, roomController.transform);
			balloon.transform.position = endingEc.RealRoomMid(roomController);
			balloon.minX = endingEc.RealRoomMin(roomController).x;
			balloon.maxX = endingEc.RealRoomMax(roomController).x;
			balloon.minZ = endingEc.RealRoomMin(roomController).z;
			balloon.maxZ = endingEc.RealRoomMax(roomController).z;
		}
		for (int j = 0; j < purpleVal; j++)
		{
			RoomController roomController = list[Random.Range(0, list.Count)];
			Balloon balloon2 = Object.Instantiate(purpleBalloon, roomController.transform);
			balloon2.transform.position = endingEc.RealRoomMid(roomController);
			balloon2.minX = endingEc.RealRoomMin(roomController).x;
			balloon2.maxX = endingEc.RealRoomMax(roomController).x;
			balloon2.minZ = endingEc.RealRoomMin(roomController).z;
			balloon2.maxZ = endingEc.RealRoomMax(roomController).z;
		}
		for (int k = 0; k < greenVal; k++)
		{
			RoomController roomController = list[Random.Range(0, list.Count)];
			Balloon balloon3 = Object.Instantiate(greenBalloon, roomController.transform);
			balloon3.transform.position = endingEc.RealRoomMid(roomController);
			balloon3.minX = endingEc.RealRoomMin(roomController).x;
			balloon3.maxX = endingEc.RealRoomMax(roomController).x;
			balloon3.minZ = endingEc.RealRoomMin(roomController).z;
			balloon3.maxZ = endingEc.RealRoomMax(roomController).z;
		}
		for (int l = 0; l < orangeVal; l++)
		{
			RoomController roomController = list[Random.Range(0, list.Count)];
			Balloon balloon4 = Object.Instantiate(orangeBalloon, roomController.transform);
			balloon4.transform.position = endingEc.RealRoomMid(roomController);
			balloon4.minX = endingEc.RealRoomMin(roomController).x;
			balloon4.maxX = endingEc.RealRoomMax(roomController).x;
			balloon4.minZ = endingEc.RealRoomMin(roomController).z;
			balloon4.maxZ = endingEc.RealRoomMax(roomController).z;
		}
		endingEc.transform.position += Vector3.up * 30f;
		endingEc.gameObject.SetActive(value: false);
		Singleton<CoreGameManager>.Instance.readyToStart = true;
		BeginPlay();
	}

	public override void BeginPlay()
	{
		base.BeginPlay();
		AddNotebookTotal(-2);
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
		Pickup pickup = quarter;
		WeightedSelection<ItemObject>[] items = potentialPrizeItems;
		pickup.item = WeightedSelection<ItemObject>.RandomSelection(items);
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
		if (allNotebooksFound)
		{
			return;
		}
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
			if (elevator.dir != Direction.South)
			{
				elevator.Open();
			}
		}
		allNotebooksFound = true;
		ec.SetElevators(enable: true);
		elevatorsToClose = ec.elevators.Count - 1;
		foreach (Elevator elevator2 in ec.elevators)
		{
			if (elevator2.dir != Direction.South)
			{
				if (ec.elevators.Count > 1)
				{
					elevator2.PrepareToClose();
				}
				StartCoroutine(ReturnSpawnFinal(elevator2));
			}
		}
	}

	public override void SpawnQuarter()
	{
		quarter.gameObject.SetActive(value: true);
		happyBaldiMan.FlushQueue(endCurrent: true);
		StartCoroutine(PresentSpriteDelay());
		for (int i = 0; i < audQuarter.Length; i++)
		{
			happyBaldiMan.QueueAudio(audQuarter[i]);
		}
	}

	private IEnumerator PresentSpriteDelay()
	{
		yield return null;
		quarter.itemSprite.sprite = presentSprite;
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
		else
		{
			if (elevatorsClosed != 3)
			{
				return;
			}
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
			foreach (Elevator elevator2 in ec.elevators)
			{
				if (elevator2.dir == Direction.South)
				{
					elevator2.Open();
					elevator2.PrepareToClose();
					StartCoroutine(ReturnSpawnFinal(elevator2));
				}
			}
		}
	}

	public override void LoadNextLevel()
	{
		elevator.transform.position += Vector3.up * -30f;
		surprise.SetActive(value: true);
		ec.standardDarkLevel = standardDarkLevel;
		ec.FlickerLights(val: false);
		foreach (TileController light in ec.lights)
		{
			light.lightColor = originalColors[light.position.x, light.position.z];
			ec.SetLight(on: true, light);
		}
		Shader.SetGlobalColor("_SkyboxColor", Color.white);
		Singleton<MusicManager>.Instance.StopFile();
		Singleton<MusicManager>.Instance.PlayMidi("DanceV0_5", loop: true);
		while (ec.Npcs.Count > 0)
		{
			ec.Npcs[0].Despawn();
		}
		Singleton<AchievementManager>.Instance.Set(Achievement.partyWon, status: true);
		if (ec.SurpassedRealTime <= 300f)
		{
			Singleton<AchievementManager>.Instance.Set(Achievement.speedy, status: true);
		}
		if (!Singleton<PlayerFileManager>.Instance.partyWon && !Singleton<PlayerFileManager>.Instance.CheatsActive)
		{
			Singleton<PlayerFileManager>.Instance.partyWon = true;
			Singleton<PlayerFileManager>.Instance.revealUnlock = true;
			Singleton<PlayerFileManager>.Instance.unlockString = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_UnlockNotif") + Singleton<LocalizationManager>.Instance.GetLocalizedText("But_LightsOut");
			Singleton<PlayerFileManager>.Instance.Save();
		}
		CheckForNullUnlock();
		elevatorReady = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && elevatorReady)
		{
			PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(0);
			moveMod.movementMultiplier = 0f;
			player.plm.am.moveMods.Add(moveMod);
			player.transform.position = elevator.transform.position;
			StartCoroutine(Lifter(5f, player));
			elevatorReady = false;
			player.itm.disabled = true;
		}
	}

	private IEnumerator Lifter(float pos, PlayerManager player)
	{
		while (pos < 35f)
		{
			pos += Time.deltaTime * 10f;
			if (pos > 35f)
			{
				pos = 35f;
			}
			Vector3 position = elevator.transform.position;
			position.y = pos - 35f;
			elevator.transform.position = position;
			player.plm.height = pos;
			yield return null;
		}
	}

	public void CandleClicked()
	{
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.am.moveMods.Remove(moveMod);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).ec = endingEc;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.disabled = false;
		endingEc.gameObject.SetActive(value: true);
		covers.SetActive(value: false);
		ec.SetLight(on: false, ec.TileFromPos(new IntVector2(13, 33)));
		infiniteStamina = true;
		GameObject[] array = surpriseCharacters;
		foreach (GameObject gameObject in array)
		{
			float y = gameObject.transform.position.y;
			gameObject.AddComponent<Balloon>().Initialize(endingEc.rooms[1]);
			gameObject.transform.position = new Vector3(gameObject.transform.position.x, y, gameObject.transform.position.z);
			gameObject.transform.position += Vector3.up * 35f;
			gameObject.gameObject.layer = 0;
		}
		surpriseColliders.SetActive(value: false);
		Singleton<MusicManager>.Instance.StopMidi();
		Singleton<MusicManager>.Instance.SetCorruption(val: true);
		gameFinished = true;
		spoopMode = false;
		corruptMath = false;
		Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audBlow);
		Singleton<MusicManager>.Instance.QueueFile(glitchAmbience, loop: true);
		if (!Singleton<PlayerFileManager>.Instance.debugMode)
		{
			if (!Singleton<PlayerFileManager>.Instance.flags[4])
			{
				secretNull.SetActive(value: true);
			}
			else
			{
				secretBaldi.SetActive(value: true);
			}
		}
	}

	public void LoadSecretEnding()
	{
		base.LoadNextLevel();
	}

	public void EndingTriggerEntered()
	{
		if (!endingActivated)
		{
			endingActivated = true;
			StartCoroutine(SpoopSpawner(4f, 0.05f));
			Singleton<CoreGameManager>.Instance.GetPlayer(0).Am.moveMods.Add(moveMod);
			moveMod.movementMultiplier = 1f;
			if (!Singleton<PlayerFileManager>.Instance.flags[4] && !Singleton<PlayerFileManager>.Instance.debugMode)
			{
				secretNull.gameObject.SetActive(value: false);
				angryNull.gameObject.SetActive(value: true);
			}
		}
	}

	private IEnumerator SpoopSpawner(float initialTime, float timeDecrease)
	{
		float time = initialTime;
		int count = 0;
		while (true)
		{
			if (time > 0f)
			{
				time -= Time.deltaTime;
				yield return null;
				continue;
			}
			count++;
			time = initialTime - (float)count * timeDecrease;
			if (ClassicSpoopBalloon.count < 128)
			{
				SpawnSpoop();
			}
			yield return null;
		}
	}

	private void SpawnSpoop()
	{
		ClassicSpoopBalloon classicSpoopBalloon = Object.Instantiate(spoopBalloonPre, endingEc.transform);
		classicSpoopBalloon.transform.position = spoopSpawns[Random.Range(0, spoopSpawns.Count)];
		classicSpoopBalloon.cpm = this;
		moveMod.movementMultiplier = Mathf.Max(ClassicSpoopBalloon.count / 16, 1);
		spoopTotal++;
		if (spoopTotal > spoopLimit)
		{
			End();
		}
	}

	public void Corrupt(float percent)
	{
		corruptionPercent = Mathf.Min(corruptionPercent + percent, 1f);
		Shader.SetGlobalInt("_ColorGlitching", 1);
		Shader.SetGlobalInt("_ColorGlitchVal", Random.Range(0, 4096));
		Shader.SetGlobalFloat("_ColorGlitchPercent", corruptionPercent);
		Shader.SetGlobalInt("_SpriteColorGlitching", 1);
		Shader.SetGlobalInt("_SpriteColorGlitchVal", Random.Range(0, 4096));
	}

	public void ObjectDestroyed(int count)
	{
		objectsDestroyed += count;
		if (objectsDestroyed >= objectsToDestroy)
		{
			_ = endingReached;
		}
	}

	private void End()
	{
		endingReached = true;
		StopAllCoroutines();
		AudioListener.pause = true;
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.disablePause = true;
		Singleton<MusicManager>.Instance.StopFile();
		Object.Instantiate(winScreen).Initialize();
	}
}
