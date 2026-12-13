using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockdownEvent : RandomEvent
{
	[SerializeField]
	private ObjectPlacer placer;

	[SerializeField]
	private Door doorPre;

	[SerializeField]
	private List<Door> doors = new List<Door>();

	public List<Door> trappedDoors = new List<Door>();

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject[] audCountdown = new SoundObject[10];

	[SerializeField]
	private int minDoors = 10;

	[SerializeField]
	private int maxDoors = 15;

	private int setDoors;

	[SerializeField]
	private float randomizerBuffer = 10f;

	[SerializeField]
	private float randomizerCool = 5f;

	[SerializeField]
	private float timeBetweenDoors = 0.5f;

	public override void AfterUpdateSetup()
	{
		doors.Clear();
		setDoors = crng.Next(minDoors, maxDoors);
		List<List<TileController>> list = ec.FindHallways();
		int num = 0;
		while (num < setDoors && list.Count > 0)
		{
			int index = crng.Next(0, list.Count);
			for (int i = 0; i < list[index].Count; i++)
			{
				if (list[index][i].containsObject || list[index][i].shape != TileShape.Straight)
				{
					list[index].RemoveAt(i);
					i--;
				}
			}
			if (list[index].Count > 0)
			{
				int index2 = crng.Next(0, list[index].Count);
				Direction direction = Directions.OpenDirectionsFromBin(list[index][index2].ConstBin)[crng.Next(0, Directions.OpenDirectionsFromBin(list[index][index2].ConstBin).Count)];
				Door door = Object.Instantiate(doorPre, list[index][index2].transform);
				door.transform.rotation = direction.ToRotation();
				ec.SetupDoor(door, list[index][index2], direction);
				doors.Add(door);
				num++;
				list.RemoveAt(index);
			}
			else
			{
				list.RemoveAt(index);
			}
		}
	}

	public override void Begin()
	{
		base.Begin();
		StartCoroutine(Countdown());
	}

	public override void End()
	{
		base.End();
		foreach (Door door in doors)
		{
			door.Open(cancelTimer: true, makeNoise: false);
		}
	}

	private IEnumerator Countdown()
	{
		int seconds = 10;
		while (seconds > 0)
		{
			float time = 1f;
			while (time > 0f)
			{
				time -= Time.deltaTime * ec.EnvironmentTimeScale;
				yield return null;
			}
			seconds--;
			audMan.PlaySingle(audCountdown[seconds]);
		}
		StartCoroutine(ShutAllSequence());
	}

	private IEnumerator ShutAllSequence()
	{
		foreach (Door door in doors)
		{
			door.Shut();
			float time = timeBetweenDoors;
			while (time > 0f)
			{
				time -= Time.deltaTime * ec.EnvironmentTimeScale;
				yield return null;
			}
		}
		foreach (Door door2 in doors)
		{
			door2.Block(block: false);
			if (ec.TrapCheck(door2.aTile))
			{
				trappedDoors.Add(door2);
			}
			door2.Block(block: true);
		}
		if (trappedDoors.Count > 0)
		{
			StartCoroutine(DoorRandomizer());
		}
	}

	private IEnumerator DoorRandomizer()
	{
		while (remainingTime > base.EventTime - randomizerBuffer)
		{
			yield return null;
		}
		float cool = 0f;
		while (remainingTime > randomizerBuffer)
		{
			cool -= Time.deltaTime * ec.EnvironmentTimeScale;
			if (cool <= 0f)
			{
				trappedDoors[crng.Next(0, trappedDoors.Count)].Toggle(cancelTimer: false, makeNoise: false);
				cool = randomizerCool;
			}
			yield return null;
		}
	}
}
