using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArtsAndCrafters : NPC
{
	[SerializeField]
	private SpriteRenderer visibleRenderer;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audIntro;

	[SerializeField]
	private SoundObject audLoop;

	[SerializeField]
	private Sprite angrySprite;

	[SerializeField]
	private Transform[] echo = new Transform[0];

	private Transform target;

	[SerializeField]
	private float minSightTime = 1f;

	[SerializeField]
	private float maxSightTime = 6f;

	[SerializeField]
	private float angerTime = 1f;

	[SerializeField]
	private float normSpeed = 50f;

	[SerializeField]
	private float angryAccel = 10f;

	[SerializeField]
	private float angryMaxSpeed = 1000f;

	[SerializeField]
	private float attackSpinSpeed = 10f;

	[SerializeField]
	private float attackSpinAccel = 25f;

	[SerializeField]
	private float attackTime = 5f;

	[SerializeField]
	private float spawnChance = 0.2f;

	[SerializeField]
	private float spinDistance = 10f;

	[SerializeField]
	private float echoIncrease;

	private float timeInView;

	private float runTime;

	private float timeLooked;

	[SerializeField]
	private int minHallLength = 10;

	[SerializeField]
	private int playerSpawnDistance = 10;

	[SerializeField]
	private int baldiSpawnDistance = 18;

	[SerializeField]
	private int noiseValue = 64;

	[SerializeField]
	private CraftersTrigger triggerPre;

	private IEnumerator teleporter;

	private List<TileController> spawnTiles = new List<TileController>();

	private Dictionary<IntVector2, IntVector2> triggersToPositions = new Dictionary<IntVector2, IntVector2>();

	private List<IntVector2> triggerPositions = new List<IntVector2>();

	private bool angry;

	private bool attacking;

	private bool running;

	private bool hidden;

	private void Start()
	{
		runTime = Random.Range(minSightTime, maxSightTime);
		for (int i = 0; i < ec.levelSize.x; i++)
		{
			for (int j = 0; j < ec.levelSize.z; j++)
			{
				if (ec.tiles[i, j] != null)
				{
					TileController tileController = ec.tiles[i, j];
					if ((tileController.shape == TileShape.Corner || tileController.shape == TileShape.Single || tileController.shape == TileShape.End) && !tileController.open)
					{
						spawnTiles.Add(tileController);
					}
				}
			}
		}
		foreach (TileController spawnTile in spawnTiles)
		{
			IntVector2 end = default;
			int length = 0;
			if (spawnTile.shape != TileShape.Single)
			{
				for (int k = 0; k < Directions.OpenDirectionsFromBin(spawnTile.NavBin).Count; k++)
				{
					Direction dir = Directions.OpenDirectionsFromBin(spawnTile.NavBin)[k];
					ec.CountConsecutiveTiles(spawnTile.position, dir, out length, out end);
					if (length >= minHallLength)
					{
						CreateTrigger(spawnTile.position, ec.TileFromPos(end).transform.position);
					}
				}
			}
			else
			{
				ec.CountConsecutiveTiles(spawnTile.position, Directions.ClosedDirectionsFromBin(spawnTile.NavBin)[0].GetOpposite(), out length, out end);
				if (length >= minHallLength)
				{
					CreateTrigger(spawnTile.position, ec.TileFromPos(end).transform.position);
				}
			}
		}
		Hide(val: true);
		if (Singleton<CoreGameManager>.Instance.hardMode)
		{
			baldiSpawnDistance = 12;
		}
	}

	private void Update()
	{
		if (!navigator.HasDestination && !controlOverride && angry && !attacking)
		{
			WanderRandom();
		}
		if (!looker.PlayerInSight)
		{
			timeInView = Mathf.Max(timeInView - Time.deltaTime, 0f);
		}
	}

	public override void PlayerInSight(PlayerManager player)
	{
		if (!hidden)
		{
			timeInView += Time.deltaTime;
			if (looker.IsVisible && !player.Tagged)
			{
				timeLooked += Time.deltaTime;
			}
			else
			{
				timeLooked = Mathf.Max(timeLooked - Time.deltaTime, 0f);
			}
			if (Singleton<BaseGameManager>.Instance.FoundNotebooks >= Singleton<BaseGameManager>.Instance.NotebookTotal && timeLooked >= angerTime && !angry && !running && !player.Tagged)
			{
				GetAngry();
			}
			if (timeInView >= runTime && !running && !angry)
			{
				RunAway(player);
			}
			if (!controlOverride && angry)
			{
				TargetPlayer(player.transform.position);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !attacking && angry)
		{
			controlOverride = true;
			target = other.transform;
			StartCoroutine(Attack(other.GetComponent<PlayerManager>()));
		}
	}

	public override void PlayerLost(PlayerManager player)
	{
		timeInView = 0f;
		timeLooked = 0f;
		if (!controlOverride && !onDetour && !returningFromDetour && angry)
		{
			WanderRandom();
		}
	}

	public override void DestinationEmpty()
	{
		base.DestinationEmpty();
		if (!controlOverride && !returningFromDetour)
		{
			if (angry)
			{
				WanderRandom();
			}
			if (running)
			{
				running = false;
			}
		}
	}

	public void SpawnAt(IntVector2 position)
	{
		if (!angry)
		{
			running = false;
			navigator.ClearDestination();
			StopAllCoroutines();
			StartCoroutine(Teleporter(position));
		}
	}

	private void CreateTrigger(IntVector2 target, Vector3 position)
	{
		CraftersTrigger craftersTrigger = Object.Instantiate(triggerPre, ec.transform);
		craftersTrigger.target = target;
		craftersTrigger.crafters = this;
		craftersTrigger.spawnChance = spawnChance;
		craftersTrigger.transform.position = position;
	}

	private void GetAngry()
	{
		angry = true;
		aggroed = true;
		navigator.maxSpeed = angryMaxSpeed;
		navigator.SetSpeed(0f);
		navigator.accel = angryAccel;
		visibleRenderer.sprite = angrySprite;
		audMan.QueueAudio(audIntro);
		audMan.QueueAudio(audLoop);
		audMan.loop = true;
	}

	private void RunAway(PlayerManager player)
	{
		running = true;
		navigator.SetSpeed(normSpeed);
		navigator.RunFrom(player.transform.position);
		runTime = Random.Range(minSightTime, maxSightTime);
	}

	private void Hide(bool val)
	{
		hidden = val;
		if (val)
		{
			visibleRenderer.color = Color.clear;
		}
		else
		{
			visibleRenderer.color = Color.white;
		}
	}

	private IEnumerator Teleporter(IntVector2 position)
	{
		while (visibleRenderer.isVisible)
		{
			yield return null;
		}
		Hide(val: true);
		base.transform.position = ec.TileFromPos(position).transform.position + Vector3.up * 5f;
		yield return null;
		while (visibleRenderer.isVisible)
		{
			yield return null;
		}
		Hide(val: false);
	}

	private IEnumerator Attack(PlayerManager player)
	{
		navigator.SetSpeed(0f);
		navigator.ClearDestination();
		visibleRenderer.gameObject.layer = 29;
		attacking = true;
		float speed = attackSpinSpeed;
		float accel = attackSpinAccel;
		float echoDistance = 0f;
		Vector3 currentAngle = player.transform.forward * -1f;
		float time = 0f;
		base.transform.position = player.transform.position + player.transform.forward * 8f;
		List<IntVector2> potentialSpawns = new List<IntVector2>();
		Transform[] array = echo;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: true);
		}
		while (time < attackTime)
		{
			currentAngle = Quaternion.AngleAxis(speed * Time.deltaTime * ec.NpcTimeScale, Vector3.up) * currentAngle;
			base.transform.position = player.transform.position + currentAngle * spinDistance;
			for (int j = 0; j < echo.Length; j++)
			{
				Vector3 vector = Quaternion.AngleAxis(echoDistance * (float)j * -1f * Time.deltaTime * ec.NpcTimeScale, Vector3.up) * currentAngle;
				echo[j].transform.position = player.transform.position + vector * (spinDistance + (float)j + 1f);
			}
			speed += accel * Time.deltaTime * ec.NpcTimeScale;
			echoDistance += echoIncrease * Time.deltaTime * ec.NpcTimeScale;
			time += Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		foreach (Elevator elevator in ec.elevators)
		{
			if (elevator.IsOpen)
			{
				potentialSpawns.Add(elevator.Door.position);
			}
		}
		if (potentialSpawns.Count <= 0)
		{
			foreach (Elevator elevator2 in ec.elevators)
			{
				potentialSpawns.Add(elevator2.Door.position);
			}
		}
		bool validPathFound = false;
		List<TileController> path = new List<TileController>();
		IntVector2 target = potentialSpawns[Random.Range(0, potentialSpawns.Count)];
		int attempts = 0;
		if (potentialSpawns.Count > 0)
		{
			while (!validPathFound && attempts < 32)
			{
				ec.FindPath(ec.TileFromPos(target), ec.mainHall.TileAtIndex(Random.Range(0, ec.mainHall.TileCount)), PathType.Nav, out path, out var success);
				if (success && path.Count > baldiSpawnDistance)
				{
					validPathFound = true;
					path = new List<TileController>(path);
				}
				attempts++;
				yield return null;
			}
		}
		if (validPathFound)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).Teleport(path[playerSpawnDistance].transform.position);
			ec.MakeNoise(path[playerSpawnDistance].transform.position, noiseValue);
			if (ec.GetBaldi() != null)
			{
				ec.GetBaldi().transform.position = path[baldiSpawnDistance].transform.position + Vector3.up * 5f;
			}
		}
		audMan.FlushQueue(endCurrent: true);
		base.gameObject.SetActive(value: false);
	}
}
