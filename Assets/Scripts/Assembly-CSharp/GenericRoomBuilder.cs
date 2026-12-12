using System;
using System.Collections;
using UnityEngine;

public class GenericRoomBuilder : RoomBuilder
{
	[SerializeField]
	private RandomObjectSpawner[] spawner;

	public override void Build()
	{
		base.Build();
		RandomObjectSpawner[] array = spawner;
		foreach (RandomObjectSpawner obj in array)
		{
			obj.SetRange(lg.Ec.RealRoomMin(room), lg.Ec.RealRoomMax(room));
			obj.StartSpawner(lg.Ec, new System.Random(cRNG.Next()));
		}
		StartCoroutine(WaitForSpawner());
	}

	private IEnumerator WaitForSpawner()
	{
		bool finished = false;
		while (!finished)
		{
			for (int i = 0; i < spawner.Length; i++)
			{
				if (!spawner[i].Finished)
				{
					finished = false;
					break;
				}
				finished = true;
			}
			yield return null;
		}
		RandomObjectSpawner[] array = spawner;
		foreach (RandomObjectSpawner randomObjectSpawner in array)
		{
			room.AddItemSpawns(randomObjectSpawner.ObjectsSpawned);
		}
		building = false;
	}
}
