using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloodEvent : RandomEvent
{
	[SerializeField]
	private Whirlpool whirlpoolPre;

	public List<Whirlpool> whirlpools = new List<Whirlpool>();

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audWater;

	[SerializeField]
	private Transform waterPre;

	[SerializeField]
	private Transform water;

	[SerializeField]
	private MovementModifier moveMod;

	[SerializeField]
	private List<Door> doors = new List<Door>();

	[SerializeField]
	private Vector3 speed = new Vector3(5f, 0f, 5f);

	[SerializeField]
	private Vector2 limit = new Vector2(25f, 25f);

	[SerializeField]
	private float height = 3.1f;

	[SerializeField]
	private float riseSpeed = 1f;

	[SerializeField]
	private float volume = 1f;

	[SerializeField]
	private int minWhirlpools = 2;

	[SerializeField]
	private int maxWhirlpools = 6;

	public override void Initialize(EnvironmentController controller, System.Random rng)
	{
		base.Initialize(controller, rng);
		water = UnityEngine.Object.Instantiate(waterPre, base.transform);
		water.gameObject.SetActive(value: false);
	}

	public override void Begin()
	{
		base.Begin();
		water.gameObject.SetActive(value: true);
		StartCoroutine(Move());
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(i).Am.moveMods.Add(moveMod);
		}
		foreach (NPC npc in ec.Npcs)
		{
			npc.Navigator.Am.moveMods.Add(moveMod);
		}
		audMan.QueueAudio(audWater);
		audMan.SetLoop(val: true);
	}

	private void SpawnWhirlpool(TileController tile)
	{
		Whirlpool whirlpool = UnityEngine.Object.Instantiate(whirlpoolPre);
		whirlpool.ec = ec;
		whirlpool.transform.position = tile.transform.position;
		whirlpool.whirlpoolPre = whirlpoolPre;
		whirlpool.flood = this;
		whirlpools.Add(whirlpool);
	}

	public override void Pause()
	{
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(i).Am.moveMods.Remove(moveMod);
		}
		base.Pause();
		audMan.Pause(pause: true);
	}

	public override void Unpause()
	{
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(i).Am.moveMods.Add(moveMod);
		}
		base.Unpause();
		audMan.Pause(pause: false);
	}

	private IEnumerator Move()
	{
		water.transform.position = Vector3.zero;
		_ = water.transform.position;
		bool settled = false;
		float timeBetweenDoors = 0.5f;
		float timeUntilDoor = timeBetweenDoors;
		int currentDoor = 0;
		volume = Singleton<PlayerFileManager>.Instance.volume[1];
		foreach (RoomController room in ec.rooms)
		{
			foreach (Door door in room.doors)
			{
				if (!doors.Contains(door))
				{
					doors.Add(door);
				}
			}
		}
		while (active)
		{
			MoveWater();
			if (water.transform.position.y < height)
			{
				water.transform.position += Vector3.up * riseSpeed * Time.deltaTime * ec.EnvironmentTimeScale;
				audMan.audioDevice.volume = water.transform.position.y / height * volume;
			}
			else if (!settled)
			{
				Vector3 position = water.transform.position;
				position.y = height;
				water.transform.position = position;
				audMan.audioDevice.volume = volume;
				int num = crng.Next(minWhirlpools, maxWhirlpools);
				List<TileController> list = ec.AllTilesNoGarbage(includeOffLimits: false, includeWithObjects: true);
				for (int i = 0; i < num; i++)
				{
					if (list.Count <= 0)
					{
						break;
					}
					int index = crng.Next(0, list.Count);
					SpawnWhirlpool(list[index]);
					list.RemoveAt(index);
				}
				settled = true;
			}
			if (timeUntilDoor > 0f)
			{
				timeUntilDoor -= Time.deltaTime * ec.EnvironmentTimeScale;
				yield return null;
			}
			else if (currentDoor < doors.Count)
			{
				doors[currentDoor].OpenTimed(base.EventTime, makeNoise: false);
				currentDoor++;
				timeUntilDoor = timeBetweenDoors;
			}
			yield return null;
		}
		for (int j = 0; j < Singleton<CoreGameManager>.Instance.setPlayers; j++)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(j).Am.moveMods.Remove(moveMod);
		}
		foreach (NPC npc in ec.Npcs)
		{
			npc.Navigator.Am.moveMods.Remove(moveMod);
		}
		foreach (Whirlpool whirlpool in whirlpools)
		{
			if (whirlpool != null)
			{
				whirlpool.ClearMoveMods();
				UnityEngine.Object.Destroy(whirlpool.gameObject);
			}
		}
		while (water.transform.position.y > 0f)
		{
			MoveWater();
			water.transform.position -= Vector3.up * riseSpeed * Time.deltaTime;
			audMan.audioDevice.volume = water.transform.position.y / height * volume;
			yield return null;
		}
		audMan.FlushQueue(endCurrent: true);
		water.gameObject.SetActive(value: false);
	}

	private void MoveWater()
	{
		water.transform.position += speed * Time.deltaTime * ec.EnvironmentTimeScale;
		if (water.transform.position.x > limit.x)
		{
			water.transform.position -= Vector3.right * limit.x;
		}
		if (water.transform.position.z > limit.y)
		{
			water.transform.position -= Vector3.forward * limit.y;
		}
	}
}
